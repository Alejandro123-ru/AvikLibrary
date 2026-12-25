// ============================================================
// AvikLibrary — авторизация
// ============================================================

const ROLE_NAMES = {
    0: 'Библиотекарь',
    1: 'Студент',
    2: 'Преподаватель',
};

function isAuthenticated() {
    return !!localStorage.getItem('access_token');
}

function getRole() {
    try {
        const token = localStorage.getItem('access_token');
        if (!token) return null;
        const payload = token.split('.')[1];
        const decoded = JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
        return decoded.role != null ? parseInt(decoded.role, 10) : null;
    } catch (e) {
        return null;
    }
}

function getRoleName() {
    const role = getRole();
    return role != null ? ROLE_NAMES[role] || 'Пользователь' : 'Гость';
}

function getUserId() {
    try {
        const token = localStorage.getItem('access_token');
        if (!token) return null;
        const payload = token.split('.')[1];
        const decoded = JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
        return decoded.nameid || decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] || null;
    } catch (e) {
        return null;
    }
}

function requireAuth() {
    if (!isAuthenticated()) {
        window.location.href = '/auth/login.html';
        return false;
    }
    return true;
}

function requireLibrarian() {
    if (!requireAuth()) return false;
    const role = getRole();
    if (role !== 0) {
        showError('Доступ запрещен. Требуются права библиотекаря.');
        return false;
    }
    return true;
}

async function logout(btn) {
    const refreshToken = localStorage.getItem('refresh_token');

    if (btn) {
        btn.disabled = true;
        btn.textContent = 'Выход...';
    }

    try {
        if (refreshToken) {
            await api._request(API_ENDPOINTS.authLogout, {
                method: 'POST',
                body: JSON.stringify({ refreshToken }),
            });
        }
    } catch (e) {
        console.warn('Logout request failed:', e);
    } finally {
        localStorage.removeItem('access_token');
        localStorage.removeItem('refresh_token');
        window.location.href = '/auth/login.html';
    }
}

function showError(message) {
    const existing = document.querySelector('.alert-error');
    if (existing) existing.remove();

    const alert = document.createElement('div');
    alert.className = 'alert alert-error';
    alert.textContent = message;

    const container = document.querySelector('.container-permaviat') || document.body;
    container.insertBefore(alert, container.firstChild);

    setTimeout(() => alert.remove(), 5000);
}

function showSuccess(message) {
    const existing = document.querySelector('.alert-success');
    if (existing) existing.remove();

    const alert = document.createElement('div');
    alert.className = 'alert alert-success';
    alert.textContent = message;

    const container = document.querySelector('.container-permaviat') || document.body;
    container.insertBefore(alert, container.firstChild);

    setTimeout(() => alert.remove(), 5000);
}

/**
 * Генерирует HTML навигации в зависимости от роли пользователя.
 * role: 0 = библиотекарь, 1 = студент, 2 = преподаватель, null = гость
 */
function buildNavigationHtml(role, currentPath) {
    const isGuest = !role && role !== 0;

    const baseLinks = [
        { href: '/index.html', text: 'Главная (книги)' },
        { href: '/profile.html', text: 'Личный кабинет' },
    ];

    const roleLinks = {
        0: [
            { href: '/books/create.html', text: 'Добавить книгу' },
            { href: '/loans/index.html', text: 'Выдачи и возвраты' },
            { href: '/replenishment/index.html', text: 'Сообщения преподавателей' },
        ],
        2: [
            { href: '/replenishment/create.html', text: 'Мои заявки' },
        ],
    };

    const guestLinks = [
        { href: '/auth/login.html', text: 'Войти' },
    ];

    const links = [];
    baseLinks.forEach(l => links.push({ ...l, always: true }));

    if (role !== null && role !== undefined) {
        const rLinks = roleLinks[role] || [];
        rLinks.forEach(l => links.push({ ...l, role }));
    }

    if (isGuest) {
        guestLinks.forEach(l => links.push({ ...l, guest: true }));
    }

    return links
        .filter(l => {
            if (l.always) return true;
            if (l.guest && isGuest) return true;
            if (l.role !== undefined && role === l.role) return true;
            return false;
        })
        .map(
            l =>
                `<a href="${l.href}"${
                    l.href === currentPath ? ' class="active"' : ''
                }>${l.text}</a>`
        )
        .join('');
}

/**
 * Вставляет навигацию в контейнер с id="mainNav" и подсветку активной ссылки.
 */
function initNav(role, currentPath) {
    const nav = document.getElementById('mainNav');
    if (nav) {
        nav.innerHTML = buildNavigationHtml(role, currentPath);
    }
}

// Инициализация навигации и пользовательского блока при загрузке страницы
function initAuthUI() {
    const token = localStorage.getItem('access_token');
    const role = getRole();
    const currentPath = window.location.pathname;

    document.body.setAttribute('data-role', role != null ? role : '-1');

    initNav(role, currentPath);

    const userInfoEl = document.querySelector('.user-info');
    const btnLogoutEl = document.querySelector('.btn-logout');

    if (token && role != null) {
        if (userInfoEl) {
            userInfoEl.textContent = 'Вошли как: ' + getRoleName();
            userInfoEl.style.display = 'inline-block';
        }
        if (btnLogoutEl) {
            btnLogoutEl.style.display = 'inline-block';
            btnLogoutEl.onclick = (e) => {
                e.preventDefault();
                logout(btnLogoutEl);
            };
        }
    } else {
        if (userInfoEl) userInfoEl.style.display = 'none';
        if (btnLogoutEl) btnLogoutEl.style.display = 'none';
    }

    const protectedPaths = [
        '/index.html',
        '/books/',
        '/loans/',
        '/readers/',
        '/copies/',
        '/users/',
        '/profile.html',
        '/replenishment/',
    ];
    const isProtected = protectedPaths.some((p) => currentPath.startsWith(p));
    if (isProtected && !token) {
        window.location.href = '/auth/login.html';
    }
}

// Обработка формы входа
function setupLoginForm(formSelector, onSuccess) {
    const form = document.querySelector(formSelector);
    if (!form) return;

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        const loginInput = form.querySelector('input[name="login"], input[type="text"]');
        const passwordInput = form.querySelector('input[name="password"], input[type="password"]');
        const btn = form.querySelector('button[type="submit"], input[type="submit"]');

        if (!loginInput || !passwordInput) return;

        const originalBtnText = btn.textContent;
        btn.textContent = 'Вход...';
        btn.disabled = true;

        try {
            const res = await api._request(API_ENDPOINTS.authLogin, {
                method: 'POST',
                body: JSON.stringify({
                    Login: loginInput.value.trim(),
                    Password: passwordInput.value,
                }),
            });

            if (res.ok) {
                const data = await res.json();
                api.setTokens(data.accessToken, data.refreshToken);
                if (onSuccess) onSuccess(data);
                else window.location.href = '/index.html';
            } else {
                const errorData = await res.json().catch(() => ({}));
                showError(errorData.message || 'Ошибка входа. Проверьте логин и пароль.');
            }
        } catch (err) {
            showError('Ошибка соединения с сервером.');
        } finally {
            btn.textContent = originalBtnText;
            btn.disabled = false;
        }
    });
}

document.addEventListener('DOMContentLoaded', () => {
    initAuthUI();
});
