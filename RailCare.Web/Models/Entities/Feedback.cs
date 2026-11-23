using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailCare.Web.Models.Entities
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public virtual Complaint Complaint { get; set; } = null!;

        [Required]
        public string PassengerId { get; set; } = string.Empty;

        [ForeignKey(nameof(PassengerId))]
        public virtual ApplicationUser Passenger { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comments { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
