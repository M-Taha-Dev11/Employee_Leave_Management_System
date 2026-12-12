using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Models
{
    public class Leave
    {
        public int Id { get; set; }

        // Employee Relationship
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        // Leave Type Relationship
        public int LeaveTypeId { get; set; }
        [ForeignKey("LeaveTypeId")]
        public LeaveType LeaveType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; } // NEW: Total din calculate karne ke liye

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public DateTime AppliedDate { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string? AdminRemarks { get; set; }

        // NEW: Kis manager ne approve/reject kiya
        public int? ReviewedById { get; set; }
        [ForeignKey("ReviewedById")]
        public User? ReviewedBy { get; set; }
    }
}