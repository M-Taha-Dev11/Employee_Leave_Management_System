document.addEventListener('DOMContentLoaded', () => {
    // Auth guard
    const token = localStorage.getItem('token');
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    loadMyLeaves();
});

async function loadMyLeaves() {
    const spinner = document.getElementById('loadingSpinner');
    const tableContainer = document.getElementById('leavesTableContainer');
    const tbody = document.getElementById('myLeavesTableBody');
    const token = localStorage.getItem('token');

    spinner.style.display = 'block';
    tableContainer.style.display = 'none';
    tbody.innerHTML = '';

    try {
        const response = await fetch('/api/leaves/my-history', {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            }
        });

        // Safe JSON parsing
        if (!response.ok) {
            if (response.status === 401) {
                localStorage.clear();
                window.location.href = '/Account/Login';
                return;
            }
            throw new Error(`HTTP ${response.status}`);
        }

        const leaves = await response.json();

        spinner.style.display = 'none';
        tableContainer.style.display = 'block';

        if (leaves.length === 0) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="8" class="text-center py-4 text-muted">
                        <i class="bi bi-inbox fs-1 d-block mb-2"></i>
                        No leave history found. <a href="/Employee/ApplyLeave">Apply your first leave!</a>
                    </td>
                </tr>
            `;
            return;
        }

        leaves.forEach(leave => {
            const statusBadge = getStatusBadge(leave.status);
            const remarks = leave.adminRemarks || '<span class="text-muted">-</span>';

            const row = `
                <tr>
                    <td><span class="badge bg-info text-dark">${leave.leaveType}</span></td>
                    <td>${formatDate(leave.startDate)}</td>
                    <td>${formatDate(leave.endDate)}</td>
                    <td><span class="badge bg-secondary">${leave.totalDays} Days</span></td>
                    <td>${leave.reason}</td>
                    <td>${statusBadge}</td>
                    <td>${formatDate(leave.appliedDate)}</td>
                    <td>${remarks}</td>
                </tr>
            `;
            tbody.innerHTML += row;
        });

    } catch (error) {
        console.error('Error loading leaves:', error);
        spinner.style.display = 'none';
        tableContainer.style.display = 'block';
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center text-danger py-4">
                    <i class="bi bi-exclamation-triangle"></i>
                    Error loading leave history. Please try again.
                </td>
            </tr>
        `;
    }
}

// Helper: Date format karna
function formatDate(dateString) {
    if (!dateString) return '-';
    const date = new Date(dateString);
    return date.toLocaleDateString('en-GB', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    });
}

// Helper: Status badge
function getStatusBadge(status) {
    switch (status) {
        case 'Pending':
            return '<span class="badge bg-warning text-dark">⏳ Pending</span>';
        case 'Approved':
            return '<span class="badge bg-success">✅ Approved</span>';
        case 'Rejected':
            return '<span class="badge bg-danger">❌ Rejected</span>';
        default:
            return `<span class="badge bg-secondary">${status}</span>`;
    }
}