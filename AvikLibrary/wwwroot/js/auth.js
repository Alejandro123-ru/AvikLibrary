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

function decodeToken() {
    const token = localStorage.getItem('access_token');
    if (!token) return null;
    try {
        const payload = token.split('.')[1];
        return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')));
    } catch (e) {
        return null;
    }
}

function getRole() {
    const decoded = decodeToken();
    if (!decoded) return null;
    // Поддерживаем разные имена claim-а роли, которые присылает ASP.NET Core
    const role =
        decoded.role ||
        decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ||
        decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'];
    return role != null ? parseInt(role, 10) : null;
}

function getRoleName() {
    const role = getRole();
    return role != null ? ROLE_NAMES[role] || 'Пользователь' : 'Гость';
}

function getUserId() {
    const decoded = decodeToken();
    if (!decoded) return null;
    return (
        decoded.nameid ||
        decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ||
        null
    );
}

function requireAuth() {
    const token = localStorage.getItem('access_token');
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

    // Вставляем во второй .container-permaviat (основной контент), а не в header с навигацией
    const containers = document.querySelectorAll('.container-permaviat');
    const container = containers.length > 1 ? containers[1] : (containers[0] || document.body);
    container.insertBefore(alert, container.firstChild);

    setTimeout(() => alert.remove(), 5000);
}

function showSuccess(message) {
    const existing = document.querySelector('.alert-success');
    if (existing) existing.remove();

    const alert = document.createElement('div');
    alert.className = 'alert alert-success';
    alert.textContent = message;

    // Вставляем во второй .container-permaviat (основной контент), а не в header с навигацией
    const containers = document.querySelectorAll('.container-permaviat');
    const container = containers.length > 1 ? containers[1] : (containers[0] || document.body);
    container.insertBefore(alert, container.firstChild);

    setTimeout(() => alert.remove(), 5000);
}

/**
 * Генерирует HTML навигации в зависимости от роли пользователя.
 * role: 0 = библиотекарь, 1 = студент, 2 = преподаватель, null = гость
 */
function buildNavigationHtml(role, currentPath) {
    const isGuest = role == null;

    const baseLinks = [
        { href: '/index.html', text: 'Главная (книги)', always: true },
        { href: '/profile.html', text: 'Личный кабинет', always: true },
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

    const guestLinks = [];

    const links = [];

    if (isGuest) {
        // Гость не видит навигации (доступ только к странице входа)
    } else {
        baseLinks.forEach((l) => links.push({ ...l, always: true }));

        const rLinks = roleLinks[role] || [];
        rLinks.forEach((l) => links.push({ ...l, role }));

        // Кнопка выхода — всегда для авторизованных, удаляет токены
        links.push({ href: '#', text: 'Выйти', logout: true, always: true });
    }

    return links
        .filter((l) => {
            if (l.always) return true;
            if (l.guest && isGuest) return true;
            if (l.role !== undefined && role === l.role) return true;
            return false;
        })
        .map((l) => {
            let cls = '';
            if (l.href === currentPath) cls = ' class="active"';
            if (l.logout) cls = ' class="btn-logout nav-logout"';
            return `<a href="${l.href}"${cls}>${l.text}</a>`;
        })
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

    // Выход: обрабатываем клик по кнопке «Выйти» в навигационном меню
    document.querySelectorAll('.btn-logout').forEach((el) => {
        el.onclick = (e) => {
            e.preventDefault();
            logout(el);
        };
    });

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
