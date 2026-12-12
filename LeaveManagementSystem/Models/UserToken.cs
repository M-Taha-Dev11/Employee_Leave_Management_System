using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class UserToken
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        [MaxLength(255)]
        public string Token { get; set; } // Secure random string

        [MaxLength(50)]
        public string TokenType { get; set; } // "PasswordReset" ya "EmailVerification"

        public DateTime ExpiresAt { get; set; }
    }
}