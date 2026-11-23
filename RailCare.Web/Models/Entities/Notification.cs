using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailCare.Web.Models.Entities
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser User { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public int? ComplaintId { get; set; }

        public bool IsRead { get; set; } = false;

        [MaxLength(50)]
        public string NotificationType { get; set; } = "Info";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
