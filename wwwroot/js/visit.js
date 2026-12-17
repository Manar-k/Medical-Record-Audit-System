/* ── Excel export ──────────────────────────────── */
function exportToExcel() {
    const table = document.querySelector("table");
    const workbook = XLSX.utils.book_new();
    const worksheet = XLSX.utils.table_to_sheet(table);

    worksheet['!cols'] = [
        { wch: 8 },
        { wch: 14 },
        { wch: 14 },
        { wch: 14 },
        { wch: 12 },
        { wch: 22 },
        { wch: 16 },
        { wch: 18 },
        { wch: 28 },
        { wch: 30 },
    ];

    XLSX.utils.book_append_sheet(workbook, worksheet, "Medical Record Audit");

    const today = new Date();
    const dateStr = today.toISOString().split('T')[0];
    const filename = `Medical_Record_Audit_${dateStr}.xlsx`;

    XLSX.writeFile(workbook, filename);
}

/* ── Flatpickr date pickers ────────────────────── */
document.addEventListener('DOMContentLoaded', function () {
    flatpickr("#start_date", {
        dateFormat: "d/m/Y",
        altInput: true,
        altFormat: "d/m/Y",
        allowInput: true,
    });

    flatpickr("#end_date", {
        dateFormat: "d/m/Y",
        altInput: true,
        altFormat: "d/m/Y",
        allowInput: true,
    });
});

/* ── Assignee add / delete / renumber ──────────── */
function addAssignee() {
    const assignee = document.getElementById('inp-assignee').value.trim();
    const task = document.getElementById('inp-task').value.trim();
    const priority = document.getElementById('inp-priority').value;
    const error = document.getElementById('assignee-error');

    if (!assignee || !task || !priority) {
        error.style.display = 'inline';
        error.textContent = 'Please fill in all fields before adding.';
        return;
    }
    error.style.display = 'none';

    const badgeColor = priority === 'High'
        ? 'rgba(255, 0, 0, 0.4)'
        : priority === 'Medium'
            ? 'rgba(255, 165, 0, 0.4)'
            : 'rgba(0, 255, 0, 0.4)';

    const badgeTextColor = priority === 'High'
        ? '#ff00008c'
        : priority === 'Medium'
            ? '#ffa5008c'
            : '#00ff008c';

    const tbody = document.getElementById('assignee-body');
    const rowNum = tbody.querySelectorAll('tr').length + 1;
    const tr = document.createElement('tr');
    tr.className = 'assignee-row';
    tr.innerHTML = `
        <th scope="row">${rowNum}</th>
        <td>${assignee}</td>
        <td>${task}</td>
        <td>
            <span style="padding: 4px 10px; font-size: 12px; font-weight: bold;
                         border-radius: 6px; border: 1px solid ${badgeTextColor};
                         background-color: ${badgeColor}; color: white;">
                ${priority}
            </span>
        </td>
        <td class="text-end delete-cell">
            <button class="btn btn-outline-dark btn-sm delete-btn"
                    onclick="deleteRow(this)">✖️</button>
        </td>`;
    tbody.appendChild(tr);

    document.getElementById('inp-assignee').value = '';
    document.getElementById('inp-task').value = '';
    document.getElementById('inp-priority').value = '';
}

function deleteRow(btn) {
    if (confirm('Delete this assignee?')) {
        btn.closest('tr').remove();
        renumberRows();
    }
}

function renumberRows() {
    document.querySelectorAll('#assignee-body tr').forEach((row, index) => {
        row.querySelector('th').textContent = index + 1;
    });
}