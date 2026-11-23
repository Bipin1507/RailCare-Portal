using RailCare.Web.Models.Entities;
using RailCare.Web.Models.Enums;

namespace RailCare.Web.ViewModels
{
    public class PassengerDashboardViewModel
    {
        public string PassengerName { get; set; } = string.Empty;
        public int TotalComplaints { get; set; }
        public int PendingComplaints { get; set; }
        public int InProgressComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int UnreadNotificationsCount { get; set; }
        public List<ComplaintItemViewModel> RecentComplaints { get; set; } = new();
    }

    public class StaffDashboardViewModel
    {
        public string StaffName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string StationOrZone { get; set; } = string.Empty;
        public int TotalAssigned { get; set; }
        public int PendingOrActiveCount { get; set; }
        public int ResolvedCount { get; set; }
        public List<ComplaintItemViewModel> AssignedComplaints { get; set; } = new();
    }

    public class AdminDashboardViewModel
    {
        public int TotalPassengers { get; set; }
        public int TotalStaff { get; set; }
        public int TotalComplaints { get; set; }
        public int PendingComplaints { get; set; }
        public int InProgressComplaints { get; set; }
        public int ResolvedComplaints { get; set; }
        public int HighAndEmergencyComplaints { get; set; }
        public double AverageResolutionHours { get; set; }
        public List<ComplaintItemViewModel> RecentComplaints { get; set; } = new();
        public List<ChartSliceViewModel> CategoryStats { get; set; } = new();
        public List<ChartSliceViewModel> StatusStats { get; set; } = new();
    }

    public class ReportsAnalyticsViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TotalComplaintsInRange { get; set; }
        public int ResolvedInRange { get; set; }
        public double AverageResolutionHours { get; set; }

        // Chart Data serialized for Chart.js
        public List<string> CategoryLabels { get; set; } = new();
        public List<int> CategoryCounts { get; set; } = new();

        public List<string> StatusLabels { get; set; } = new();
        public List<int> StatusCounts { get; set; } = new();

        public List<string> MonthlyLabels { get; set; } = new();
        public List<int> MonthlyCounts { get; set; } = new();

        public List<string> PriorityLabels { get; set; } = new();
        public List<int> PriorityCounts { get; set; } = new();

        public List<StaffPerformanceItemViewModel> StaffPerformance { get; set; } = new();
    }

    public class ChartSliceViewModel
    {
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
        public string? ColorHex { get; set; }
    }

    public class StaffPerformanceItemViewModel
    {
        public string StaffName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int AssignedCount { get; set; }
        public int ResolvedCount { get; set; }
        public double ResolutionRate { get; set; }
        public double AverageRating { get; set; }
    }

    public class CategoryManagementViewModel
    {
        public List<ComplaintCategory> Categories { get; set; } = new();
        public ComplaintCategory NewCategory { get; set; } = new();
    }

    public class StaffManagementViewModel
    {
        public List<RailwayStaff> StaffList { get; set; } = new();
    }

    public class PassengerManagementViewModel
    {
        public List<ApplicationUser> Passengers { get; set; } = new();
    }
}
