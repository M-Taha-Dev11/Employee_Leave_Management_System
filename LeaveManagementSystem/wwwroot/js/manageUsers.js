document.addEventListener('DOMContentLoaded', function () {
    const token = localStorage.getItem('token');
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }
    loadData(1);
});

let currentPage = 1;
let searchTerm = '';
let debounceTimer;
let activeFetchController = null;

const pageSizeSelect = document.getElementById('pageSizeSelect');
if (pageSizeSelect) {
    pageSizeSelect.addEventListener('change', function () {
        currentPage = 1;
        loadData(1);
    });
}

const searchInput = document.getElementById('searchInput');
if (searchInput) {
    searchInput.addEventListener('input', function (e) {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            searchTerm = e.target.value.trim();
            currentPage = 1;
            loadData(1);
        }, 400);
    });
}

function applyDateFilter() {
    currentPage = 1;
    loadData(1);
}

function clearDateFilter() {
    const fromDateEl = document.getElementById('fromDate');
    const toDateEl = document.getElementById('toDate');
    if (fromDateEl) fromDateEl.value = '';
    if (toDateEl) toDateEl.value = '';
    currentPage = 1;
    loadData(1);
}

function formatLocalDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

function setThisMonth() {
    const today = new Date();
    const firstDay = new Date(today.getFullYear(), today.getMonth(), 1);

    const fromDateEl = document.getElementById('fromDate');
    const toDateEl = document.getElementById('toDate');
    if (fromDateEl) fromDateEl.value = formatLocalDate(firstDay);
    if (toDateEl) toDateEl.value = formatLocalDate(today);

    currentPage = 1;
    loadData(1);
}

function showError(message) {
    const loadingEl = document.getElementById('loadingMessage');
    const errorEl = document.getElementById('errorMessage');
    const errorTextEl = document.getElementById('errorText');

    if (loadingEl) loadingEl.style.display = 'none';
    if (errorEl) {
        if (errorTextEl) {
            errorTextEl.innerText = message;
        } else {
            errorEl.innerText = message;
        }
        errorEl.style.display = 'block';
    }
}

function loadData(page = 1) {
    currentPage = page < 1 ? 1 : page;
    const pageSize = pageSizeSelect ? (parseInt(pageSizeSelect.value, 10) || 25) : 25;
    const token = localStorage.getItem('token');

    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    if (activeFetchController) {
        activeFetchController.abort();
    }
    activeFetchController = new AbortController();

    const loadingEl = document.getElementById('loadingMessage');
    const empTable = document.getElementById('employeesTable');
    const paginationControls = document.getElementById('paginationControls');
    const errorEl = document.getElementById('errorMessage');

    if (loadingEl) loadingEl.style.display = 'block';
    if (empTable) empTable.style.display = 'none';
    if (paginationControls) {
        paginationControls.style.display = 'none';
        paginationControls.innerHTML = '';
    }
    if (errorEl) errorEl.style.display = 'none';

    const fromDateEl = document.getElementById('fromDate');
    const toDateEl = document.getElementById('toDate');
    const fromDate = fromDateEl ? fromDateEl.value : '';
    const toDate = toDateEl ? toDateEl.value : '';

    const params = new URLSearchParams({
        page: String(currentPage),
        pageSize: String(pageSize),
        search: searchTerm,
        fromDate: fromDate,
        toDate: toDate
    });

    fetch('/api/dashboard/stats', {
        method: 'GET',
        headers: {
            'Authorization': 'Bearer ' + token,
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.status === 401) {
                // Token invalid/expired hai
                localStorage.clear();
                window.location.href = '/Account/Login';
                return;
            }
            // ... baaki code
        })

    fetch(`/api/users/employees?${params.toString()}`, {
        method: 'GET',
        signal: activeFetchController.signal,
        headers: {
            'Authorization': 'Bearer ' + token,
            'Content-Type': 'application/json'
        }
    })
        .then(async response => {
            if (response.status === 401) {
                localStorage.clear();
                window.location.href = '/Account/Login';
                return null;
            }
            if (!response.ok) {
                let errMsg = `HTTP Error (${response.status})`;
                try {
                    const errData = await response.json();
                    errMsg = errData.message || errData.error || errMsg;
                } catch (_) { }
                throw new Error(errMsg);
            }
            return response.json();
        })
        .then(data => {
            if (!data) return;

            if (loadingEl) loadingEl.style.display = 'none';
            const tbody = document.getElementById('employeesTableBody');
            if (!tbody) return;

            const items = Array.isArray(data.items) ? data.items : [];
            if (items.length === 0) {
                tbody.innerHTML = '<tr><td colspan="3" class="text-center text-muted py-4">No employees found.</td></tr>';
            } else {

                const items = Array.isArray(data.items) ? data.items : [];
                if (items.length === 0) {
                    tbody.innerHTML = '<tr><td colspan="3" class="text-center text-muted py-4">No employees found.</td></tr>';
                } else {
                    const startSerial = (currentPage - 1) * pageSize;

                    tbody.innerHTML = items.map((emp, index) => `
                    <tr data-user-id="${emp.id}">
                        <td>${startSerial + index + 1}</td>
                        <td class="fw-semibold">${emp.fullName ?? ''}</td>
                        <td>${emp.email ?? ''}</td>
                    </tr>
                `).join('');
                }
            }

            if (empTable) {
                empTable.style.display = 'block';
                empTable.style.width = '100%';
            }

            renderPaginationControls(data);
        })
        .catch(error => {
            if (error.name === 'AbortError') return;
            console.error("❌ Manage Users Fetch Error:", error);
            showError("Error: " + error.message);
        });
}

function renderPaginationControls(data) {
    const container = document.getElementById('paginationControls');
    if (!container) return;

    const totalPages = Number(data.totalPages) || 0;
    const activePage = Number(data.currentPage) || 1;
    const hasPrevious = Boolean(data.hasPrevious);
    const hasNext = Boolean(data.hasNext);

    if (totalPages <= 1) {
        container.style.display = 'none';
        container.innerHTML = '';
        return;
    }

    container.style.display = 'flex';
    let html = '<ul class="pagination mb-0">';

    html += `<li class="page-item ${activePage <= 1 ? 'disabled' : ''}">
                <button type="button" class="page-link" onclick="loadData(1)">First</button>
             </li>`;

    html += `<li class="page-item ${!hasPrevious ? 'disabled' : ''}">
                <button type="button" class="page-link" onclick="loadData(${activePage - 1})">Previous</button>
             </li>`;

    const startPage = Math.max(1, activePage - 2);
    const endPage = Math.min(totalPages, activePage + 2);

    if (startPage > 1) {
        html += `<li class="page-item"><button type="button" class="page-link" onclick="loadData(1)">1</button></li>`;
        if (startPage > 2) {
            html += `<li class="page-item disabled"><span class="page-link">...</span></li>`;
        }
    }

    for (let i = startPage; i <= endPage; i++) {
        html += `<li class="page-item ${i === activePage ? 'active' : ''}">
                    <button type="button" class="page-link" onclick="loadData(${i})">${i}</button>
                 </li>`;
    }

    if (endPage < totalPages) {
        if (endPage < totalPages - 1) {
            html += `<li class="page-item disabled"><span class="page-link">...</span></li>`;
        }
        html += `<li class="page-item"><button type="button" class="page-link" onclick="loadData(${totalPages})">${totalPages}</button></li>`;
    }

    html += `<li class="page-item ${!hasNext ? 'disabled' : ''}">
                <button type="button" class="page-link" onclick="loadData(${activePage + 1})">Next</button>
             </li>`;

    html += `<li class="page-item ${activePage >= totalPages ? 'disabled' : ''}">
                <button type="button" class="page-link" onclick="loadData(${totalPages})">Last</button>
             </li>`;

    html += '</ul>';
    container.innerHTML = html;
}

// ✅ SMART DOWNLOAD: Format (PDF/EXCEL) aur current filters ko URL mein bhejta hai
function downloadFilteredReport(format = 'PDF') {
    const search = document.getElementById('searchInput').value.trim();
    const fromDate = document.getElementById('fromDate').value;
    const toDate = document.getElementById('toDate').value;

    // Base URL mein format parameter add karo
    let url = `/Admin/GenerateEmployeeReport?format=${format}&search=${encodeURIComponent(search)}`;

    // Dates add karo agar select hain
    if (fromDate) {
        url += `&fromDate=${fromDate}`;
    }
    if (toDate) {
        url += `&toDate=${toDate}`;
    }

    // Naye tab mein download trigger karo
    window.open(url, '_blank');
}
