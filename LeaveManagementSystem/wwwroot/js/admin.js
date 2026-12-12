// Load Pending Leaves
async function loadPendingLeaves() {
    try {
        const leaves = await api.get('/leaves/pending');
        displayPendingLeaves(leaves);
    } catch (error) {
        console.error('Error loading pending leaves:', error);
        document.getElementById('pendingLeavesTable').innerHTML = `
            <tr>
                <td colspan="8" class="text-center text-danger">Error loading data</td>
            </tr>
        `;
    }
}

// Display Pending Leaves in Table
function displayPendingLeaves(leaves) {
    const tbody = document.getElementById('pendingLeavesTable');

    if (!leaves || leaves.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="8" class="text-center text-muted">
                    <i class="bi bi-check-circle text-success"></i> No pending leave requests!
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = leaves.map(leave => `
        <tr>
            <td><strong>${leave.employeeName}</strong></td>
            <td><span class="badge bg-info">${leave.leaveType}</span></td>
            <td>${formatDate(leave.startDate)}</td>
            <td>${formatDate(leave.endDate)}</td>
            <td>${leave.totalDays}</td>
            <td>${leave.reason}</td>
            <td>${formatDate(leave.appliedDate)}</td>
            <td>
                <button class="btn btn-sm btn-success me-1" onclick="openActionModal(${leave.id}, 'approve')">
                    <i class="bi bi-check-lg"></i> Approve
                </button>
                <button class="btn btn-sm btn-danger" onclick="openActionModal(${leave.id}, 'reject')">
                    <i class="bi bi-x-lg"></i> Reject
                </button>
            </td>
        </tr>
    `).join('');
}

// Open Modal for Approve/Reject
function openActionModal(leaveId, action) {
    document.getElementById('actionLeaveId').value = leaveId;
    document.getElementById('actionType').value = action;
    document.getElementById('actionRemarks').value = '';

    const modalTitle = document.getElementById('modalTitle');
    const confirmBtn = document.getElementById('confirmActionBtn');

    if (action === 'approve') {
        modalTitle.textContent = 'Approve Leave Request';
        confirmBtn.className = 'btn btn-success';
        confirmBtn.textContent = 'Approve';
    } else {
        modalTitle.textContent = 'Reject Leave Request';
        confirmBtn.className = 'btn btn-danger';
        confirmBtn.textContent = 'Reject';
    }

    const modal = new bootstrap.Modal(document.getElementById('actionModal'));
    modal.show();
}

// Handle Confirm Action
document.getElementById('confirmActionBtn').addEventListener('click', async function () {
    const leaveId = document.getElementById('actionLeaveId').value;
    const action = document.getElementById('actionType').value;
    const remarks = document.getElementById('actionRemarks').value;

    const confirmBtn = this;
    confirmBtn.disabled = true;
    confirmBtn.innerHTML = '<span class="spinner-border spinner-border-sm"></span> Processing...';

    try {
        const endpoint = action === 'approve' ? `/leaves/${leaveId}/approve` : `/leaves/${leaveId}/reject`;
        await api.put(endpoint, { remarks: remarks });

        // Close modal
        const modalEl = document.getElementById('actionModal');
        const modal = bootstrap.Modal.getInstance(modalEl);
        modal.hide();

        // Reload table
        loadPendingLeaves();

    } catch (error) {
        alert('Failed to process request: ' + error.message);
    } finally {
        confirmBtn.disabled = false;
        confirmBtn.textContent = action === 'approve' ? 'Approve' : 'Reject';
    }
});

// Helper: Format Date
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
}