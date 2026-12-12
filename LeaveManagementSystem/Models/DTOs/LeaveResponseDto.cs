namespace LeaveManagementSystem.Models.DTOs
{
    public class LeaveResponseDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; }
        public string LeaveType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime AppliedDate { get; set; }
        public string? AdminRemarks { get; set; }
    }
}