using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.Services;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Controllers
{
    [Authorize]
    public class PassengerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IComplaintService _complaintService;
        private readonly IAnalyticsService _analyticsService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<PassengerController> _logger;

        public PassengerController(
            UserManager<ApplicationUser> userManager,
            IComplaintService complaintService,
            IAnalyticsService analyticsService,
            INotificationService notificationService,
            ILogger<PassengerController> logger)
        {
            _userManager = userManager;
            _complaintService = complaintService;
            _analyticsService = analyticsService;
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var data = await _analyticsService.GetPassengerDashboardDataAsync(user.Id, user.FullName);
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> SubmitComplaint(int? categoryId = null)
        {
            var categories = await _complaintService.GetActiveCategoriesAsync();

            var model = new CreateComplaintViewModel
            {
                JourneyDate = DateTime.Today,
                CategoryId = categoryId ?? 0,
                AvailableCategories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = categoryId.HasValue && categoryId.Value == c.Id
                })
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitComplaint(CreateComplaintViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                var categories = await _complaintService.GetActiveCategoriesAsync();
                model.AvailableCategories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = model.CategoryId == c.Id
                });
                return View(model);
            }

            try
            {
                var complaint = await _complaintService.CreateComplaintAsync(model, user.Id);
                _logger.LogInformation("Complaint #{ComplaintNumber} registered by passenger {Email}", complaint.ComplaintNumber, user.Email);

                TempData["SuccessMessage"] = $"Complaint registered successfully! Your tracking reference ID is: {complaint.ComplaintNumber}";
                return RedirectToAction(nameof(ComplaintSubmitted), new { id = complaint.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to submit complaint.");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred while processing your complaint. Please try again.");

                var categories = await _complaintService.GetActiveCategoriesAsync();
                model.AvailableCategories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = model.CategoryId == c.Id
                });
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ComplaintSubmitted(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var complaint = await _complaintService.GetComplaintByIdAsync(id);
            if (complaint == null || complaint.PassengerId != user.Id)
            {
                return NotFound();
            }

            return View(complaint);
        }

        [HttpGet]
        public async Task<IActionResult> MyComplaints(ComplaintStatus? status = null, string? search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var complaints = await _complaintService.GetPassengerComplaintsAsync(user.Id, status, search);
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentSearch = search;
            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var complaint = await _complaintService.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound();

            // Security check: Passengers can only view their own complaints, unless staff/admin
            var isStaffOrAdmin = User.IsInRole("Administrator") || User.IsInRole("RailwayStaff");
            if (!isStaffOrAdmin && complaint.PassengerId != user.Id)
            {
                return Forbid();
            }

            var canSubmitFeedback = complaint.Status == ComplaintStatus.Resolved || complaint.Status == ComplaintStatus.Closed;
            var hasFeedback = complaint.Feedbacks.Any(f => f.PassengerId == user.Id);

            var model = new ComplaintDetailViewModel
            {
                Complaint = complaint,
                CanSubmitFeedback = canSubmitFeedback && !hasFeedback && complaint.PassengerId == user.Id
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(SubmitFeedbackViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all rating and feedback fields properly.";
                return RedirectToAction(nameof(Details), new { id = model.ComplaintId });
            }

            var success = await _complaintService.SubmitFeedbackAsync(model.ComplaintId, user.Id, model.Rating, model.Comments);
            if (success)
            {
                TempData["SuccessMessage"] = "Thank you! Your feedback and rating have been recorded to help improve railway passenger services.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not record feedback. Please try again.";
            }

            return RedirectToAction(nameof(Details), new { id = model.ComplaintId });
        }

        [HttpGet]
        public async Task<IActionResult> Notifications()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var notifications = await _notificationService.GetUserNotificationsAsync(user.Id, 50);
            return View(notifications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            await _notificationService.MarkAsReadAsync(id, user.Id);
            return RedirectToAction(nameof(Notifications));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            await _notificationService.MarkAllAsReadAsync(user.Id);
            TempData["SuccessMessage"] = "All notifications marked as read.";
            return RedirectToAction(nameof(Notifications));
        }
    }
}
