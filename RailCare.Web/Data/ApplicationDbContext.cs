using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RailCare.Web.Models.Entities;

namespace RailCare.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Complaint> Complaints => Set<Complaint>();
        public DbSet<ComplaintCategory> ComplaintCategories => Set<ComplaintCategory>();
        public DbSet<ComplaintImage> ComplaintImages => Set<ComplaintImage>();
        public DbSet<ComplaintStatusHistory> ComplaintStatusHistories => Set<ComplaintStatusHistory>();
        public DbSet<RailwayStaff> RailwayStaff => Set<RailwayStaff>();
        public DbSet<ComplaintAssignment> ComplaintAssignments => Set<ComplaintAssignment>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Complaint Number Unique Index
            builder.Entity<Complaint>()
                .HasIndex(c => c.ComplaintNumber)
                .IsUnique();

            builder.Entity<Complaint>()
                .HasIndex(c => c.Status);

            builder.Entity<Complaint>()
                .HasIndex(c => c.CreatedAt);

            // User - Staff One-to-One
            builder.Entity<RailwayStaff>()
                .HasOne(s => s.User)
                .WithOne(u => u.StaffProfile)
                .HasForeignKey<RailwayStaff>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Complaint - Passenger
            builder.Entity<Complaint>()
                .HasOne(c => c.Passenger)
                .WithMany(u => u.Complaints)
                .HasForeignKey(c => c.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint - CurrentAssignedStaff
            builder.Entity<Complaint>()
                .HasOne(c => c.CurrentAssignedStaff)
                .WithMany()
                .HasForeignKey(c => c.CurrentAssignedStaffId)
                .OnDelete(DeleteBehavior.SetNull);

            // Complaint - Assignments
            builder.Entity<ComplaintAssignment>()
                .HasOne(a => a.Complaint)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.ComplaintId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ComplaintAssignment>()
                .HasOne(a => a.Staff)
                .WithMany(s => s.Assignments)
                .HasForeignKey(a => a.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            // Feedback - Complaint
            builder.Entity<Feedback>()
                .HasOne(f => f.Complaint)
                .WithMany(c => c.Feedbacks)
                .HasForeignKey(f => f.ComplaintId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Feedback>()
                .HasOne(f => f.Passenger)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(f => f.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification - User
            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
