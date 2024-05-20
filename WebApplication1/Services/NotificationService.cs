using Coopzakat.Data;
using Coopzakat.Hubs;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public class NotificationService : INotificationService
    {
        private INotificationRepository _notificationRepository { get; set; }

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }


         public async  Task<object> GetAllNotifications() 
         {
             var resultat = await _notificationRepository.GetAllNotifications();
             return resultat;
         }


        public async Task<object> GetAllNotifs()
        {
            var resultat = await _notificationRepository.GetAllNotifs();
            return resultat;
        }


        public async Task<bool> MarkAsRead(int notificationId)
        {
            var res = await _notificationRepository.MarkAsRead(notificationId);
            if (res == "Success")
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public async Task<Response> InsertNotifications(NotificationPost notificationPost)
        {
            var u = await _notificationRepository.InsertNotifications(notificationPost);
            if (u != null)
            {
                return new Response() { Message = u, Status = "Success" };
            }
            else { return new Response() { Message = "Notification Insert Failed", Status = "Failed" }; }
        }



        public async Task<Response> DeleteNotifications(int id)
        {
            var u = await _notificationRepository.DeleteNotifications(id);
            if (u == "Success")
            {
                return new Response() { Message = "Notification Deleted Successfully", Status = "Success" };
            }
            else { return new Response() { Message = "Notification Delete Failed", Status = "Failed" }; }
        }

        public async Task<Response> InsertNewUserNotification(string username)
        {
            var res = await _notificationRepository.InsertNewUserNotification(username);
            if (res != null)
            {
                return new Response() { Message = username, Status = "Success" };
            }
            else { return new Response() { Message = "Notification Insert Failed", Status = "Failed" }; }
        }

        public async Task<Response> InsertNewDonationNotification()
        {
            var res = await _notificationRepository.InsertNewDonationNotification();
            if (res != null)
            {
                return new Response() { Message = "notification added successfuly", Status = "Success" };
            }
            else { return new Response() { Message = "Notification Insert Failed", Status = "Failed" }; }
        }






    }
}
