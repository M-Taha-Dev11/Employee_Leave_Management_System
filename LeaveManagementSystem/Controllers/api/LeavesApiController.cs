using LeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Models.DTOs;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagementSystem.Controllers.Api
{
    //[Route("api/[controller]")]
    [Route("api/leaves")]
    [ApiController]
    [Authorize] // 👈 Yeh ensure karta hai ke sirf logged-in users hi in APIs ko use kar sakein
    public class LeavesApiController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ApplicationDbContext _context;

        public LeavesApiController(ApplicationDbContext context, ILeaveService leaveService)
        {
            _leaveService = leaveService;
            _context = context;

        }

        // Helper method: Logged-in user ka ID nikalne ke liye
        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim);
        }

        private string GetUserRole()
        {
            return User.FindFirstValue(ClaimTypes.Role);
        }


        [HttpPost("apply")]
        [Authorize]
        public async Task<IActionResult> ApplyLeave([FromBody] LeaveRequestDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // 1. Basic Validation
                if (dto.StartDate > dto.EndDate)
                {
                    return BadRequest(new { message = "Start date cannot be after end date." });
                }

                // 2. CHECK NORMAL LEAVE TABLE FOR OVERLAP
                bool isOverlappingNormal = await _context.Leaves.AnyAsync(l =>
                    l.UserId == userId &&
                    (l.Status == "Pending" || l.Status == "Approved") &&
                    l.StartDate <= dto.EndDate &&
                    l.EndDate >= dto.StartDate
                );

                // 3. CHECK EXTRA LEAVE TABLE FOR OVERLAP
                bool isOverlappingExtra = await _context.ExtraLeaveRequests.AnyAsync(el =>
                    el.UserId == userId &&
                    (el.Status == "Pending" || el.Status == "Approved") &&
                    el.StartDate <= dto.EndDate &&
                    el.EndDate >= dto.StartDate
                );

                // 4. FINAL DECISION: Agar kisi ek mein bhi overlap hai, toh BLOCK!
                if (isOverlappingNormal || isOverlappingExtra)
                {
                    return BadRequest(new
                    {
                        message = "You already have a leave (normal or extra) pending or approved for these dates."
                    });
                }

                // 5. ✅ LEAVE QUOTA CHECK (TUMHARE EXACT MODEL KE MUTABIQ)
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "User not found" });
                }

                // Month change check karo (Agar naya mahina hai, toh LeavesUsed reset kar do)
                var today = DateTime.Today;
                if (user.LastResetDate == null || user.LastResetDate.Value.Month != today.Month)
                {
                    user.LeavesUsed = 0; // ✅ Tumhare model ke mutabiq
                    user.LastResetDate = today;
                }

                int totalDays = (dto.EndDate - dto.StartDate).Days + 1;

                // ✅ Quota check: LeavesUsed + totalDays <= TotalLeavesAllowed
                if (user.LeavesUsed + totalDays > user.TotalLeavesAllowed)
                {
                    return BadRequest(new
                    {
                        message = $"Leave quota exceeded. You only have {user.TotalLeavesAllowed - user.LeavesUsed} days remaining this month. Please apply for extra leave."
                    });
                }

                // 6. Save Normal Leave
                var newLeave = new Leave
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

                _context.Leaves.Add(newLeave);

                // ✅ LeavesUsed update karo
                user.LeavesUsed += totalDays;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Leave applied successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error applying leave",
                    error = ex.Message
                });
            }
        }

        // 2. Apni Leave History Dekhna (GET)
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyLeaves()
        {
            int userId = GetUserId();
            var leaves = await _leaveService.GetMyLeavesAsync(userId);
            return Ok(leaves);
        }

        // 3. Apna Leave Balance Dekhna (GET)
        [HttpGet("my-balance")]
        public async Task<IActionResult> GetMyBalance()
        {
            int userId = GetUserId();
            var balance = await _leaveService.GetLeaveBalanceAsync(userId);
            return Ok(new
            {
                total = balance.total,
                used = balance.used,
                remaining = balance.remaining
            });
        }



        // ---------------------------------------------------------
        // ADMIN / MANAGER APIs
        // ---------------------------------------------------------

        // 4. Pending Leaves Dekhna (GET) - Sirf Admin/Manager ke liye
        [HttpGet("pending")]
        [Authorize(Roles = "Admin,Manager")] // 👈 Sirf Admin ya Manager access kar sakta hai
        public async Task<IActionResult> GetPendingLeaves()
        {
            var leaves = await _leaveService.GetPendingLeavesAsync();
            return Ok(leaves);
        }

        // 5. Leave Approve Karna (PUT)
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveLeave(int id, [FromBody] ApprovalDto request)
        {
            int managerId = GetUserId();
            bool isSuccess = await _leaveService.ApproveLeaveAsync(id, managerId, request.Remarks ?? "Approved");

            if (isSuccess)
            {
                return Ok(new { message = "Leave approved successfully!" });
            }
            return BadRequest(new { message = "Failed to approve leave." });
        }

        // 6. Leave Reject Karna (PUT)
        [HttpPut("{id}/reject")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RejectLeave(int id, [FromBody] ApprovalDto request)
        {
            int managerId = GetUserId();
            bool isSuccess = await _leaveService.RejectLeaveAsync(id, managerId, request.Remarks ?? "Rejected");

            if (isSuccess)
            {
                return Ok(new { message = "Leave rejected successfully!" });
            }
            return BadRequest(new { message = "Failed to reject leave." });
        }
    }

    // Chota sa DTO approve/reject remarks ke liye
    public class ApprovalDto
    {
        public string? Remarks { get; set; }
    }
}