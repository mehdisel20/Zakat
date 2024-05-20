using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto;
using Coopzakat.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Coopzakat.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;

        private readonly IHubContext<NotificationHub> _notificationHubContext;


        public NotificationRepository(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor , IUserRepository userRepository, IHubContext<NotificationHub> notificationHubContext)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _notificationHubContext = notificationHubContext;
        }


        public async Task<object> GetAllNotifications()
        {
            var res = await _context.Notifications.ToListAsync();
            return res;
        }


        public async Task<String> InsertNotifications(NotificationPost notificationPost)
        {
            Notification notification = new()
            {
                Message = notificationPost.Message,
                Timestamp = notificationPost.Timestamp
            };
            try
            {
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();
                return "Success";
            }
            catch(Exception ex) { return null; }
        }

        public async Task<String> InsertNewUserNotification(string username)
        {
            Notification notification = new ()
            {
                Message = $"New user registered: {username}",
                Timestamp = DateTime.Now
            };

            try
            {
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

               // await _notificationHubContext.Clients.All.SendAsync("ReceiveNotification", notification);
                return "Success";
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<String> InsertNewDonationNotification()
        {
            Notification notification = new()
            {
                Message = $"New donation received",
                Timestamp = DateTime.Now
            };

            try
            {
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                return "Success";
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IEnumerable<object>> GetAllNotifs()
        {
            return await _context.Notifications.OrderByDescending(n => n.Timestamp).ToListAsync();
        }


        public async Task<string> MarkAsRead(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;

                _context.Notifications.Update(notification);
                await _context.SaveChangesAsync();
                return "Success";
            }
            return "Failed";
        }


        public async Task<string> DeleteNotifications(int id)
        {
            var entityToDelete = await _context.Notifications.FindAsync(id);
            if (entityToDelete != null)
            {
                _context.Notifications.Remove(entityToDelete);
                await _context.SaveChangesAsync();
                return "Success";
            }
            else return "Failed";

        }




    }
}
