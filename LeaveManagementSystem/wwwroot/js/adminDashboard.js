document.addEventListener('DOMContentLoaded', function () {
    // 1. Token check karo
    const token = localStorage.getItem('token');
    if (!token) {
        window.location.href = '/Account/Login';
        return;
    }

    // 2. ✅ SAFE READING: Agar localStorage mein nahi hai, toh default 'User' aur 'Unknown' use karo
    const fullName = localStorage.getItem('fullName') || 'User';
    const role = localStorage.getItem('role') || 'Unknown';

    // 3. Welcome message set karo
    const welcomeEl = document.getElementById('welcomeMessage');
    if (welcomeEl) {
        welcomeEl.innerText = 'Welcome back, ' + fullName + '!';
    }

    // 4. Role display set karo
    const roleEl = document.getElementById('userRoleDisplay');
    if (roleEl) {
        roleEl.innerText = role;
    }

    // 5. Current month display karo
    const months = ['January', 'February', 'March', 'April', 'May', 'June',
        'July', 'August', 'September', 'October', 'November', 'December'];
    const currentDate = new Date();
    const monthEl = document.getElementById('currentMonthDisplay');
    if (monthEl) {
        monthEl.innerText = months[currentDate.getMonth()] + ' ' + currentDate.getFullYear();
    }

    // 6. Dashboard stats load karo
    loadDashboardStats();
});

function loadDashboardStats() {
    const token = localStorage.getItem('token');

    fetch('/api/dashboard/stats', {
        method: 'GET',
        headers: {
            'Authorization': 'Bearer ' + token,
            'Content-Type': 'application/json'
        }
    })
        .then(function (response) {
            if (response.status === 401) {
                localStorage.clear();
                window.location.href = '/Account/Login';
                return;
            }

            if (!response.ok) {
                throw new Error('HTTP error! Status: ' + response.status);
            }

            return response.json();
        })
        .then(function (data) {
            // Cards update karo
            document.getElementById('totalEmployeesCount').innerText = data.totalEmployees;
            document.getElementById('pendingApprovalsCount').innerText = data.pendingApprovals;
            document.getElementById('extraLeavesPendingCount').innerText = data.extraLeavesPending; // ✅ NAYI LINE
            document.getElementById('approvedThisMonthCount').innerText = data.approvedThisMonth;
            document.getElementById('rejectedThisMonthCount').innerText = data.rejectedThisMonth;

            // Last refresh time update karo
            const now = new Date();
            document.getElementById('lastRefreshDisplay').innerText =
                now.toLocaleTimeString();
        })
        .catch(function (error) {
            console.error('Dashboard stats error:', error);

            // Error aaye toh dash par "-" dikhao
            document.getElementById('totalEmployeesCount').innerText = '-';
            document.getElementById('pendingApprovalsCount').innerText = '-';
            document.getElementById('extraLeavesPendingCount').innerText = '-'; // ✅ NAYI LINE
            document.getElementById('approvedThisMonthCount').innerText = '-';
            document.getElementById('rejectedThisMonthCount').innerText = '-';
        });
}



// document.addEventListener('DOMContentLoaded', function () {
//     1. Token check karo
//     const token = localStorage.getItem('token');
//     if (!token) {
//         window.location.href = '/Account/Login';
//         return;
//     }

//     2. ✅ SAFE READING: Agar localStorage mein nahi hai, toh default 'User' aur 'Unknown' use karo
//     const fullName = localStorage.getItem('fullName') || 'User';
//     const role = localStorage.getItem('role') || 'Unknown';

//     3. Welcome message set karo
//     const welcomeEl = document.getElementById('welcomeMessage');
//     if (welcomeEl) {
//         welcomeEl.innerText = 'Welcome back, ' + fullName + '!';
//     }

//     4. Role display set karo
//     const roleEl = document.getElementById('userRoleDisplay');
//     if (roleEl) {
//         roleEl.innerText = role;
//     }

//     5. Current month display karo
//     const months = ['January', 'February', 'March', 'April', 'May', 'June',
//         'July', 'August', 'September', 'October', 'November', 'December'];
//     const currentDate = new Date();
//     const monthEl = document.getElementById('currentMonthDisplay');
//     if (monthEl) {
//         monthEl.innerText = months[currentDate.getMonth()] + ' ' + currentDate.getFullYear();
//     }

//     6. Dashboard stats load karo
//     loadDashboardStats();
// });
// function loadDashboardStats() {
//     const token = localStorage.getItem('token');

//     fetch('/api/dashboard/stats', {
//         method: 'GET',
//         headers: {
//             'Authorization': 'Bearer ' + token,
//             'Content-Type': 'application/json'
//         }
//     })
//         .then(function (response) {
//             if (response.status === 401) {
//                 localStorage.clear();
//                 window.location.href = '/Account/Login';
//                 return;
//             }

//             if (!response.ok) {
//                 throw new Error('HTTP error! Status: ' + response.status);
//             }

//             return response.json();
//         })
//         .then(function (data) {
//             Cards update karo
//             document.getElementById('totalEmployeesCount').innerText = data.totalEmployees;
//             document.getElementById('pendingApprovalsCount').innerText = data.pendingApprovals;
//             document.getElementById('approvedThisMonthCount').innerText = data.approvedThisMonth;
//             document.getElementById('rejectedThisMonthCount').innerText = data.rejectedThisMonth;

//             Last refresh time update karo
//             const now = new Date();
//             document.getElementById('lastRefreshDisplay').innerText =
//                 now.toLocaleTimeString();
//         })
//         .catch(function (error) {
//             console.error('Dashboard stats error:', error);

//             Error aaye toh dash par "-" dikhao
//             document.getElementById('totalEmployeesCount').innerText = '-';
//             document.getElementById('pendingApprovalsCount').innerText = '-';
//             document.getElementById('approvedThisMonthCount').innerText = '-';
//             document.getElementById('rejectedThisMonthCount').innerText = '-';
//         });
// }