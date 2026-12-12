using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        public DateTime? LastResetDate { get; set; }

        // Role Relationship
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role Role { get; set; }

        // Manager Relationship (Self-Referencing)
        public int? ManagerId { get; set; }
        [ForeignKey("ManagerId")]
        public User? Manager { get; set; }

        public int TotalLeavesAllowed { get; set; } = 0;
        public int LeavesUsed { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now; // NEW

        public decimal? CurrentSalary { get; set; }

        public string? ResetTokenHash { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public ICollection<User> Subordinates { get; set; } = new List<User>(); // Manager ke under wale employees
    }
}

