// ============================================================
// AvikLibrary — Личный кабинет
// ============================================================
(function() {

const ROLE_NAMES = {
    0: 'Библиотекарь',
    1: 'Студент',
    2: 'Преподаватель',
};

const ROLE_LABELS = {
    0: 'Библиотекарь',
    1: 'Студент',
    2: 'Преподаватель',
};

document.addEventListener('DOMContentLoaded', async () => {
    if (!requireAuth()) return;

    // Навигация, информация о пользователе и выход — через единый initAuthUI
    initAuthUI();

    // Роль берем из независимой функции getRole() (auth.js), которая читает
    // токен напрямую из localStorage. api.getRole() — réservesный источник.
    const role = getRole() ?? api.getRole();
    document.body.setAttribute('data-role', role != null ? role : '-1');

    // Подсветка активной вкладки
    const navLinks = document.querySelectorAll('.main-nav a');
    navLinks.forEach(link => {
        link.classList.remove('active');
        if (link.getAttribute('href') === '/profile.html') {
            link.classList.add('active');
        }
    });

    // Подзаголовок в зависимости от роли
    const subtitleEl = document.getElementById('profileSubtitle');
    if (subtitleEl) {
        if (role === 0) {
            subtitleEl.textContent = 'Ваша учётная запись и статистика работы';
        } else {
            subtitleEl.textContent = 'Ваша учётная запись и книги библиотеки';
        }
    }

    // Показ/скрытие поля Группы (только для студента)
    const groupField = document.querySelector('.profile-field-group:nth-child(2)');
    if (groupField) {
        if (role === 1) {
            groupField.style.display = 'flex';
        } else {
            groupField.style.display = 'none';
        }
    }

    // Показ поля Роли для всех ролей
    const roleField = document.getElementById('profileRole');
    const roleFieldGroup = roleField ? roleField.closest('.profile-field-group') : null;
    if (roleFieldGroup) {
        roleField.textContent = ROLE_LABELS[role] || 'Пользователь';
    }

    // Загружаем профиль из API
    try {
        const profile = await api.getProfile();
        renderProfile(profile, role);
    } catch (err) {
        console.error('Не удалось загрузить профиль:', err);
        showError('Не удалось загрузить данные профиля.');
    }

    // Поиск по аренде
    const searchInput = document.getElementById('profileRentalsSearch');
    if (searchInput) {
        searchInput.addEventListener('input', (e) => {
            const query = e.target.value.toLowerCase();
            const rows = document.querySelectorAll('.profile-rental-row');
            rows.forEach(row => {
                const title = row.querySelector('.profile-rental-book-title')?.textContent.toLowerCase() || '';
                const author = row.querySelector('.profile-rental-book-author')?.textContent.toLowerCase() || '';
                if (title.includes(query) || author.includes(query)) {
                    row.style.display = 'flex';
                } else {
                    row.style.display = 'none';
                }
            });
        });
    }
});

function renderProfile(profile, role) {
    // === Данные пользователя ===
    const fullNameEl = document.getElementById('profileFullName');
    const emailEl = document.getElementById('profileEmail');
    const ticketEl = document.getElementById('profileTicket');
    const groupValueEl = document.getElementById('profileGroup');
    const roleValueEl = document.getElementById('profileRole');

    if (fullNameEl) fullNameEl.textContent = profile.fullName || '-';
    if (emailEl) emailEl.textContent = profile.email || '-';
    if (ticketEl) ticketEl.textContent = profile.ticketNumber || '-';
    if (groupValueEl) groupValueEl.textContent = profile.groupName || '-';
    if (roleValueEl) roleValueEl.textContent = profile.roleName || ROLE_LABELS[role] || 'Пользователь';

    // === Статистика ===
    const statsGrid = document.getElementById('profileStatsGrid');
    if (statsGrid) {
        statsGrid.innerHTML = buildStatsHtml(profile, role);
    }

    // === Текущие аренды (только для студента и преподавателя) ===
    const rentalsSection = document.getElementById('profileRentals');
    if (rentalsSection) {
        if (role === 1 || role === 2) {
            rentalsSection.style.display = 'block';
            initRentalsTable(profile.activeLoans || []);
        } else {
            rentalsSection.style.display = 'none';
        }
    }
}

function buildStatsHtml(profile, role) {
    const cards = [];
    const stats = profile?.statistics || {};

    if (role === 0) {
        // Библиотекарь
        cards.push({
            number: stats.requestsReviewedTotal ?? 0,
            label: 'заявок рассмотрено за всё время',
        });
    } else {
        // Студент или преподаватель
        cards.push({
            number: stats.booksTakenTotal ?? 0,
            label: 'книг взято за всё время',
        });
        cards.push({
            number: stats.booksOverdueTotal ?? 0,
            label: 'книг возвращено с опозданием',
        });
        cards.push({
            number: stats.popularDiscipline || 'Нет данных',
            label: 'самая популярная дисциплина',
            isText: true,
        });
    }

    if (role === 2) {
        // Преподаватель дополнительно
        cards.push({
            number: stats.requestsCreatedTotal ?? 0,
            label: 'заявок создано за всё время',
        });
    }

    return cards.map(card => `
        <div class="profile-stat-item">
            <p class="profile-stat-number">${escapeHtml(card.number)}</p>
            <p class="profile-stat-label">${escapeHtml(card.label)}</p>
        </div>
    `).join('');
}

function initRentalsTable(loans) {
    const tableBody = document.getElementById('profileRentalsTableBody');
    if (!tableBody) return;

    if (!loans || loans.length === 0) {
        tableBody.innerHTML = '<div class="empty-state">У вас нет текущих аренд.</div>';
        return;
    }

    tableBody.innerHTML = loans.map(r => {
        const isOverdue = r.status === 'overdue';
        const statusText = isOverdue
            ? `Просрочено (было до ${formatDate(r.dueDate)})`
            : `Возврат до ${formatDate(r.dueDate)}`;
        return `
            <div class="profile-rental-row">
                <div class="profile-rental-book-info">
                    <p class="profile-rental-book-title">${escapeHtml(r.bookTitle)}</p>
                    <p class="profile-rental-book-author">Инв. № ${escapeHtml(r.inventoryNumber)}</p>
                </div>
                <p class="profile-rental-taken">${formatDate(r.loanDate)}</p>
                <p class="profile-rental-due">${formatDate(r.dueDate)}</p>
                <div class="profile-rental-status">
                    <span class="profile-status-chip ${isOverdue ? 'profile-status-chip-overdue' : 'profile-status-chip-active'}">
                        ${statusText}
                    </span>
                </div>
            </div>
        `;
    }).join('');
}

function formatDate(dateStr) {
    if (!dateStr) return '-';
    try {
        const d = new Date(dateStr);
        return d.toLocaleDateString('ru-RU', {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric',
        });
    } catch (e) {
        return dateStr;
    }
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

})();
