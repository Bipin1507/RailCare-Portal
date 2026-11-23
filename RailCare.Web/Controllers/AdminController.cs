using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.Services;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IComplaintService _complaintService;
        private readonly IAnalyticsService _analyticsService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IComplaintService complaintService,
            IAnalyticsService analyticsService,
            INotificationService notificationService,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _context = context;
            _complaintService = complaintService;
            _analyticsService = analyticsService;
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var data = await _analyticsService.GetAdminDashboardDataAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Complaints(
            ComplaintStatus? status = null,
            ComplaintPriority? priority = null,
            int? categoryId = null,
            string? search = null)
        {
            var complaints = await _complaintService.GetAllComplaintsAsync(status, priority, categoryId, search);
            var categories = await _complaintService.GetActiveCategoriesAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.CurrentPriority = priority;
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSearch = search;
            ViewBag.Categories = categories;

            return View(complaints);
        }

        [HttpGet]
        public async Task<IActionResult> ComplaintDetail(int id)
        {
            var complaint = await _complaintService.GetComplaintByIdAsync(id);
            if (complaint == null) return NotFound();

            var availableStaff = await _complaintService.GetAvailableStaffAsync();

            var model = new ComplaintDetailViewModel
            {
                Complaint = complaint,
                CanAssign = true,
                CanUpdateStatus = true,
                AvailableStaff = availableStaff.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = $"{s.User.FullName} — {s.Department} ({s.StationOrZone})",
                    Selected = complaint.CurrentAssignedStaffId == s.Id
                })
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignComplaint(AssignComplaintViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please select a staff member to assign.";
                return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
            }

            var success = await _complaintService.AssignToStaffAsync(
                model.ComplaintId,
                model.StaffId,
                user.Id,
                user.FullName,
                model.Instructions
            );

            if (success)
            {
                TempData["SuccessMessage"] = "Complaint successfully assigned to railway staff.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to assign complaint.";
            }

            return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePriority(int complaintId, ComplaintPriority newPriority)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var success = await _complaintService.UpdatePriorityAsync(complaintId, newPriority, user.FullName);
            if (success)
            {
                TempData["SuccessMessage"] = $"Complaint priority updated to {newPriority}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not update priority.";
            }

            return RedirectToAction(nameof(ComplaintDetail), new { id = complaintId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(UpdateComplaintStatusViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter valid remarks.";
                return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
            }

            var success = await _complaintService.UpdateStatusAsync(
                model.ComplaintId,
                model.NewStatus,
                user.Id,
                user.FullName,
                "Administrator",
                model.Remarks,
                model.RejectionReason
            );

            if (success)
            {
                TempData["SuccessMessage"] = $"Complaint status updated to {model.NewStatus}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not update status.";
            }

            return RedirectToAction(nameof(ComplaintDetail), new { id = model.ComplaintId });
        }

        [HttpGet]
        public async Task<IActionResult> Staff()
        {
            var staffList = await _context.RailwayStaff
                .Include(s => s.User)
                .Include(s => s.Assignments)
                .OrderBy(s => s.Department)
                .ThenBy(s => s.User.FullName)
                .ToListAsync();

            return View(new StaffManagementViewModel { StaffList = staffList });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(
            string fullName,
            string email,
            string phone,
            string employeeCode,
            string department,
            string designation,
            string stationOrZone,
            string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "Please fill in all required staff fields.";
                return RedirectToAction(nameof(Staff));
            }

            var existing = await _userManager.FindByEmailAsync(email.Trim());
            if (existing != null)
            {
                TempData["ErrorMessage"] = "A user with this email address already exists.";
                return RedirectToAction(nameof(Staff));
            }

            var staffUser = new ApplicationUser
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                FullName = fullName.Trim(),
                PhoneNumber = phone.Trim(),
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(staffUser, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(staffUser, "RailwayStaff");

                var staffProfile = new RailwayStaff
                {
                    UserId = staffUser.Id,
                    EmployeeCode = employeeCode.Trim().ToUpperInvariant(),
                    Department = department.Trim(),
                    Designation = designation.Trim(),
                    StationOrZone = stationOrZone.Trim(),
                    IsAvailable = true,
                    JoinedAt = DateTime.UtcNow
                };

                _context.RailwayStaff.Add(staffProfile);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Railway staff member {fullName} ({employeeCode}) registered successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = string.Join("; ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Staff));
        }

        [HttpGet]
        public async Task<IActionResult> Passengers()
        {
            var passengers = await _context.Users
                .Where(u => u.StaffProfile == null)
                .Include(u => u.Complaints)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(new PassengerManagementViewModel { Passengers = passengers });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"User {user.FullName} status updated to {(user.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Passengers));
        }

        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.ComplaintCategories
                .Include(c => c.Complaints)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(new CategoryManagementViewModel { Categories = categories });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(ComplaintCategory newCategory)
        {
            if (string.IsNullOrWhiteSpace(newCategory.Name))
            {
                TempData["ErrorMessage"] = "Category name is required.";
                return RedirectToAction(nameof(Categories));
            }

            newCategory.CreatedAt = DateTime.UtcNow;
            newCategory.IsActive = true;
            if (string.IsNullOrWhiteSpace(newCategory.IconClass))
            {
                newCategory.IconClass = "fa-tools";
            }

            _context.ComplaintCategories.Add(newCategory);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category \"{newCategory.Name}\" created successfully.";
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCategory(int id)
        {
            var category = await _context.ComplaintCategories.FindAsync(id);
            if (category == null) return NotFound();

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category \"{category.Name}\" is now {(category.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Categories));
        }

        [HttpGet]
        public async Task<IActionResult> Reports(DateTime? startDate = null, DateTime? endDate = null)
        {
            var data = await _analyticsService.GetReportsDataAsync(startDate, endDate);
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Feedback()
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.Complaint)
                    .ThenInclude(c => c.Category)
                .Include(f => f.Passenger)
                .OrderByDescending(f => f.SubmittedAt)
                .ToListAsync();

            return View(feedbacks);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BroadcastNotification(string title, string message)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Title and message are required.";
                return RedirectToAction(nameof(Dashboard));
            }

            var allPassengers = await _context.Users
                .Where(u => u.StaffProfile == null)
                .Select(u => u.Id)
                .ToListAsync();

            foreach (var pId in allPassengers)
            {
                await _notificationService.CreateNotificationAsync(pId, title, message, null, "Broadcast");
            }

            TempData["SuccessMessage"] = $"Broadcast notification successfully sent to {allPassengers.Count} passengers.";
            return RedirectToAction(nameof(Dashboard));
        }
    }
}
