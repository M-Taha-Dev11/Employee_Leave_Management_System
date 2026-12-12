using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveType
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Casual, Sick, Earned
        
        public int MonthlyQuota { get; set; } 
        
        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    }
}