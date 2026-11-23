using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.Services;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Controllers
{
    [Authorize(Roles = "RailwayStaff,Administrator")]
    public class StaffController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IComplaintService _complaintService;
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<StaffController> _logger;

        public StaffController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IComplaintService complaintService,
            IAnalyticsService analyticsService,
            ILogger<StaffController> logger)
        {
            _userManager = userManager;
            _context = context;
            _complaintService = complaintService;
            _analyticsService = analyticsService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var data = await _analyticsService.GetStaffDashboardDataAsync(user.Id);
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> AssignedComplaints(ComplaintStatus? status = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var staff = await _context.RailwayStaff.FirstOrDefaultAsync(s => s.UserId == user.Id);
            if (staff == null)
            {
                // In case admin is browsing or staff profile missing
                var allComplaints = await _complaintService.GetAllComplaintsAsync(status);
                ViewBag.CurrentStatus = status;
                return View(allComplaints);
            }

            var complaints = await _complaintService.GetStaffAssignedComplaintsAsync(staff.Id, status);
            ViewBag.CurrentStatus = status;
            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> ComplaintDetail(int id)
        {
            var complaint = await _complaintService.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound();

            var model = new ComplaintDetailViewModel
            {
                Complaint = complaint,
                CanUpdateStatus = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(UpdateComplaintStatusViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide valid status update remarks.";
                return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
            }

            var success = await _complaintService.UpdateStatusAsync(
                model.ComplaintId,
                model.NewStatus,
                user.Id,
                user.FullName,
                "RailwayStaff",
                model.Remarks,
                model.RejectionReason
            );

            if (success)
            {
                TempData["SuccessMessage"] = $"Complaint status successfully updated to {model.NewStatus}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not update complaint status.";
            }

            return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
        }
    }
}
