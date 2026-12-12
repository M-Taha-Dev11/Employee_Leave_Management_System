namespace LeaveManagementSystem.Models
{
    public class ExtraLeaveRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime AppliedDate { get; set; }
        public string? AdminRemarks { get; set; }
        public int? ReviewedById { get; set; }
        public DateTime? ReviewedDate { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public LeaveType LeaveType { get; set; }
        public User ReviewedBy { get; set; }
    }
}
