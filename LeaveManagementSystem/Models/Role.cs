using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } // Admin, Manager, Employee

        // Ek role ke under bohat se users ho sakte hain
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}