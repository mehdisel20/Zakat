using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model;

namespace Coopzakat.Repositories
{
    public interface INotificationRepository
    {
        Task<object> GetAllNotifications();
        Task<String> InsertNotifications(NotificationPost notificationPost);
        Task<string> DeleteNotifications(int id);

        Task<String> InsertNewUserNotification(string username);
        Task<String> InsertNewDonationNotification();
        Task<string> MarkAsRead(int notificationId);
        Task<IEnumerable<object>> GetAllNotifs();
    }
}
