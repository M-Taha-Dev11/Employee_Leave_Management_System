namespace LeaveManagementSystem.Models.DTOs
{
    public class SalarySetDto
    {
        public int UserId { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal PerDayDeduction { get; set; }
        public DateTime EffectiveFrom { get; set; }

    }
}
