using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.DTOs
{
    public class LeaveRequestDto
    {
        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
     
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty; // 👈 Default value add ki
    }
}