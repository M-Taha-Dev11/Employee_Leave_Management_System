using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ApplicationDbContext _context;

        public LeaveService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Employee Leave Apply Kare

        public async Task<(bool success, string message)> ApplyLeaveAsync(int userId, LeaveRequestDto request)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return (false, "User not found.");
            }

            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;

            // STEP 1: Check karo ki kya naya mahina shuru ho gaya hai?
            if (user.LastResetDate == null || user.LastResetDate.Value.Month != currentMonth)
            {
                user.LeavesUsed = 0;               // Purani leaves reset
                user.LastResetDate = DateTime.Now; // Reset date update
            }

            // STEP 2: Kitne din ki leave chahiye?
            int totalDays = (request.EndDate - request.StartDate).Days + 1;

            // STEP 3: DATABASE SE DIRECT COUNT KARO (Approved + Pending DONO)
            // EF.Functions ki jagah direct .Month aur .Year use karo (Ye EF Core mein perfectly kaam karta hai)
            int totalLeavesAlreadyApplied = await _context.Leaves
                .Where(l => l.UserId == userId &&
                            (l.Status == "Approved" || l.Status == "Pending") &&
                            l.StartDate.Month == currentMonth &&
                            l.StartDate.Year == currentYear)
                .SumAsync(l => l.TotalDays);

            // STEP 4: Check karo ki quota bacha hai ya nahi
            if (totalLeavesAlreadyApplied + totalDays > user.TotalLeavesAllowed)
            {
                int remaining = user.TotalLeavesAllowed - totalLeavesAlreadyApplied;
                return (false, $"Insufficient leave balance. You only have {remaining} days remaining this month. (Already applied/pending: {totalLeavesAlreadyApplied})");
            }

            // STEP 5: Leave entry daalo
            var newLeave = new Leave
            {
                UserId = userId,
                LeaveTypeId = request.LeaveTypeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TotalDays = totalDays,
                Reason = request.Reason,
                Status = "Pending",
                AppliedDate = DateTime.Now
            };
            _context.Leaves.Add(newLeave);

            // STEP 6: User ki LeavesUsed property ko bhi update kar do taaki DB consistent rahe
            user.LeavesUsed = totalLeavesAlreadyApplied + totalDays;

            await _context.SaveChangesAsync();

            return (true, "Leave applied successfully!");
        }

        //public async Task<(bool success, string message)> ApplyLeaveAsync(int userId, LeaveRequestDto request)
        //{
        //    var user = await _context.Users.FindAsync(userId);
        //    if (user == null)
        //    {
        //        return (false, "User not found.");
        //    }

        //    int currentMonth = DateTime.Now.Month;

        //    // STEP 1: Check karo ki kya naya mahina shuru ho gaya hai?
        //    // LastResetDate DateTime? hai, isliye .Value.Month use karenge
        //    if (user.LastResetDate == null || user.LastResetDate.Value.Month != currentMonth)
        //    {
        //        user.LeavesUsed = 0;               // Purani leaves reset
        //        user.LastResetDate = DateTime.Now; // Reset date update
        //    }

        //    // STEP 2: Kitne din ki leave chahiye?
        //    int totalDays = (request.EndDate - request.StartDate).Days + 1;

        //    // STEP 3: Check karo ki quota bacha hai ya nahi
        //    // TotalLeavesAllowed use karo, MonthlyQuota nahi!
        //    if (user.LeavesUsed + totalDays > user.TotalLeavesAllowed)
        //    {
        //        int remaining = user.TotalLeavesAllowed - user.LeavesUsed;
        //        return (false, $"Insufficient leave balance. You only have {remaining} days remaining this month.");
        //    }

        //    // STEP 4: Leave entry daalo
        //    var newLeave = new Leave
        //    {
        //        UserId = userId,
        //        LeaveTypeId = request.LeaveTypeId,
        //        StartDate = request.StartDate,
        //        EndDate = request.EndDate,
        //        TotalDays = totalDays,
        //        Reason = request.Reason,
        //        Status = "Pending",
        //        AppliedDate = DateTime.Now
        //    };
        //    _context.Leaves.Add(newLeave);

        //    // STEP 5: LeavesUsed badhao
        //    user.LeavesUsed += totalDays;

        //    await _context.SaveChangesAsync();

        //    return (true, "Leave applied successfully!");
        //}

        public async Task<List<LeaveResponseDto>> GetMyLeavesAsync(int userId)
        {
            var leaves = await _context.Leaves
                .Where(l => l.UserId == userId)
                .Include(l => l.LeaveType)
                .OrderByDescending(l => l.AppliedDate)
                .Select(l => new LeaveResponseDto
                {
                    Id = l.Id,
                    EmployeeName = l.User.FullName,
                    LeaveType = l.LeaveType.Name,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    TotalDays = l.TotalDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    AppliedDate = l.AppliedDate,
                    AdminRemarks = l.AdminRemarks
                })
                .ToListAsync();

            return leaves;
        }

        // Employee apna leave balance dekhe
        public async Task<(int total, int used, int remaining)> GetLeaveBalanceAsync(int userId)
        {
            // 1. User ko database se fresh data ke sath lao (AsNoTracking se cache bypass hota hai)
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return (0, 0, 0);
            }

            // 2. Monthly Reset Check (Agar naya mahina hai toh balance reset karo)
            // Note: Reset ke liye humein tracked entity chahiye, isliye dobara fetch karte hain
            var trackedUser = await _context.Users.FindAsync(userId);
            await CheckAndResetLeavesAsync(trackedUser);

            // 3. DYNAMIC CALCULATION: Current month ki sirf "Approved" leaves count karo
            int currentMonth = DateTime.Now.Month;
            int currentYear = DateTime.Now.Year;

            int actualUsedLeaves = await _context.Leaves
                .Where(l => l.UserId == userId
                    && l.Status == "Approved"
                    && l.StartDate.Month == currentMonth
                    && l.StartDate.Year == currentYear)
                .SumAsync(l => (int?)l.TotalDays) ?? 0;

            // 4. Database mein LeavesUsed column ko sync kar do (taake future mein bhi sahi rahe)
            if (trackedUser.LeavesUsed != actualUsedLeaves)
            {
                trackedUser.LeavesUsed = actualUsedLeaves;
                await _context.SaveChangesAsync();
            }

            // 5. Final calculation
            int total = trackedUser.TotalLeavesAllowed;
            int used = actualUsedLeaves; // Yeh ab hamesha 100% accurate hoga!
            int remaining = total - used;

            return (total, used, remaining);
        }

        // Admin/Manager pending leaves dekhe
        public async Task<List<LeaveResponseDto>> GetPendingLeavesAsync()
        {
            var leaves = await _context.Leaves
                .Where(l => l.Status == "Pending")
                .Include(l => l.User)
                .Include(l => l.LeaveType)
                .OrderBy(l => l.AppliedDate)
                .Select(l => new LeaveResponseDto
                {
                    Id = l.Id,
                    EmployeeName = l.User.FullName,
                    LeaveType = l.LeaveType.Name,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    TotalDays = l.TotalDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    AppliedDate = l.AppliedDate,
                    AdminRemarks = l.AdminRemarks
                })
                .ToListAsync();

            return leaves;
        }

        // Manager leave approve kare
        public async Task<bool> ApproveLeaveAsync(int leaveId, int managerId, string remarks)
        {
            // 1. Leave aur User ko fetch karo
            var leave = await _context.Leaves
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == leaveId);

            if (leave == null || leave.Status != "Pending")
            {
                return false;
            }

            // 2. Monthly Reset Trigger karo (Taake agar mahina change hua ho toh balance reset ho jaye)
            await CheckAndResetLeavesAsync(leave.User);

            // 3. CURRENT MONTH ki already APPROVED leaves count karo (Double Safety)
            int currentMonth = leave.StartDate.Month;
            int currentYear = leave.StartDate.Year;

            int approvedThisMonth = await _context.Leaves
                .Where(l => l.UserId == leave.UserId
                    && l.Status == "Approved"
                    && l.StartDate.Month == currentMonth
                    && l.StartDate.Year == currentYear)
                .SumAsync(l => (int?)l.TotalDays) ?? 0;

            int quota = leave.User.TotalLeavesAllowed;

            // 4. Check karo: (Already Approved + New Leave) > Quota?
            if (approvedThisMonth + leave.TotalDays > quota)
            {
                // Auto-Reject kar do agar limit exceed ho rahi ho
                leave.Status = "Rejected";
                leave.AdminRemarks = "Auto-Rejected: Monthly leave limit exceeded at the time of approval.";
                leave.ReviewedById = managerId;
                await _context.SaveChangesAsync();
                return false;
            }

            // 5. Leave ko Approve karo
            leave.Status = "Approved";
            leave.AdminRemarks = string.IsNullOrWhiteSpace(remarks) ? "Approved" : remarks;
            leave.ReviewedById = managerId;

            // 6. User ka LeavesUsed update karo (Current month ka total approved)
            leave.User.LeavesUsed = approvedThisMonth + leave.TotalDays;

            await _context.SaveChangesAsync();
            return true;
        }
        // Manager leave reject kare
        public async Task<bool> RejectLeaveAsync(int leaveId, int managerId, string remarks)
        {
            var leave = await _context.Leaves.FindAsync(leaveId);

            if (leave == null || leave.Status != "Pending")
            {
                return false;
            }

            // Leave ko reject karo
            leave.Status = "Rejected";
            leave.AdminRemarks = remarks;
            leave.ReviewedById = managerId;

            await _context.SaveChangesAsync();
            return true;
        }

        // 👇 YEH NAYA METHOD ADD KARO 👇
        private async Task CheckAndResetLeavesAsync(User user)
        {
            var now = DateTime.Now;

            // Pehli baar hai toh sirf date set kar do
            if (!user.LastResetDate.HasValue)
            {
                user.LastResetDate = now;
                await _context.SaveChangesAsync();
                return;
            }

            var last = user.LastResetDate.Value;

            // Month comparison (year change bhi handle karta hai)
            int lastMonthIndex = last.Year * 12 + last.Month;
            int currentMonthIndex = now.Year * 12 + now.Month;

            // Agar same mahina hai toh kuch nahi karna
            if (currentMonthIndex <= lastMonthIndex)
                return;

            // Naya mahina shuru ho gaya -> Fresh quota
            int monthlyQuota = await _context.LeaveTypes
                .Where(lt => lt.Name == "Casual Leave")
                .Select(lt => lt.MonthlyQuota)
                .FirstOrDefaultAsync();

            if (monthlyQuota <= 0) monthlyQuota = 2; // Fallback

            user.LeavesUsed = 0;                    // Purani leaves expire
            user.TotalLeavesAllowed = monthlyQuota; // Fresh monthly quota
            user.LastResetDate = now;

            await _context.SaveChangesAsync();

            Console.WriteLine($"✅ Monthly reset: {user.FullName} | Quota: {monthlyQuota} | Month: {now:MMMM yyyy}");
        }

    }
}