document.addEventListener('DOMContentLoaded', () => {
    loadEmployees();
    setupSalaryForm();
});

// adminSalary.js mein
document.getElementById('effectiveFrom').addEventListener('change', function () {
    const selectedDate = new Date(this.value);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    if (selectedDate > today) {
        alert('⚠️ Warning: Ye salary future date se lagu hogi. Agar aaj se chahiye toh aaj ki date select karein.');
    }
});

async function loadEmployees() {
    const token = localStorage.getItem('token');
    const select = document.getElementById('employeeId');

    try {
        const response = await fetch('/api/users/employees', {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        const employees = await response.json();

        employees.forEach(emp => {
            const option = document.createElement('option');
            option.value = emp.id;
            option.textContent = `${emp.fullName} (${emp.email})`;
            select.appendChild(option);
        });
    } catch (error) {
        console.error('Error loading employees:', error);
    }
}

function setupSalaryForm() {
    const form = document.getElementById('salaryForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        const token = localStorage.getItem('token');
        const data = {
            userId: parseInt(document.getElementById('employeeId').value), // ✅ UserId yahan se le rahe hain
            baseSalary: parseFloat(document.getElementById('baseSalary').value),
            perDayDeduction: parseFloat(document.getElementById('perDayDeduction').value),
            effectiveFrom: document.getElementById('effectiveFrom').value
        };

        try {
            const response = await fetch('/api/salary/set', {
                method: 'POST',
                headers: {
                    'Authorization': `Bearer ${token}`,
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(data)
            });

            if (response.ok) {
                alert('✅ Salary updated successfully!');
                form.reset();
            } else {
                const errorData = await response.json().catch(() => ({}));
                alert('❌ Error: ' + (errorData.message || 'Failed to update salary'));
            }
        } catch (error) {
            console.error('Error:', error);
            alert('Failed to update salary. Check console.');
        }
    });
}

// function setupSalaryForm() {
//     document.getElementById('salaryForm').addEventListener('submit', async (e) => {
//         e.preventDefault();

//         const token = localStorage.getItem('token');
//         const data = {
//             userId: parseInt(document.getElementById('employeeId').value),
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
//                 alert('Salary updated successfully! ✅');
//                 document.getElementById('salaryForm').reset();
//             } else {
//                 const error = await response.json();
//                 alert('Error: ' + error.message);
//             }
//         } catch (error) {
//             console.error('Error:', error);
//             alert('Failed to update salary');
//         }
//     });
// }