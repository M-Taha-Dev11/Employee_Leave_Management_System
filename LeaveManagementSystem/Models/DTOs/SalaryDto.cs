namespace LeaveManagementSystem.Models.DTOs
{
    public class SalaryDto
    {
        public decimal BaseSalary { get; set; }
        public decimal PerDayDeduction { get; set; }
        public DateTime EffectiveFrom { get; set; }
    }

    public class SalaryHistoryDto
    {
        public int Id { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal PerDayDeduction { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }


    public class SalaryDeductionDto
    {
        public int Id { get; set; }
        public DateTime DeductionDate { get; set; }
        public int DaysDeducted { get; set; }
        public decimal AmountDeducted { get; set; }
        public string Reason { get; set; }
    }

}
