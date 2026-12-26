// ============================================================
// AvikLibrary — общие вспомогательные функции
// ============================================================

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

function formatDateTime(dateStr) {
    if (!dateStr) return '-';
    try {
        const d = new Date(dateStr);
        return d.toLocaleString('ru-RU', {
            day: '2-digit',
            month: '2-digit',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
        });
    } catch (e) {
        return dateStr;
    }
}

function formatCurrency(value) {
    if (value == null) return '-';
    return parseFloat(value).toFixed(2) + ' ₽';
}

function statusBadgeClass(status) {
    const map = {
        Available: 'status-available',
        Loaned: 'status-loaned',
        Lost: 'status-lost',
        WrittenOff: 'status-writtenoff',
    };
    return map[status] || '';
}

function statusLabel(status) {
    const map = {
        Available: 'Доступна',
        Loaned: 'Выдана',
        Lost: 'Потеряна',
        WrittenOff: 'Списана',
    };
    return map[status] || status;
}

function categoryLabel(cat) {
    const map = {
        student: 'Студент',
        teacher: 'Преподаватель',
    };
    return map[cat] || cat;
}

function roleLabel(role) {
    const map = {
        0: 'Библиотекарь',
        1: 'Студент',
        2: 'Преподаватель',
    };
    return map[role] || 'Пользователь';
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function escapeHtml(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function showLoading(el) {
    if (el) el.textContent = 'Загрузка...';
}

function hideLoading(el, text) {
    if (el) el.textContent = text || '';
}

function renderTable(containerId, rows, columns, rowActions = null) {
    const container = document.getElementById(containerId);
    if (!container) return;

    const table = document.createElement('table');
    table.className = 'data-table';

    // Заголовок
    const thead = document.createElement('thead');
    const trHead = document.createElement('tr');
    columns.forEach(col => {
        const th = document.createElement('th');
        th.textContent = col.label;
        trHead.appendChild(th);
    });
    if (rowActions) {
        const th = document.createElement('th');
        th.textContent = 'Действия';
        trHead.appendChild(th);
    }
    thead.appendChild(trHead);
    table.appendChild(thead);

    // Тело
    const tbody = document.createElement('tbody');
    rows.forEach((row, idx) => {
        const tr = document.createElement('tr');
        columns.forEach(col => {
            const td = document.createElement('td');
            let val = row[col.key];
            if (col.format) val = col.format(val, row);
            td.textContent = val;
            tr.appendChild(td);
        });
        if (rowActions) {
            const td = document.createElement('td');
            td.className = 'table-actions';
            rowActions(row, td, idx);
            tr.appendChild(td);
        }
        tbody.appendChild(tr);
    });
    table.appendChild(tbody);

    container.innerHTML = '';
    container.appendChild(table);
}
