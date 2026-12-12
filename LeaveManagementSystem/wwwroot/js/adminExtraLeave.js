let currentExtraLeaveId = null;

document.addEventListener('DOMContentLoaded', () => {
    loadPendingExtraLeaves();
});

async function loadPendingExtraLeaves() {
    const spinner = document.getElementById('loadingSpinner');
    const tableContainer = document.getElementById('requestsTableContainer');
    const tbody = document.getElementById('pendingExtraLeavesTableBody');

    spinner.style.display = 'block';
    tableContainer.style.display = 'none';
    tbody.innerHTML = '';

    const token = localStorage.getItem('token');

    try {
        const response = await fetch('/api/extraleaves/pending', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        if (response.status === 401) {
            window.location.href = '/Account/Login';
            return;
        }

        const requests = await response.json();
        spinner.style.display = 'none';
        tableContainer.style.display = 'block';

        if (requests.length === 0) {
            tbody.innerHTML = '<tr><td colspan="8" class="text-center py-4 text-muted">No pending requests</td></tr>';
            return;
        }

        requests.forEach(req => {
            const row = `
                <tr>
                    <td class="fw-bold">${req.employeeName}</td>
                    <td>${req.employeeEmail}</td>
                    <td><span class="badge bg-info text-dark">${req.leaveType}</span></td>
                    <td>${new Date(req.startDate).toLocaleDateString()}</td>
                    <td>${new Date(req.endDate).toLocaleDateString()}</td>
                    <td><span class="badge bg-warning text-dark">${req.totalDays} Days</span></td>
                    <td>${req.reason}</td>
                    <td class="text-center">
                        <button class="btn btn-sm btn-success me-1" onclick="openExtraLeaveModal('approve', ${req.id}, '${req.employeeName}')">
                            <i class="bi bi-check-circle"></i> Approve
                        </button>
                        <button class="btn btn-sm btn-danger" onclick="openExtraLeaveModal('reject', ${req.id}, '${req.employeeName}')">
                            <i class="bi bi-x-circle"></i> Reject
                        </button>
                    </td>
                </tr>
            `;
            tbody.innerHTML += row;
        });
    } catch (error) {
        console.error('Error:', error);
        spinner.style.display = 'none';
        tbody.innerHTML = '<tr><td colspan="8" class="text-center text-danger">Error loading data</td></tr>';
    }
}

function openExtraLeaveModal(action, id, employeeName) {
    currentExtraLeaveId = id;
    const modalId = action === 'approve' ? 'approveModal' : 'rejectModal';
    const nameElementId = action === 'approve' ? 'approveEmployeeName' : 'rejectEmployeeName';
    const remarksId = action === 'approve' ? 'approveRemarks' : 'rejectRemarks';

    document.getElementById(nameElementId).innerText = employeeName;
    document.getElementById(remarksId).value = '';

    const modal = new bootstrap.Modal(document.getElementById(modalId));
    modal.show();
}

async function submitExtraLeaveAction(action) {
    const remarksId = action === 'approve' ? 'approveRemarks' : 'rejectRemarks';
    const remarks = document.getElementById(remarksId).value;
    const modalId = action === 'approve' ? 'approveModal' : 'rejectModal';

    const token = localStorage.getItem('token');
    const url = `/api/extraleaves/${currentExtraLeaveId}/${action}`;

    try {
        const response = await fetch(url, {
            method: 'PUT',
            headers: {
                'Authorization': `Bearer ${token}`,
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ remarks: remarks })
        });

        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.message || 'Action failed');
        }

        const modalElement = document.getElementById(modalId);
        const modalInstance = bootstrap.Modal.getInstance(modalElement);
        modalInstance.hide();

        alert(`Extra leave ${action === 'approve' ? 'approved' : 'rejected'} successfully! ✅`);
        loadPendingExtraLeaves();
    } catch (error) {
        console.error('Error:', error);
        alert('Error: ' + error.message);
    }
}