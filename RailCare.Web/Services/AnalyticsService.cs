using Microsoft.EntityFrameworkCore;
using RailCare.Web.Data;
using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;
using RailCare.Web.ViewModels;

namespace RailCare.Web.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IComplaintService _complaintService;
        private readonly INotificationService _notificationService;

        public AnalyticsService(
            ApplicationDbContext context,
            IComplaintService complaintService,
            INotificationService notificationService)
        {
            _context = context;
            _complaintService = complaintService;
            _notificationService = notificationService;
        }

        public async Task<PassengerDashboardViewModel> GetPassengerDashboardDataAsync(string passengerId, string passengerName)
        {
            var complaints = await _context.Complaints
                .Where(c => c.PassengerId == passengerId)
                .ToListAsync();

            var recent = await _complaintService.GetPassengerComplaintsAsync(passengerId);
            var unreadCount = await _notificationService.GetUnreadCountAsync(passengerId);

            return new PassengerDashboardViewModel
            {
                PassengerName = passengerName,
                TotalComplaints = complaints.Count,
                PendingComplaints = complaints.Count(c => c.Status == ComplaintStatus.Submitted || c.Status == ComplaintStatus.UnderReview),
                InProgressComplaints = complaints.Count(c => c.Status == ComplaintStatus.AssignedToStaff || c.Status == ComplaintStatus.InProgress),
                ResolvedComplaints = complaints.Count(c => c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed),
                UnreadNotificationsCount = unreadCount,
                RecentComplaints = recent.Take(5).ToList()
            };
        }

        public async Task<StaffDashboardViewModel> GetStaffDashboardDataAsync(string userId)
        {
            var staff = await _context.RailwayStaff
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (staff == null)
            {
                return new StaffDashboardViewModel();
            }

            var complaints = await _context.Complaints
                .Where(c => c.CurrentAssignedStaffId == staff.Id)
                .ToListAsync();

            var assignedItems = await _complaintService.GetStaffAssignedComplaintsAsync(staff.Id);

            return new StaffDashboardViewModel
            {
                StaffName = staff.User.FullName,
                EmployeeCode = staff.EmployeeCode,
                Department = staff.Department,
                Designation = staff.Designation,
                StationOrZone = staff.StationOrZone,
                TotalAssigned = complaints.Count,
                PendingOrActiveCount = complaints.Count(c => c.Status != ComplaintStatus.Resolved && c.Status != ComplaintStatus.Closed && c.Status != ComplaintStatus.Rejected),
                ResolvedCount = complaints.Count(c => c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed),
                AssignedComplaints = assignedItems
            };
        }

        public async Task<AdminDashboardViewModel> GetAdminDashboardDataAsync()
        {
            var totalPassengers = await _context.Users
                .Where(u => u.StaffProfile == null)
                .CountAsync();

            var totalStaff = await _context.RailwayStaff.CountAsync();

            var allComplaints = await _context.Complaints
                .Include(c => c.Category)
                .ToListAsync();

            var recentComplaints = await _complaintService.GetAllComplaintsAsync();

            // Calculate average resolution time for resolved complaints
            var resolvedWithTime = allComplaints
                .Where(c => c.ResolvedAt.HasValue && c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed)
                .ToList();

            double avgHours = 0;
            if (resolvedWithTime.Any())
            {
                avgHours = resolvedWithTime
                    .Average(c => (c.ResolvedAt!.Value - c.CreatedAt).TotalHours);
            }

            // Category breakdown
            var categoryStats = allComplaints
                .GroupBy(c => c.Category.Name)
                .Select(g => new ChartSliceViewModel
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(6)
                .ToList();

            // Status breakdown
            var statusStats = allComplaints
                .GroupBy(c => c.Status)
                .Select(g => new ChartSliceViewModel
                {
                    Label = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToList();

            return new AdminDashboardViewModel
            {
                TotalPassengers = totalPassengers,
                TotalStaff = totalStaff,
                TotalComplaints = allComplaints.Count,
                PendingComplaints = allComplaints.Count(c => c.Status == ComplaintStatus.Submitted || c.Status == ComplaintStatus.UnderReview),
                InProgressComplaints = allComplaints.Count(c => c.Status == ComplaintStatus.AssignedToStaff || c.Status == ComplaintStatus.InProgress),
                ResolvedComplaints = allComplaints.Count(c => c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed),
                HighAndEmergencyComplaints = allComplaints.Count(c => c.Priority == ComplaintPriority.High || c.Priority == ComplaintPriority.Emergency),
                AverageResolutionHours = Math.Round(avgHours, 1),
                RecentComplaints = recentComplaints.Take(6).ToList(),
                CategoryStats = categoryStats,
                StatusStats = statusStats
            };
        }

        public async Task<ReportsAnalyticsViewModel> GetReportsDataAsync(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Complaints
                .Include(c => c.Category)
                .Include(c => c.CurrentAssignedStaff)
                    .ThenInclude(s => s!.User)
                .Include(c => c.Feedbacks)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(c => c.CreatedAt >= startDate.Value.ToUniversalTime());
            }

            if (endDate.HasValue)
            {
                var adjustedEnd = endDate.Value.Date.AddDays(1).AddTicks(-1).ToUniversalTime();
                query = query.Where(c => c.CreatedAt <= adjustedEnd);
            }

            var complaints = await query.ToListAsync();

            var resolvedComplaints = complaints
                .Where(c => c.ResolvedAt.HasValue && (c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed))
                .ToList();

            double avgResolution = 0;
            if (resolvedComplaints.Any())
            {
                avgResolution = resolvedComplaints
                    .Average(c => (c.ResolvedAt!.Value - c.CreatedAt).TotalHours);
            }

            // Category breakdown
            var catGroup = complaints
                .GroupBy(c => c.Category.Name)
                .OrderByDescending(g => g.Count())
                .ToList();

            // Status breakdown
            var statusGroup = complaints
                .GroupBy(c => c.Status.ToString())
                .OrderByDescending(g => g.Count())
                .ToList();

            // Priority breakdown
            var priorityGroup = complaints
                .GroupBy(c => c.Priority.ToString())
                .OrderBy(g => g.Key)
                .ToList();

            // Monthly Trend (Last 6 Months)
            var monthlyGroup = complaints
                .GroupBy(c => c.CreatedAt.ToString("MMM yyyy"))
                .ToList();

            // Staff Performance
            var allStaff = await _context.RailwayStaff
                .Include(s => s.User)
                .Include(s => s.Assignments)
                .ToListAsync();

            var staffPerf = allStaff.Select(s =>
            {
                var staffComplaints = complaints.Where(c => c.CurrentAssignedStaffId == s.Id).ToList();
                var resolved = staffComplaints.Count(c => c.Status == ComplaintStatus.Resolved || c.Status == ComplaintStatus.Closed);
                var assigned = staffComplaints.Count;
                var rate = assigned > 0 ? ((double)resolved / assigned) * 100 : 0;

                var feedbacks = staffComplaints.SelectMany(c => c.Feedbacks).ToList();
                var avgRating = feedbacks.Any() ? feedbacks.Average(f => f.Rating) : 0;

                return new StaffPerformanceItemViewModel
                {
                    StaffName = s.User.FullName,
                    EmployeeCode = s.EmployeeCode,
                    Department = s.Department,
                    AssignedCount = assigned,
                    ResolvedCount = resolved,
                    ResolutionRate = Math.Round(rate, 1),
                    AverageRating = Math.Round(avgRating, 1)
                };
            })
            .OrderByDescending(p => p.ResolvedCount)
            .ToList();

            return new ReportsAnalyticsViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalComplaintsInRange = complaints.Count,
                ResolvedInRange = resolvedComplaints.Count,
                AverageResolutionHours = Math.Round(avgResolution, 1),
                CategoryLabels = catGroup.Select(g => g.Key).ToList(),
                CategoryCounts = catGroup.Select(g => g.Count()).ToList(),
                StatusLabels = statusGroup.Select(g => g.Key).ToList(),
                StatusCounts = statusGroup.Select(g => g.Count()).ToList(),
                MonthlyLabels = monthlyGroup.Select(g => g.Key).ToList(),
                MonthlyCounts = monthlyGroup.Select(g => g.Count()).ToList(),
                PriorityLabels = priorityGroup.Select(g => g.Key).ToList(),
                PriorityCounts = priorityGroup.Select(g => g.Count()).ToList(),
                StaffPerformance = staffPerf
            };
        }
    }
}
