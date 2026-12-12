using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models;
using Microsoft.Reporting.NETCore; 
using System.Data;
using System.Security.Claims;  
using Microsoft.AspNetCore.Authorization;


namespace LeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {

        private readonly ApplicationDbContext _context;


        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }





        [HttpGet]
        public IActionResult GenerateEmployeeReport(
            [FromQuery] string format = "PDF",      // ✅ NAYA: Format parameter (PDF ya EXCEL)
            [FromQuery] string search = "",
            [FromQuery] string fromDate = "",
            [FromQuery] string toDate = "")
        {
            try
            {
                // 1. Current User ka Role check karo (Admin vs Manager)
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentUser = _context.Users.Find(currentUserId);
                bool isManager = currentUser?.RoleId == 2;

                // 2. Base Query: Sirf Employees
                var query = _context.Users.Where(u => u.RoleId == 3);

                // 3. Agar Manager hai, toh sirf uske employees
                if (isManager)
                {
                    query = query.Where(u => u.ManagerId == currentUserId);
                }

                // 4. ✅ SEARCH FILTER APPLY KARO
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));
                }

                // 5. ✅ DATE FILTERS APPLY KARO
                if (!string.IsNullOrWhiteSpace(fromDate))
                {
                    DateTime parsedFromDate = DateTime.Parse(fromDate);
                    query = query.Where(u => u.CreatedAt >= parsedFromDate); // ⚠️ CreatedAt ko apne actual column name se match karna
                }

                if (!string.IsNullOrWhiteSpace(toDate))
                {
                    // End of day tak include karne ke liye
                    DateTime parsedToDate = DateTime.Parse(toDate).AddDays(1).AddTicks(-1);
                    query = query.Where(u => u.CreatedAt <= parsedToDate);
                }

                // 6. Filtered data ko memory mein lao (Ab ye sirf matching rows uthayega, super fast!)
                var employees = query.Select(u => new
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email
                }).ToList();

                // 7. DataTable banao
                DataTable dt = new DataTable();
                dt.TableName = "EmployeeDataSet"; // ⚠️ Ye naam RDLC ke dataset se EXACT match hona chahiye
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("FullName", typeof(string));
                dt.Columns.Add("Email", typeof(string));

                foreach (var emp in employees)
                {
                    dt.Rows.Add(emp.Id, emp.FullName, emp.Email);
                }

                // 8. LocalReport setup karo
                LocalReport localReport = new LocalReport();
                string reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "EmployeeReport.rdlc");

                if (!System.IO.File.Exists(reportPath))
                {
                    return NotFound($"Report file not found at: {reportPath}");
                }

                localReport.ReportPath = reportPath;

                // 9. Dataset bind karo
                ReportDataSource rds = new ReportDataSource("EmployeeDataSet", dt);
                localReport.DataSources.Clear();
                localReport.DataSources.Add(rds);

                // 10. ✅ FORMAT KE HISAB SE RENDER KARO (PDF ya EXCEL)
                Warning[] warnings;
                string[] streamIds;
                string mimeType = string.Empty;
                string encoding = string.Empty;
                string extension = string.Empty;

                // Agar format "EXCEL" hai toh "EXCELOPENXML" use karo, warna "PDF"
                string renderFormat = format.ToUpper() == "EXCEL" ? "EXCELOPENXML" : "PDF";

                byte[] bytes = localReport.Render(
                    renderFormat,
                    null,
                    out mimeType,
                    out encoding,
                    out extension,
                    out streamIds,
                    out warnings
                );

                // 11. ✅ FILE NAME AUR MIME TYPE DYNAMICALLY SET KARO
                string fileExtension = format.ToUpper() == "EXCEL" ? "xlsx" : "pdf";
                string correctMimeType = format.ToUpper() == "EXCEL"
                    ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    : "application/pdf";

                string fileName = $"Employee_Report_{DateTime.Now:yyyyMMdd}.{fileExtension}";

                // 12. File return karo
                return File(bytes, correctMimeType, fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error generating report: {ex.Message} \n Inner: {ex.InnerException?.Message}");
            }
        }


        // GET: /Admin/Dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: /Admin/ManageLeaves
        public IActionResult ManageLeaves()
        {
            return View();
        }

        // GET: /Admin/ManageUsers
        public IActionResult ManageUsers()
        {
            return View();
        }
        public IActionResult ManageExtraLeaves()
        {
            return View();
        }

        public IActionResult ManageSalary()
        {
            return View();
        }


    }
}
