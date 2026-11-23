using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailCare.Web.Models.Entities
{
    public class ComplaintImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ComplaintId { get; set; }

        [ForeignKey(nameof(ComplaintId))]
        public virtual Complaint Complaint { get; set; } = null!;

        [Required]
        [MaxLength(300)]
        public string FilePath { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string FileName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string OriginalFileName { get; set; } = string.Empty;

        public long FileSize { get; set; }

        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
