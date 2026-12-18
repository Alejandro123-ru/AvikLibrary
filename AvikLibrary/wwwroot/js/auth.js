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

// Инициализация навигации при загрузке страницы
function initAuthUI() {
    const token = localStorage.getItem('access_token');
    const role = getRole();

    // Устанавливаем data-role для CSS селекторов role-librarian-only
    document.body.setAttribute('data-role', role != null ? role : '-1');

    const navLinks = document.querySelectorAll('.main-nav a');
    navLinks.forEach(link => link.classList.remove('active'));

    // Подсветка текущей страницы
    const currentPath = window.location.pathname;
    navLinks.forEach(link => {
        if (link.getAttribute('href') === currentPath) {
            link.classList.add('active');
        }
    });

    // Блок пользователя в шапке
    const userInfoEl = document.querySelector('.user-info');
    const btnLogoutEl = document.querySelector('.btn-logout');

    if (token && role != null) {
        if (userInfoEl) {
            userInfoEl.textContent = `Вошли как: ${getRoleName()}`;
            userInfoEl.style.display = 'inline-block';
        }
        if (btnLogoutEl) {
            btnLogoutEl.style.display = 'inline-block';
            btnLogoutEl.onclick = (e) => {
                e.preventDefault();
                logout(btnLogoutEl);
            };
        }

        // Скрываем ссылку на вход, если есть
        const loginLink = document.querySelector('.nav-login');
        if (loginLink) loginLink.style.display = 'none';
    } else {
        if (userInfoEl) userInfoEl.style.display = 'none';
        if (btnLogoutEl) btnLogoutEl.style.display = 'none';
    }

    // Если на защищенной странице и нет токена — редирект
    const protectedPaths = ['/index.html', '/books/', '/loans/', '/readers/', '/copies/', '/users/'];
    const isProtected = protectedPaths.some(p => currentPath.startsWith(p));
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

// Инициализируем при загрузке DOM
document.addEventListener('DOMContentLoaded', () => {
    initAuthUI();
});
