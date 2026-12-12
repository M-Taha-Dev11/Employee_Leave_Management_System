// Load Dashboard Data
async function loadDashboard() {
    const user = api.getUser();

    if (!user) {
        window.location.href = '/Account/Login';
        return;
    }

    // Display user name
    document.getElementById('userName').textContent = user.fullName;

    // Load leave balance
    try {
        const balance = await api.get('/leaves/my-balance');
        document.getElementById('totalLeaves').textContent = balance.total;
        document.getElementById('usedLeaves').textContent = balance.used;
        document.getElementById('remainingLeaves').textContent = balance.remaining;
    } catch (error) {
        console.error('Error loading balance:', error);
    }

    // Load leave history
    try {
        const leaves = await api.get('/leaves/my-history');
        displayLeaveHistory(leaves);
    } catch (error) {
        console.error('Error loading history:', error);
        document.getElementById('leaveHistoryTable').innerHTML = `
            <tr>
                <td colspan="6" class="text-center text-danger">
                    Error loading leave history
                </td>
            </tr>
        `;
    }
}

// Display Leave History in Table
function displayLeaveHistory(leaves) {
    const tbody = document.getElementById('leaveHistoryTable');

    if (!leaves || leaves.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="6" class="text-center text-muted">
                    No leave applications found
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = leaves.map(leave => `
        <tr>
            <td>${leave.leaveType}</td>
            <td>${formatDate(leave.startDate)}</td>
            <td>${formatDate(leave.endDate)}</td>
            <td>${leave.totalDays}</td>
            <td>
                <span class="badge bg-${getStatusColor(leave.status)}">
                    ${leave.status}
                </span>
            </td>
            <td>${formatDate(leave.appliedDate)}</td>
        </tr>
    `).join('');
}

// Helper: Format Date
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
    });
}

// Helper: Get Status Color
function getStatusColor(status) {
    switch (status.toLowerCase()) {
        case 'approved': return 'success';
        case 'rejected': return 'danger';
        case 'pending': return 'warning';
        default: return 'secondary';
    }
}