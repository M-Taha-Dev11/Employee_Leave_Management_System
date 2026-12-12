namespace LeaveManagementSystem.Models
{
    public class Salary
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal PerDayDeduction { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation Property
        public User User { get; set; }

    }
}
