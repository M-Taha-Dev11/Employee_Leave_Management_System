// Authentication Functions
const auth = {
    // Check if user is logged in
    isLoggedIn: function () {
        return api.getToken() !== null;
    },

    // Get current user role
    getUserRole: function () {
        const user = api.getUser();
        return user ? user.role : null;
    },

    // Login function
    login: async function (email, password) {
        try {
            const response = await api.post('/auth/login', { email, password });

            if (response && response.token) {
                api.setToken(response.token);
                api.setUser({
                    userId: response.userId,
                    fullName: response.fullName,
                    email: response.email,
                    role: response.role
                });
                return { success: true, user: api.getUser() };
            }

            return { success: false, message: 'Invalid credentials' };
        } catch (error) {
            return { success: false, message: error.message };
        }
    },

    // Logout function
    logout: function () {
        api.removeToken();
        window.location.href = '/Account/Login';
    },

    // Update Navbar based on login status
    updateNavbar: function () {
        const navMenu = document.getElementById('navMenu');
        if (!navMenu) return;

        if (this.isLoggedIn()) {
            const user = api.getUser();
            const role = user.role;

            let menuItems = '';

            if (role === 'Employee') {
                menuItems = `
                    <li class="nav-item">
                        <a class="nav-link" href="/Employee/Dashboard">
                            <i class="bi bi-speedometer2"></i> Dashboard
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Employee/ApplyLeave">
                            <i class="bi bi-plus-circle"></i> Apply Leave
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Employee/MyLeaves">
                            <i class="bi bi-list-check"></i> My Leaves
                        </a>
                    </li>
                       <li class="nav-item"><a class="nav-link" href="/Employee/RequestExtraLeave"><i class="bi bi-exclamation-triangle"></i> Extra Leave Request</a></li>

                       <li class="nav-item"><a class="nav-link" href="/Employee/MyExtraLeaves"><i class="bi bi-list-ul"></i> My Extra Leaves</a></li>

                       <li class="nav-item"><a class="nav-link" href="/Employee/Salary"><i class="bi bi-cash-stack"></i> My Salary</a></li>
                `;
            } else if (role === 'Manager' || role === 'Admin') {
                menuItems = `
                    <li class="nav-item">
                        <a class="nav-link" href="/Admin/Dashboard">
                            <i class="bi bi-speedometer2"></i> Dashboard
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Admin/ManageLeaves">
                            <i class="bi bi-check2-square"></i> Manage Leaves
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Admin/ManageExtraLeaves">
                            <i class="bi bi-check2-square"></i> Extra Leave Requests
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Admin/ManageSalary">
                            <i class="bi bi-check2-square"></i> Manage Salary
                        </a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" href="/Admin/ManageUsers">
                            <i class="bi bi-people"></i> Manage Employees
                        </a>
                    </li>
                `;
            }

            menuItems += `
                <li class="nav-item dropdown">
                    <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">
                        <i class="bi bi-person-circle"></i> ${user.fullName}
                    </a>
                    <ul class="dropdown-menu dropdown-menu-end">
                        <li><span class="dropdown-item-text text-muted">Role: ${user.role}</span></li>
                        <li><hr class="dropdown-divider"></li>
                        <li><a class="dropdown-item" href="#" onclick="auth.logout(); return false;">
                            <i class="bi bi-box-arrow-right"></i> Logout
                        </a></li>
                    </ul>
                </li>
            `;

            navMenu.innerHTML = menuItems;
        } else {
            navMenu.innerHTML = `
                <li class="nav-item">
                    <a class="nav-link" href="/Account/Login">
                        <i class="bi bi-box-arrow-in-right"></i> Login
                    </a>
                </li>
            `;
        }
    }
};

// Page load hone par navbar update karo
document.addEventListener('DOMContentLoaded', function () {
    auth.updateNavbar();
});

