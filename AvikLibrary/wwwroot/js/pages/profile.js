// ============================================================
// AvikLibrary — Личный кабинет
// ============================================================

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

    const role = api.getRole();
    document.body.setAttribute('data-role', role != null ? role : '-1');

    // Подсветка активной вкладки
    const navLinks = document.querySelectorAll('.main-nav a');
    navLinks.forEach(link => {
        link.classList.remove('active');
        if (link.getAttribute('href') === '/profile.html') {
            link.classList.add('active');
        }
    });

    // Подстановка роли в шапку
    const userInfoEl = document.querySelector('.user-info');
    if (userInfoEl && role != null) {
        userInfoEl.textContent = `Вошли как: ${ROLE_NAMES[role]}`;
        userInfoEl.style.display = 'inline-block';
    }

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

    // Показ поля Роли для всех
    const roleField = document.getElementById('profileRole');
    const roleFieldGroup = roleField ? roleField.closest('.profile-field-group') : null;
    if (roleFieldGroup) {
        roleFieldGroup.style.display = 'flex';
        roleField.textContent = ROLE_LABELS[role] || 'Пользователь';
    }

    // Подстановка ФИО и email (заглушки — бэкенд endpoint'ы добавит позже)
    const fullNameEl = document.getElementById('profileFullName');
    const emailEl = document.getElementById('profileEmail');
    const ticketEl = document.getElementById('profileTicket');
    const groupValueEl = document.getElementById('profileGroup');

    // Пытаемся получить данные из localStorage, если были сохранены при логине
    const storedFullName = localStorage.getItem('profile_full_name');
    const storedEmail = localStorage.getItem('profile_email');
    const storedTicket = localStorage.getItem('profile_ticket');
    const storedGroup = localStorage.getItem('profile_group');

    if (fullNameEl) fullNameEl.textContent = storedFullName || 'Иванов Иван Иванович';
    if (emailEl) emailEl.textContent = storedEmail || 'ivanov@example.com';
    if (ticketEl) ticketEl.textContent = storedTicket || 'R-0001';
    if (groupValueEl) groupValueEl.textContent = storedGroup || 'ИС-21';

    // Статистика в зависимости от роли
    const statsGrid = document.getElementById('profileStatsGrid');
    if (statsGrid) {
        statsGrid.innerHTML = buildStatsHtml(role);
    }

    // Текущие аренды (только для студента и преподавателя)
    const rentalsSection = document.getElementById('profileRentals');
    if (rentalsSection) {
        if (role === 1 || role === 2) {
            rentalsSection.style.display = 'block';
            initRentalsTable(role);
        } else {
            rentalsSection.style.display = 'none';
        }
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

function buildStatsHtml(role) {
    const cards = [];

    if (role === 0) {
        // Библиотекарь
        cards.push({
            number: '18',
            label: 'заявок рассмотрено за всё время',
        });
    } else {
        // Студент или преподаватель
        cards.push({
            number: '24',
            label: 'книги взято за всё время',
        });
        cards.push({
            number: '2',
            label: 'книги возвращено с опозданием',
        });
        cards.push({
            number: 'Информатика',
            label: 'самая популярная дисциплина',
            isText: true,
        });
    }

    if (role === 2) {
        // Преподаватель дополнительно
        cards.push({
            number: '6',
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

function initRentalsTable(role) {
    const tableBody = document.getElementById('profileRentalsTableBody');
    if (!tableBody) return;

    // Заглушка данных — те же для студента и преподавателя (как в Figma)
    const rentals = [
        {
            title: 'Мастер и Маргарита',
            author: 'Михаил Булгаков',
            taken: '03.05.2025',
            due: '20.05.2025',
            status: 'active',
            statusText: 'Осталось 5 дней',
        },
        {
            title: 'Чистый код',
            author: 'Роберт Мартин',
            taken: '20.04.2025',
            due: '10.05.2025',
            status: 'overdue',
            statusText: 'Пени 250 ₽',
        },
        {
            title: 'Алгоритмы: построение и анализ',
            author: 'Томас Кормен и др.',
            taken: '28.04.2025',
            due: '25.05.2025',
            status: 'active',
            statusText: 'Осталось 10 дней',
        },
        {
            title: 'История России',
            author: 'Александр Орлов и др.',
            taken: '08.05.2025',
            due: '01.06.2025',
            status: 'active',
            statusText: 'Осталось 17 дней',
        },
    ];

    tableBody.innerHTML = rentals.map(r => `
        <div class="profile-rental-row">
            <div class="profile-rental-book-info">
                <p class="profile-rental-book-title">${escapeHtml(r.title)}</p>
                <p class="profile-rental-book-author">${escapeHtml(r.author)}</p>
            </div>
            <p class="profile-rental-taken">${r.taken}</p>
            <p class="profile-rental-due">${r.due}</p>
            <div class="profile-rental-status">
                <span class="profile-status-chip ${r.status === 'active' ? 'profile-status-chip-active' : 'profile-status-chip-overdue'}">
                    ${r.statusText}
                </span>
            </div>
        </div>
    `).join('');
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}
