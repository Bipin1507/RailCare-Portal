using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailCare.Web.Models.Entities
{
    public class ComplaintAssignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public virtual Complaint Complaint { get; set; } = null!;

        [Required]
        public int StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual RailwayStaff Staff { get; set; } = null!;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string? AssignedById { get; set; }

        [MaxLength(100)]
        public string? AssignedByName { get; set; }

        [MaxLength(500)]
        public string? Instructions { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? CompletedAt { get; set; }
    }
}
