using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;

namespace RailCare.Web.ViewModels
{
    public class CreateComplaintViewModel
    {
        [Required(ErrorMessage = "Train Number is required.")]
        [RegularExpression(@"^\d{4,5}$", ErrorMessage = "Please enter a valid 4 or 5 digit Indian Railways train number.")]
        [Display(Name = "Train Number")]
        public string TrainNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Train Name is required.")]
        [StringLength(100, ErrorMessage = "Train Name cannot exceed 100 characters.")]
        [Display(Name = "Train Name")]
        public string TrainName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Journey Date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Journey Date")]
        public DateTime JourneyDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Boarding Station is required.")]
        [StringLength(100)]
        [Display(Name = "Boarding Station")]
        public string BoardingStation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination Station is required.")]
        [StringLength(100)]
        [Display(Name = "Destination Station")]
        public string DestinationStation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Coach Number is required (e.g., S1, B3, A1, C2).")]
        [StringLength(10)]
        [Display(Name = "Coach Number")]
        public string CoachNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seat/Berth Number is required.")]
        [StringLength(10)]
        [Display(Name = "Seat / Berth Number")]
        public string SeatBerthNumber { get; set; } = string.Empty;

        [RegularExpression(@"^\d{10}$", ErrorMessage = "PNR must be a 10-digit number if provided.")]
        [Display(Name = "10-Digit PNR Number (Optional)")]
        public string? PnrNumber { get; set; }

        [Required(ErrorMessage = "Please select a complaint category.")]
        [Display(Name = "Complaint Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please describe the problem clearly.")]
        [StringLength(2000, MinimumLength = 15, ErrorMessage = "Description must be between 15 and 2000 characters.")]
        [Display(Name = "Complaint Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        [Display(Name = "Issue Priority / Severity")]
        public ComplaintPriority Priority { get; set; } = ComplaintPriority.Medium;

        [Display(Name = "Attach Photos of Issue (Max 3 files, JPG/PNG, 5MB each)")]
        public List<IFormFile>? Images { get; set; }

        // Select lists for UI
        public IEnumerable<SelectListItem>? AvailableCategories { get; set; }
    }

    public class ComplaintItemViewModel
    {
        public int Id { get; set; }
        public string ComplaintNumber { get; set; } = string.Empty;
        public string TrainNumber { get; set; } = string.Empty;
        public string TrainName { get; set; } = string.Empty;
        public string CoachNumber { get; set; } = string.Empty;
        public string SeatBerthNumber { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = "fa-tools";
        public ComplaintPriority Priority { get; set; }
        public ComplaintStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string PassengerName { get; set; } = string.Empty;
        public string? AssignedStaffName { get; set; }
        public bool HasFeedback { get; set; }
        public int? Rating { get; set; }
        public int ImageCount { get; set; }
    }

    public class ComplaintDetailViewModel
    {
        public Complaint Complaint { get; set; } = null!;
        public bool CanSubmitFeedback { get; set; }
        public bool CanUpdateStatus { get; set; }
        public bool CanAssign { get; set; }
        public IEnumerable<SelectListItem>? AvailableStaff { get; set; }
    }

    public class ComplaintTrackingViewModel
    {
        public string? SearchQuery { get; set; }
        public Complaint? Complaint { get; set; }
        public bool Searched { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class SubmitFeedbackViewModel
    {
        [Required]
        public int ComplaintId { get; set; }

        public string ComplaintNumber { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string TrainInfo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a rating between 1 and 5 stars.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
        [Display(Name = "Rating (1 to 5 Stars)")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Please share your experience or comments.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Comments must be between 5 and 1000 characters.")]
        [Display(Name = "Feedback Comments")]
        public string Comments { get; set; } = string.Empty;
    }

    public class AssignComplaintViewModel
    {
        [Required]
        public int ComplaintId { get; set; }

        [Required(ErrorMessage = "Please select a railway staff member to assign.")]
        [Display(Name = "Assign To Railway Staff")]
        public int StaffId { get; set; }

        [StringLength(500)]
        [Display(Name = "Special Instructions / Remarks")]
        public string? Instructions { get; set; }
    }

    public class UpdateComplaintStatusViewModel
    {
        [Required]
        public int ComplaintId { get; set; }

        [Required(ErrorMessage = "Please select a status.")]
        [Display(Name = "New Status")]
        public ComplaintStatus NewStatus { get; set; }

        [Required(ErrorMessage = "Please provide progress or resolution remarks.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Remarks must be at least 5 characters.")]
        [Display(Name = "Remarks / Progress Note")]
        public string Remarks { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Reason for Rejection (if rejected)")]
        public string? RejectionReason { get; set; }
    }
}
