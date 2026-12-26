// ============================================================
// AvikLibrary — API клиент
// Все эндпоинты собраны здесь для удобного изменения
// ============================================================

const API_CONFIG = {
    baseUrl: '', // относительные пути, так как статика и API на одном домене
    timeout: 15000,
};

const API_ENDPOINTS = {
    // ---------- Авторизация ----------
    authLogin: '/api/auth/login',
    authRefresh: '/api/auth/refresh',

    // ---------- Книги ----------
    booksList: '/api/books',
    booksDetail: (id) => `/api/books/${id}`,
    booksCreate: '/api/books',
    booksUpdate: (id) => `/api/books/${id}`,
    booksDelete: (id) => `/api/books/${id}`,

    // ---------- Экземпляры книг ----------
    copiesList: '/api/bookcopies',
    copiesDetail: (id) => `/api/bookcopies/${id}`,
    copiesCreate: '/api/bookcopies',
    copiesCreateBatch: '/api/bookcopies/batch',
    copiesUpdateStatus: (id) => `/api/bookcopies/${id}/status`,
    copiesDelete: (id) => `/api/bookcopies/${id}`,

    // ---------- Выдачи ----------
    loansList: '/api/loans',
    loansDetail: (id) => `/api/loans/${id}`,
    loansCreate: '/api/loans',
    loansReturn: '/api/loans/return',
    loansDelete: (id) => `/api/loans/${id}`,

    // ---------- Бронирование ----------
    reservationsCreate: '/api/reservations',

    // ---------- Читатели ----------
    readersList: '/api/readers',
    readersDetail: (id) => `/api/readers/${id}`,
    readersCreate: '/api/readers',
    readersUpdate: (id) => `/api/readers/${id}`,
    readersDelete: (id) => `/api/readers/${id}`,

    // ---------- Учётные записи ----------
    usersList: '/api/users',
    usersDetail: (id) => `/api/users/${id}`,
    authLogout: '/api/auth/logout',

    // ---------- Профиль ----------
    profileMe: '/api/profile/me',

    // ---------- Заявки на пополнение ----------
    replenishmentList: '/api/replenishmentrequests',
    replenishmentCreate: '/api/replenishmentrequests',
    replenishmentReview: (id) => `/api/replenishmentrequests/${id}/review`,

    // ---------- ИИ ----------
    aiAsk: '/api/ai/ask',
};

class ApiClient {
    constructor() {
        this.baseUrl = API_CONFIG.baseUrl;
        this.accessToken = localStorage.getItem('access_token') || '';
        this.refreshToken = localStorage.getItem('refresh_token') || '';
        this.refreshing = false;
        this.refreshPromise = null;
    }

    setTokens(accessToken, refreshToken) {
        this.accessToken = accessToken;
        this.refreshToken = refreshToken;
        if (accessToken) localStorage.setItem('access_token', accessToken);
        if (refreshToken) localStorage.setItem('refresh_token', refreshToken);
    }

    clearTokens() {
        this.accessToken = '';
        this.refreshToken = '';
        localStorage.removeItem('access_token');
        localStorage.removeItem('refresh_token');
    }

    decodeToken() {
        if (!this.accessToken) return null;
        try {
            const payload = this.accessToken.split('.')[1];
            return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
        } catch (e) {
            return null;
        }
    }

    getRole() {
        const decoded = this.decodeToken();
        if (!decoded) return null;
        const role =
            decoded.role ||
            decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
            decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'];
        return role != null ? parseInt(role, 10) : null;
    }

    getUserId() {
        const decoded = this.decodeToken();
        if (!decoded) return null;
        return (
            decoded.nameid ||
            decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
            null
        );
    }

    async _request(url, options = {}) {
        const fullUrl = this.baseUrl + url;

        const headers = {
            'Content-Type': 'application/json',
            ...options.headers,
        };

        if (this.accessToken) {
            headers['Authorization'] = `Bearer ${this.accessToken}`;
        }

        const config = {
            ...options,
            headers,
            signal: options.signal || AbortSignal.timeout(API_CONFIG.timeout),
        };

        let response;
        try {
            response = await fetch(fullUrl, config);
        } catch (fetchErr) {
            console.error('[api] _request fetch error:', fullUrl, fetchErr);
            throw fetchErr;
        }

        // Если 401 — пробуем обновить токен (один раз)
        if (response.status === 401 && !this.refreshing) {
            this.refreshing = true;
            this.refreshPromise = this._refreshToken().then(() => {
                this.refreshing = false;
                return this._request(url, options);
            }).catch(() => {
                this.refreshing = false;
                this.clearTokens();
                window.location.href = '/auth/login.html';
            });

            return await this.refreshPromise;
        }

        if (response.status === 401) {
            // Ждём завершение refresh и повторяем запрос
            await this.refreshPromise;
            return this._request(url, options);
        }

        return response;
    }

    async _refreshToken() {
        if (!this.refreshToken) throw new Error('No refresh token');

        const response = await fetch(this.baseUrl + API_ENDPOINTS.authRefresh, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ refreshToken: this.refreshToken }),
        });

        if (!response.ok) throw new Error('Refresh failed');

        const data = await response.json();
        this.setTokens(data.accessToken, data.refreshToken);
    }

    // ---------- Методы для книг ----------
    async getBooks(params = {}) {
        const qs = new URLSearchParams(params).toString();
        const url = `${API_ENDPOINTS.booksList}${qs ? '?' + qs : ''}`;
        const res = await this._request(url);
        return res.json();
    }

    async getBook(id) {
        const res = await this._request(API_ENDPOINTS.booksDetail(id));
        return res.json();
    }

    async createBook(data) {
        const res = await this._request(API_ENDPOINTS.booksCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.ok;
    }

    async updateBook(id, data) {
        const res = await this._request(API_ENDPOINTS.booksUpdate(id), {
            method: 'PUT',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    async deleteBook(id) {
        const res = await this._request(API_ENDPOINTS.booksDelete(id), {
            method: 'DELETE',
        });
        return res.ok;
    }

    // ---------- Методы для экземпляров ----------
    async getCopies(params = {}) {
        const qs = new URLSearchParams(params).toString();
        const url = `${API_ENDPOINTS.copiesList}${qs ? '?' + qs : ''}`;
        const res = await this._request(url);
        return res.json();
    }

    async getCopy(id) {
        const res = await this._request(API_ENDPOINTS.copiesDetail(id));
        return res.json();
    }

    async createCopy(data) {
        const res = await this._request(API_ENDPOINTS.copiesCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    async createCopiesBatch(data) {
        const res = await this._request(API_ENDPOINTS.copiesCreateBatch, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.ok;
    }

    async updateCopyStatus(id, status) {
        const res = await this._request(API_ENDPOINTS.copiesUpdateStatus(id), {
            method: 'PUT',
            body: JSON.stringify({ Status: status }),
        });
        return res.json();
    }

    async deleteCopy(id) {
        const res = await this._request(API_ENDPOINTS.copiesDelete(id), {
            method: 'DELETE',
        });
        return res.ok;
    }

    // ---------- Методы для выдач ----------
    async getLoans(params = {}) {
        const qs = new URLSearchParams(params).toString();
        const url = `${API_ENDPOINTS.loansList}${qs ? '?' + qs : ''}`;
        const res = await this._request(url);
        return res.json();
    }

    async getLoan(id) {
        const res = await this._request(API_ENDPOINTS.loansDetail(id));
        return res.json();
    }

    async createLoan(data) {
        const res = await this._request(API_ENDPOINTS.loansCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.ok;
    }

    async returnLoan(data) {
        const res = await this._request(API_ENDPOINTS.loansReturn, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.ok;
    }

    async deleteLoan(id) {
        const res = await this._request(API_ENDPOINTS.loansDelete(id), {
            method: 'DELETE',
        });
        return res.ok;
    }

    // ---------- Методы для читателей ----------
    async getReaders(params = {}) {
        const qs = new URLSearchParams(params).toString();
        const url = `${API_ENDPOINTS.readersList}${qs ? '?' + qs : ''}`;
        const res = await this._request(url);
        return res.json();
    }

    async getReader(id) {
        const res = await this._request(API_ENDPOINTS.readersDetail(id));
        return res.json();
    }

    async createReader(data) {
        const res = await this._request(API_ENDPOINTS.readersCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    async updateReader(id, data) {
        const res = await this._request(API_ENDPOINTS.readersUpdate(id), {
            method: 'PUT',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    async deleteReader(id) {
        const res = await this._request(API_ENDPOINTS.readersDelete(id), {
            method: 'DELETE',
        });
        return res.ok;
    }

    // ---------- Методы для бронирования ----------
    async createReservation(data) {
        const res = await this._request(API_ENDPOINTS.reservationsCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    // ---------- Методы для пользователей ----------
    async getUsers() {
        const res = await this._request(API_ENDPOINTS.usersList);
        return res.json();
    }

    async getUser(id) {
        const res = await this._request(API_ENDPOINTS.usersDetail(id));
        return res.json();
    }

    // ---------- Методы для профиля ----------
    async getProfile() {
        const res = await this._request(API_ENDPOINTS.profileMe);
        if (!res.ok) {
            const errText = await res.text().catch(() => res.statusText);
            throw new Error(`Ошибка профиля (${res.status}): ${errText}`);
        }
        return res.json();
    }

    // ---------- Методы для заявок на пополнение ----------
    async getReplenishmentRequests() {
        const res = await this._request(API_ENDPOINTS.replenishmentList);
        return res.json();
    }

    async createReplenishmentRequest(data) {
        const res = await this._request(API_ENDPOINTS.replenishmentCreate, {
            method: 'POST',
            body: JSON.stringify(data),
        });
        return res.json();
    }

    async reviewReplenishmentRequest(id) {
        const res = await this._request(API_ENDPOINTS.replenishmentReview(id), {
            method: 'PUT',
            body: JSON.stringify({ isReviewed: true }),
        });
        return res.ok;
    }

    // ---------- ИИ ----------
    async askAI(bookId, question) {
        const res = await this._request(API_ENDPOINTS.aiAsk, {
            method: 'POST',
            body: JSON.stringify({ bookId, question }),
        });
        return res.json();
    }
}

// Единственный экземпляр клиента
const api = new ApiClient();

// Экспорт для удобства доступа из других скриптов
window.api = api;
window.API_ENDPOINTS = API_ENDPOINTS;
