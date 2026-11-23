using RailCare.Web.Models.Entities;

namespace RailCare.Web.Services
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(string userId, string title, string message, int? complaintId = null, string type = "Info");
        Task<List<Notification>> GetUserNotificationsAsync(string userId, int count = 20);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> MarkAsReadAsync(int notificationId, string userId);
        Task MarkAllAsReadAsync(string userId);
    }
}
