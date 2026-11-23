using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.Services;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IComplaintService _complaintService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext context,
            IComplaintService complaintService,
            ILogger<HomeController> logger)
        {
            _context = context;
            _complaintService = complaintService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Fetch active categories for quick cards
            var categories = await _complaintService.GetActiveCategoriesAsync();

            // Fetch live statistics for home display
            var totalComplaints = await _context.Complaints.CountAsync();
            var resolvedComplaints = await _context.Complaints
                .CountAsync(c => c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed);
            var inProgressComplaints = await _context.Complaints
                .CountAsync(c => c.Status == ComplaintStatus.InProgress || c.Status == ComplaintStatus.AssignedToStaff);
            var totalStaff = await _context.RailwayStaff.CountAsync();

            ViewBag.Categories = categories;
            ViewBag.TotalComplaints = totalComplaints;
            ViewBag.ResolvedComplaints = resolvedComplaints;
            ViewBag.InProgressComplaints = inProgressComplaints;
            ViewBag.TotalStaff = totalStaff;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Track(string? complaintNumber = null)
        {
            var model = new ComplaintTrackingViewModel();

            if (!string.IsNullOrWhiteSpace(complaintNumber))
            {
                model.SearchQuery = complaintNumber.Trim();
                model.Searched = true;

                var complaint = await _complaintService.GetComplaintByNumberAsync(complaintNumber);
                if (complaint != null)
                {
                    model.Complaint = complaint;
                }
                else
                {
                    model.ErrorMessage = $"No complaint found matching ID \"{complaintNumber}\". Please check your reference number and try again.";
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TrackSubmit(string complaintNumber)
        {
            if (string.IsNullOrWhiteSpace(complaintNumber))
            {
                return RedirectToAction(nameof(Track));
            }

            return RedirectToAction(nameof(Track), new { complaintNumber = complaintNumber.Trim() });
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ContactSubmit(string fullName, string email, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Please fill in all mandatory contact fields.";
                return RedirectToAction(nameof(Contact));
            }

            TempData["SuccessMessage"] = $"Thank you, {fullName}! Your inquiry has been received. Our railway student support desk will reply to {email} shortly.";
            return RedirectToAction(nameof(Contact));
        }

        [HttpGet]
        public IActionResult Faq()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
