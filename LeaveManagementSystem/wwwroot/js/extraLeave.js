document.addEventListener('DOMContentLoaded', () => {
    // Check karo ki hum RequestExtraLeave page par hain
    if (document.getElementById('extraLeaveForm')) {
        setupExtraLeaveForm(); // Sirf form setup karo, leave types load mat karo
    }
    // Check karo ki hum MyExtraLeaves page par hain
    else if (document.getElementById('extraLeavesTableBody')) {
        loadMyExtraLeaves();
    }
});

// ✅ FORM SETUP AUR CALCULATION (Ye rakhna hai)
function setupExtraLeaveForm() {
    const startDate = document.getElementById('startDate');
    const endDate = document.getElementById('endDate');
    const totalDays = document.getElementById('totalDays');

    // Min date aaj ki date set karo
    const today = new Date().toISOString().split('T')[0];
    startDate.min = today;
    endDate.min = today;

    // Days calculate karne ka logic
    function calculateDays() {
        if (startDate.value && endDate.value) {
            const start = new Date(startDate.value);
            const end = new Date(endDate.value);
            const timeDiff = end - start;
            const days = Math.ceil(timeDiff / (1000 * 60 * 60 * 24)) + 1;

            if (days > 0) {
                totalDays.value = days + " Days";
                totalDays.dataset.days = days;
            } else {
                totalDays.value = "Invalid Dates";
                totalDays.dataset.days = 0;
            }
        }
    }

    startDate.addEventListener('change', calculateDays);
    endDate.addEventListener('change', calculateDays);

    // Form Submit Handler
    document.getElementById('extraLeaveForm').addEventListener('submit', async (e) => {
        e.preventDefault();

        const token = localStorage.getItem('token');
        const days = parseInt(document.getElementById('totalDays').dataset.days || 0);

        if (days <= 0) {
            alert("Please select valid start and end dates!");
            return;
        }

        const data = {
            leaveTypeId: parseInt(document.getElementById('leaveTypeId').value),
            startDate: document.getElementById('startDate').value,
            endDate: document.getElementById('endDate').value,
            reason: document.getElementById('reason').value
        };

        console.log("Submitting data:", data);

        try {
            const response = await fetch('/api/extraleaves/request', {
                method: 'POST',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)
            });

            const result = await response.json();

            if (response.ok) {
                alert('✅ Extra leave request submitted successfully!');
                window.location.href = '/Employee/MyExtraLeaves';
            } else {
                alert('❌ Error: ' + (result.message || 'Failed to submit request'));
            }
        } catch (error) {
            console.error('Submit error:', error);
            alert('Failed to submit request. Check console for details.');
        }
    });
}

// ✅ MY EXTRA LEAVES LOAD KARNE KA FUNCTION (Ye bhi rakhna hai)
async function loadMyExtraLeaves() {
    const spinner = document.getElementById('loadingSpinner');
    const tableContainer = document.getElementById('requestsTableContainer');
    const tbody = document.getElementById('extraLeavesTableBody');

    if (spinner) spinner.style.display = 'block';
    if (tableContainer) tableContainer.style.display = 'none';

    const token = localStorage.getItem('token');

    try {
        const response = await fetch('/api/extraleaves/my-requests', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        const requests = await response.json();

        if (spinner) spinner.style.display = 'none';
        if (tableContainer) tableContainer.style.display = 'block';

        if (requests.length === 0) {
            tbody.innerHTML = '<tr><td colspan="8" class="text-center py-4 text-muted">No extra leave requests found</td></tr>';
            return;
        }

        requests.forEach(req => {
            const statusBadge = getStatusBadge(req.status);
            const row = `
                <tr>
                    <td><span class="badge bg-info text-dark">${req.leaveType}</span></td>
                    <td>${new Date(req.startDate).toLocaleDateString()}</td>
                    <td>${new Date(req.endDate).toLocaleDateString()}</td>
                    <td><span class="badge bg-secondary">${req.totalDays} Days</span></td>
                    <td>${req.reason}</td>
                    <td>${statusBadge}</td>
                    <td>${new Date(req.appliedDate).toLocaleDateString()}</td>
                    <td>${req.adminRemarks || '-'}</td>
                </tr>
            `;
            tbody.innerHTML += row;
        });
    } catch (error) {
        console.error('Error:', error);
        if (spinner) spinner.style.display = 'none';
        tbody.innerHTML = '<tr><td colspan="8" class="text-center text-danger">Error loading data</td></tr>';
    }
}

function getStatusBadge(status) {
    switch (status) {
        case 'Pending': return '<span class="badge bg-warning text-dark">Pending</span>';
        case 'Approved': return '<span class="badge bg-success">Approved</span>';
        case 'Rejected': return '<span class="badge bg-danger">Rejected</span>';
        default: return '<span class="badge bg-secondary">' + status + '</span>';
    }
}