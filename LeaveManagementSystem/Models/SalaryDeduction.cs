namespace LeaveManagementSystem.Models
{
    public class SalaryDeduction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ExtraLeaveRequestId { get; set; }
        public DateTime DeductionDate { get; set; }
        public int DaysDeducted { get; set; }
        public decimal AmountDeducted { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public ExtraLeaveRequest ExtraLeaveRequest { get; set; }
    }
}
