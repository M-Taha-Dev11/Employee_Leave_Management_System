using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<Leave> Leaves { get; set; }

        // ✅ Ye 3 tables add karo
        public DbSet<ExtraLeaveRequest> ExtraLeaveRequests { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<SalaryDeduction> SalaryDeductions { get; set; }

        public DbSet<UserToken> UserTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Default Roles Seed Data
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Manager" },
                new Role { Id = 3, Name = "Employee" }
            );

            // Default Leave Types Seed Data
            modelBuilder.Entity<LeaveType>().HasData(
                new LeaveType { Id = 1, Name = "Casual Leave", MonthlyQuota = 2 },
                new LeaveType { Id = 2, Name = "Sick Leave", MonthlyQuota = 1 },
                new LeaveType { Id = 3, Name = "Earned Leave", MonthlyQuota = 1 }
            );

            // User -> Manager (Self Reference) Relationship Fix
            modelBuilder.Entity<User>()
                .HasOne(u => u.Manager)
                .WithMany(u => u.Subordinates)
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.NoAction);

            // Leave -> ReviewedBy Relationship Fix
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.ReviewedBy)
                .WithMany()
                .HasForeignKey(l => l.ReviewedById)
                .OnDelete(DeleteBehavior.NoAction);

            // ==========================================
            // ✅ 5. NEW: Extra Leave Relationships
            // ==========================================
            modelBuilder.Entity<ExtraLeaveRequest>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction); // Prevent cascade delete issues

            modelBuilder.Entity<ExtraLeaveRequest>()
                .HasOne(e => e.LeaveType)
                .WithMany()
                .HasForeignKey(e => e.LeaveTypeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ExtraLeaveRequest>()
                .HasOne(e => e.ReviewedBy)
                .WithMany()
                .HasForeignKey(e => e.ReviewedById)
                .OnDelete(DeleteBehavior.NoAction);

            // ==========================================
            // ✅ 6. NEW: Salary & Deduction Relationships
            // ==========================================
            modelBuilder.Entity<Salary>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SalaryDeduction>()
                .HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SalaryDeduction>()
                .HasOne(d => d.ExtraLeaveRequest)
                .WithMany()
                .HasForeignKey(d => d.ExtraLeaveRequestId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}