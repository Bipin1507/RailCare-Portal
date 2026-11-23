using RailCare.Web.ViewModels;

namespace RailCare.Web.Services
{
    public interface IAnalyticsService
    {
        Task<PassengerDashboardViewModel> GetPassengerDashboardDataAsync(string passengerId, string passengerName);
        Task<StaffDashboardViewModel> GetStaffDashboardDataAsync(string userId);
        Task<AdminDashboardViewModel> GetAdminDashboardDataAsync();
        Task<ReportsAnalyticsViewModel> GetReportsDataAsync(DateTime? startDate, DateTime? endDate);
    }
}
