using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RailCare.Web.Models.Enums;

namespace RailCare.Web.Models.Entities
{
    public class ComplaintStatusHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public virtual Complaint Complaint { get; set; } = null!;

        public ComplaintStatus? OldStatus { get; set; }

        [Required]
        public ComplaintStatus NewStatus { get; set; }

        [MaxLength(100)]
        public string? ChangedById { get; set; }

        [Required]
        [MaxLength(100)]
        public string ChangedByName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ChangedByRole { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
