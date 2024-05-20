using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface INotificationService
    {
        Task<object> GetAllNotifications();
        Task<Response>InsertNotifications(NotificationPost notificationPost);
        Task<Response> DeleteNotifications(int id);
        Task<Response> InsertNewUserNotification(string username);
        Task<Response> InsertNewDonationNotification();
        Task<object> GetAllNotifs();
        Task<bool> MarkAsRead(int notificationId);
    }
}
