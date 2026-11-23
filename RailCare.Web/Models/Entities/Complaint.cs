using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RailCare.Web.Models.Enums;

namespace RailCare.Web.Models.Entities
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string ComplaintNumber { get; set; } = string.Empty;

        [Required]
        public string PassengerId { get; set; } = string.Empty;

        [ForeignKey(nameof(PassengerId))]
        public virtual ApplicationUser Passenger { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string TrainNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TrainName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime JourneyDate { get; set; }

        [Required]
        [MaxLength(100)]
        public string BoardingStation { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DestinationStation { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string CoachNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string SeatBerthNumber { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PnrNumber { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual ComplaintCategory Category { get; set; } = null!;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public ComplaintPriority Priority { get; set; } = ComplaintPriority.Medium;

        [Required]
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Submitted;

        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public int? CurrentAssignedStaffId { get; set; }

        [ForeignKey(nameof(CurrentAssignedStaffId))]
        public virtual RailwayStaff? CurrentAssignedStaff { get; set; }

        // Navigations
        public virtual ICollection<ComplaintImage> Images { get; set; } = new List<ComplaintImage>();
        public virtual ICollection<ComplaintStatusHistory> StatusHistories { get; set; } = new List<ComplaintStatusHistory>();
        public virtual ICollection<ComplaintAssignment> Assignments { get; set; } = new List<ComplaintAssignment>();
        public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
