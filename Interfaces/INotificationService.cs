using OCMS2.Models;

namespace OCMS2.Interfaces
{
    public interface INotificationService
    {
        Task SendAsync(string userId, string title, string message, string type = "Info", string? link = null);
        Task<List<Notification>> GetUserNotificationsAsync(string userId, int take = 20);
        Task<int> GetUnreadCountAsync(string userId);
        Task<bool> MarkAsReadAsync(int id, string userId);
        Task<bool> MarkAllAsReadAsync(string userId);
        Task<bool> DeleteAsync(int id, string userId);
    }
}