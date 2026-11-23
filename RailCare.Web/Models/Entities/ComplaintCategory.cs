using System.ComponentModel.DataAnnotations;

namespace RailCare.Web.Models.Entities
{
    public class ComplaintCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string IconClass { get; set; } = "fa-tools";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}
