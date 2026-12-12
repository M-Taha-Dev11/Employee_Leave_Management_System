using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models;
using System.Security.Claims;

namespace LeaveManagementSystem.Controllers.Api
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // ✅ NO Include! Seedha user fetch karo
                var currentUser = await _context.Users.FindAsync(currentUserId);

                if (currentUser == null)
                    return Unauthorized(new { message = "User not found" });

                // ✅ RoleId check karo: 1=Admin, 2=Manager, 3=Employee
                bool isManager = (currentUser.RoleId == 2);

                // 1. Total Employees Count (RoleId = 3)
                var employeesQuery = _context.Users.Where(u => u.RoleId == 3);
                if (isManager)
                {
                    employeesQuery = employeesQuery.Where(u => u.ManagerId == currentUserId);
                }
                var totalEmployees = await employeesQuery.CountAsync();

                // 2. Pending NORMAL Leaves Count
                var pendingLeavesQuery = _context.Leaves.Where(l => l.Status == "Pending");
                if (isManager)
                {
                    pendingLeavesQuery = pendingLeavesQuery.Where(l => l.User.ManagerId == currentUserId);
                }
                var pendingNormalLeaves = await pendingLeavesQuery.CountAsync();


                // 3. Pending EXTRA Leaves Count
                var pendingExtraLeavesQuery = _context.ExtraLeaveRequests.Where(l => l.Status == "Pending");
                if (isManager)
                {
                    pendingExtraLeavesQuery = pendingExtraLeavesQuery.Where(l => l.User.ManagerId == currentUserId);
                }
                var pendingExtraLeaves = await pendingExtraLeavesQuery.CountAsync();


                // 4. This Month Stats
                var currentMonthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var approvedThisMonth = await _context.Leaves
                    .Where(l => l.Status == "Approved" && l.AppliedDate >= currentMonthStart)
                    .CountAsync();

                var rejectedThisMonth = await _context.Leaves
                    .Where(l => l.Status == "Rejected" && l.AppliedDate >= currentMonthStart)
                    .CountAsync();

                // ✅ CHANGE: Ab dono counts ALAG-ALAG bhej rahe hain (combine nahi)
                return Ok(new
                {
                    totalEmployees = totalEmployees,
                    pendingApprovals = pendingNormalLeaves,      // ✅ Sirf NORMAL leaves
                    extraLeavesPending = pendingExtraLeaves,     // ✅ NAYA: Sirf EXTRA leaves
                    approvedThisMonth = approvedThisMonth,
                    rejectedThisMonth = rejectedThisMonth
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching dashboard stats",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

    }
}