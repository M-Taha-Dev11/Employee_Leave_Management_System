using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagementSystem.Controllers.Api
{
    [Route("api/extraleaves")] // ✅ Ab route /api/extraleaves hoga
    [ApiController]
    public class ExtraLeavesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExtraLeavesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        //[HttpPost("request")]
        //[Authorize]
        //public async Task<IActionResult> RequestExtraLeave([FromBody] ExtraLeaveRequestDto dto)
        //{
        //    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        //    // ✅ 1. CHECK NORMAL LEAVES FOR OVERLAP
        //    bool isOverlappingNormal = await _context.Leaves.AnyAsync(l =>
        //        l.UserId == userId &&
        //        l.Status != "Rejected" &&
        //        l.StartDate <= dto.EndDate &&
        //        l.EndDate >= dto.StartDate
        //    );

        //    // ✅ 2. CHECK EXTRA LEAVES FOR OVERLAP
        //    bool isOverlappingExtra = await _context.ExtraLeaveRequests.AnyAsync(el =>
        //        el.UserId == userId &&
        //        el.Status != "Rejected" &&
        //        el.StartDate <= dto.EndDate &&
        //        el.EndDate >= dto.StartDate
        //    );

        //    // ✅ 3. Agar dono mein se kisi mein bhi overlap hai, toh reject kar do
        //    if (isOverlappingNormal || isOverlappingExtra)
        //    {
        //        return BadRequest(new { message = "You already have a leave (normal or extra) pending or approved for these dates." });
        //    }

        //    // ... (Yahan tumhara purana code rahega jo ExtraLeaveRequest create karta hai) ...

        //    var request = new ExtraLeaveRequest { /* ... */ };
        //    _context.ExtraLeaveRequests.Add(request);
        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Extra leave request submitted successfully!" });
        //}

        [HttpPost("request")]
        [Authorize]
        public async Task<IActionResult> RequestExtraLeave([FromBody] ExtraLeaveRequestDto dto)
        {
            try // ✅ Try-Catch lagaya taaki exact error pakad sakein
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                if (dto.StartDate > dto.EndDate)
                {
                    return BadRequest(new { message = "Start date cannot be after end date." });
                }

                // 1. Normal Leaves Overlap Check
                bool isOverlappingNormal = await _context.Leaves.AnyAsync(l =>
                    l.UserId == userId &&
                    (l.Status == "Pending" || l.Status == "Approved") &&
                    l.StartDate <= dto.EndDate &&
                    l.EndDate >= dto.StartDate
                );

                // 2. Extra Leaves Overlap Check
                bool isOverlappingExtra = await _context.ExtraLeaveRequests.AnyAsync(el =>
                    el.UserId == userId &&
                    (el.Status == "Pending" || el.Status == "Approved") &&
                    el.StartDate <= dto.EndDate &&
                    el.EndDate >= dto.StartDate
                );

                if (isOverlappingNormal || isOverlappingExtra)
                {
                    return BadRequest(new { message = "You already have a leave (normal or extra) pending or approved for these dates." });
                }

                int totalDays = (dto.EndDate - dto.StartDate).Days + 1;

                var request = new ExtraLeaveRequest
                {
                    UserId = userId,
                    LeaveTypeId = dto.LeaveTypeId,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    TotalDays = totalDays,
                    Reason = dto.Reason,
                    Status = "Pending",
                    AppliedDate = DateTime.Now
                };

                _context.ExtraLeaveRequests.Add(request);

                // ⚠️ YAHAN CRASH HO RAHA HOGA AGAR LeaveTypes TABLE NAHI HAI
                await _context.SaveChangesAsync();

                return Ok(new { message = "Extra leave request submitted successfully!" });
            }
            catch (Exception ex)
            {
                // ✅ YE LINE MAGIC KAREGI: Ab HTML ki jagah exact error JSON mein aayega
                return StatusCode(500, new
                {
                    message = "Server Error: " + ex.Message,
                    innerError = ex.InnerException?.Message // Agar SQL error hai toh ye batayega
                });
            }
        }

        // ✅ Employee: Apni extra leave requests dekhna
        [HttpGet("my-requests")]
        [Authorize]
        public async Task<IActionResult> GetMyExtraLeaveRequests()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var requests = await _context.ExtraLeaveRequests
                .Where(r => r.UserId == userId)
                .Include(r => r.LeaveType)
                .OrderByDescending(r => r.AppliedDate)
                .Select(r => new
                {
                    r.Id,
                    leaveType = r.LeaveType.Name,
                    r.StartDate,
                    r.EndDate,
                    r.TotalDays,
                    r.Reason,
                    r.Status,
                    r.AppliedDate,
                    r.AdminRemarks
                })
                .ToListAsync();

            return Ok(requests);
        }

        // ✅ Admin/Manager: Pending extra leave requests dekhna
        [HttpGet("pending")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetPendingExtraLeaveRequests()
        {
            var requests = await _context.ExtraLeaveRequests
                .Where(r => r.Status == "Pending")
                .Include(r => r.User)
                .Include(r => r.LeaveType)
                .OrderBy(r => r.AppliedDate)
                .Select(r => new
                {
                    r.Id,
                    employeeName = r.User.FullName,
                    employeeEmail = r.User.Email,
                    leaveType = r.LeaveType.Name,
                    r.StartDate,
                    r.EndDate,
                    r.TotalDays,
                    r.Reason,
                    r.Status,
                    r.AppliedDate
                })
                .ToListAsync();

            return Ok(requests);
        }

        // ✅ Admin/Manager: Extra leave approve karna (with salary deduction)
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveExtraLeave(int id, [FromBody] ApprovalDto dto)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var request = await _context.ExtraLeaveRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound(new { message = "Request not found" });

            // Request approve karo
            request.Status = "Approved";
            request.AdminRemarks = dto.Remarks;
            request.ReviewedById = adminId;
            request.ReviewedDate = DateTime.Now;

            // ✅ Salary deduction calculate karo
            var currentSalary = await _context.Salaries
                .Where(s => s.UserId == request.UserId && s.EffectiveTo == null)
                .FirstOrDefaultAsync();

            if (currentSalary != null)
            {
                decimal totalDeduction = currentSalary.PerDayDeduction * request.TotalDays;

                // Deduction record create karo
                var deduction = new SalaryDeduction
                {
                    UserId = request.UserId,
                    ExtraLeaveRequestId = request.Id,
                    DeductionDate = DateTime.Today,
                    DaysDeducted = request.TotalDays,
                    AmountDeducted = totalDeduction,
                    Reason = $"Extra leave approved: {dto.Remarks}",
                    CreatedAt = DateTime.Now
                };

                _context.SalaryDeductions.Add(deduction);
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Extra leave approved and salary deduction recorded!" });
        }

        // ✅ Admin/Manager: Extra leave reject karna
        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RejectExtraLeave(int id, [FromBody] ApprovalDto dto)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var request = await _context.ExtraLeaveRequests.FindAsync(id);

            if (request == null)
                return NotFound(new { message = "Request not found" });

            request.Status = "Rejected";
            request.AdminRemarks = dto.Remarks;
            request.ReviewedById = adminId;
            request.ReviewedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Extra leave rejected!" });
        }
    }
}