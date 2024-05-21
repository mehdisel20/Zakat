using Coopzakat.Data;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Coopzakat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;
using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Services;
using WebApplication1.Repositories;


namespace Coopzakat.Controllers
{
    [Route("[controller]s")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public INotificationService _notificationService;
        private readonly UserManager<IdentityUser> _userManager;

        public NotificationController(INotificationService notificationService, IHttpContextAccessor httpContextAccessor , UserManager<IdentityUser> userManager)
        {
            
            _notificationService = notificationService;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        [HttpPost]
        [Route("addnotifications")]
        public async Task<ActionResult<object>> AddNotification(NotificationPost notification)
        {
            var u = await _notificationService.InsertNotifications(notification);
            return Ok(u);
        }

        [HttpPost]
        [Route("addnotificationsUserRegister")]
        public async Task<ActionResult<object>> AddNotificationUserRegister(String  username)
        {
            var u = await _notificationService.InsertNewUserNotification(username);
            return Ok(u);
        }

        /*
        [HttpGet]
        [Route("get-notification")]
        public async Task<ActionResult<object>> GetAllNotifications()
        {
            var res = await _notificationService.GetAllNotifications();
            return Ok(res);
        }*/

        [HttpGet]
        [Route("get-notification")]
        public async Task<ActionResult<object>> GetAllNotifications()
        {
            var res = await _notificationService.GetAllNotifs();
            return Ok(res);
        }

        [HttpPost]
        [Route("mark-as-read/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _notificationService.MarkAsRead(id);
            if (result)
            {
                return Ok(new { Status = "Success" });
            }
            else
            {
                return NotFound(new { Status = "Error", Message = "Notification not found" });
            }
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var result = await _notificationService.DeleteNotifications(id);
            if (result.Status == "Success")
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
    }
}
