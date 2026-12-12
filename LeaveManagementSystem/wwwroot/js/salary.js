document.addEventListener('DOMContentLoaded', () => {
    loadCurrentSalary();
    loadSalaryHistory();
    loadDeductions();
});

// ✅ 1. CURRENT SALARY LOAD KARNA
async function loadCurrentSalary() {
    const token = localStorage.getItem('token');
    if (!token) return;

    try {
        const response = await fetch('/api/salary/current', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        const salaryEl = document.getElementById('currentSalary');
        const deductionEl = document.getElementById('perDayDeduction');

        if (response.ok) {
            const data = await response.json();
            if (salaryEl) salaryEl.innerText = '₹' + data.baseSalary.toLocaleString();
            if (deductionEl) deductionEl.innerText = '₹' + data.perDayDeduction.toLocaleString();
        } else {
            if (salaryEl) salaryEl.innerText = 'Not Set';
            if (deductionEl) deductionEl.innerText = 'N/A';
        }
    } catch (error) {
        console.error('Error loading current salary:', error);
    }
}

// ✅ 2. SALARY HISTORY LOAD KARNA
async function loadSalaryHistory() {
    const token = localStorage.getItem('token');
    const tbody = document.getElementById('salaryHistoryTableBody');
    if (!tbody) return;

    try {
        const response = await fetch('/api/salary/my-history', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        if (!response.ok) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted">No salary history found</td></tr>';
            return;
        }

        const history = await response.json();
        tbody.innerHTML = ''; // Clear purana data

        if (history.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted">No salary history found</td></tr>';
            return;
        }

        history.forEach(salary => {
            const statusBadge = salary.effectiveTo
                ? '<span class="badge bg-secondary">Previous</span>'
                : '<span class="badge bg-success">Current</span>';

            tbody.innerHTML += `
                <tr>
                    <td>₹${salary.baseSalary.toLocaleString()}</td>
                    <td>₹${salary.perDayDeduction.toLocaleString()}</td>
                    <td>${new Date(salary.effectiveFrom).toLocaleDateString()}</td>
                    <td>${salary.effectiveTo ? new Date(salary.effectiveTo).toLocaleDateString() : 'Present'}</td>
                    <td>${statusBadge}</td>
                </tr>
            `;
        });
    } catch (error) {
        console.error('Error loading salary history:', error);
        tbody.innerHTML = '<tr><td colspan="5" class="text-center text-danger">Error loading data</td></tr>';
    }
}

// ✅ 3. DEDUCTIONS LOAD KARNA
async function loadDeductions() {
    const token = localStorage.getItem('token');
    const tbody = document.getElementById('deductionsTableBody');
    if (!tbody) return;

    let totalDeduction = 0;

    try {
        const response = await fetch('/api/salary/my-deductions', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        if (!response.ok) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted">No deductions found</td></tr>';
            updateNetSalary(0);
            return;
        }

        const deductions = await response.json();
        tbody.innerHTML = ''; // Clear purana data

        if (deductions.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted">No deductions found</td></tr>';
            updateNetSalary(0);
            return;
        }

        deductions.forEach(ded => {
            totalDeduction += ded.amountDeducted;
            tbody.innerHTML += `
                <tr>
                    <td>${new Date(ded.deductionDate).toLocaleDateString()}</td>
                    <td><span class="badge bg-danger">${ded.daysDeducted} Days</span></td>
                    <td class="text-danger">-₹${ded.amountDeducted.toLocaleString()}</td>
                    <td>${ded.reason}</td>
                </tr>
            `;
        });

        document.getElementById('totalDeductions').innerText = '-₹' + totalDeduction.toLocaleString();
        updateNetSalary(totalDeduction);

    } catch (error) {
        console.error('Error loading deductions:', error);
        tbody.innerHTML = '<tr><td colspan="4" class="text-center text-danger">Error loading data</td></tr>';
    }
}

// Helper function to update Net Salary safely
async function updateNetSalary(deductionAmount) {
    const token = localStorage.getItem('token');
    try {
        const response = await fetch('/api/salary/current', {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (response.ok) {
            const data = await response.json();
            const net = data.baseSalary - deductionAmount;
            const netEl = document.getElementById('netSalary');
            if (netEl) netEl.innerText = '₹' + net.toLocaleString();
        }
    } catch (error) {
        console.error('Error calculating net salary:', error);
    }
}

// document.addEventListener('DOMContentLoaded', () => {
//     loadEmployees();
//     setupSalaryForm();
// });

// async function loadEmployees() {
//     const token = localStorage.getItem('token');
//     const select = document.getElementById('employeeId');

//     Loading state
//     select.innerHTML = '<option value="">Loading employees...</option>';

//     try {
//         const response = await fetch('/api/users/employees', {
//             headers: {
//                 'Authorization': `Bearer ${token}`,
//                 'Content-Type': 'application/json'
//             }
//         });

//         ✅ SAFE CHECK: Agar 404 ya 500 aaya, toh crash mat karo
//         if (!response.ok) {
//             console.error('Failed to load employees. Status:', response.status);
//             select.innerHTML = '<option value="">Error loading employees. Check console.</option>';
//             return;
//         }

//         const employees = await response.json();

//         Dropdown reset karo
//         select.innerHTML = '<option value="">Select Employee</option>';

//         Options add karo
//         employees.forEach(emp => {
//             const option = document.createElement('option');
//             option.value = emp.id;
//             option.textContent = `${emp.fullName} (${emp.email})`;
//             select.appendChild(option);
//         });

//     } catch (error) {
//         console.error('Error loading employees:', error);
//         select.innerHTML = '<option value="">Error loading employees</option>';
//     }
// }

// function setupSalaryForm() {
//     const form = document.getElementById('salaryForm');
//     if (!form) return; Safety check

//     form.addEventListener('submit', async (e) => {
//         e.preventDefault();

//         const token = localStorage.getItem('token');
//         const data = {
//             Note: Backend mein humne UserId parameter add karna hoga SetSalary mein, 
//             ya agar single user system hai toh adjust karna padega. 
//             Filhal ye basic structure hai:
//             baseSalary: parseFloat(document.getElementById('baseSalary').value),
//             perDayDeduction: parseFloat(document.getElementById('perDayDeduction').value),
//             effectiveFrom: document.getElementById('effectiveFrom').value
//         };

//         try {
//             const response = await fetch('/api/salary/set', {
//                 method: 'POST',
//                 headers: {
//                     'Authorization': `Bearer ${token}`,
//                     'Content-Type': 'application/json'
//                 },
//                 body: JSON.stringify(data)
//             });

//             if (response.ok) {
//                 alert('✅ Salary updated successfully!');
//                 form.reset();
//             } else {
//                 const errorData = await response.json().catch(() => ({}));
//                 alert('❌ Error: ' + (errorData.message || 'Failed to update salary'));
//             }
//         } catch (error) {
//             console.error('Error:', error);
//             alert('Failed to update salary. Check console.');
//         }
//     });
// }