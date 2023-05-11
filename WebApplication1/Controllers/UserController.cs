using Coopzakat.Model;
using Coopzakat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlX.XDevAPI.Common;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Security.Claims;
using Ubiety.Dns.Core;
using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Services;
using Response = WebApplication1.Model.Response;

namespace Coopzakat.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = UserRoles.User)]
    public class UserController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _d;
        private readonly IUserService _userService;




        public UserController(
           UserManager<IdentityUser> userManager, ApplicationDbContext d, IUserService userService
            )
        {
            _userManager = userManager;
            _d = d;
            _userService = userService;
            
        }
        [HttpGet("search/{value}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<IEnumerable<User>>> GetBy(string value)
        {
            try
            {
                var users = await _userService.FindBy(value);
                return Ok(users);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpGet]
        [Route("current-user")]
        
        public async Task<IActionResult> GetCurrentUserAsync()
        {
            // Get the current user identity from the JWT token
            try
            {
                var u = await _userManager.FindByEmailAsync(HttpContext.User.Identity.Name);
                if (u != null)
                {
                    var id = u?.Id;
                    var user = await _d.Users.FindAsync(id);
                    string n = user.Name;

                    return Ok(user);
                }
                return BadRequest("user not found");
            }
            catch (Exception e)
            {
                return BadRequest(e);

            }
        }

        [HttpGet]
        [Route("get-users")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> GetAllDonations([FromQuery] PaginationFilter filter)
        {

            var u = await _userService.GetAllUsers(filter);
            return Ok(u);

        }
        [HttpPost]
          [Route("update-user")]

          public async Task<IActionResult> UpdateUser([FromBody] User user)
          {
              var response = await _userService.UpdateUser(user);
              if (response.Status == "Success")
              {
                  return Ok(response);
              }
              else return BadRequest();
          }
        
        [HttpPost]
        [Route("validate")]
        public async Task<ActionResult<Response>> ValidateUsers([FromBody] UserPostModel userPostModel)
        {
            try
            {
               
                Response response = await _userService.Validate(userPostModel);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("reject")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<Response>> RejectUsers([FromBody] UserPostModel userPostModel)
        {
            try
            {
                Response response = await _userService.Reject(userPostModel);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("delete")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<Response>> DeleteUsers([FromBody] UserPostModel userPostModel)
        {
            try
            {
                Response response = await _userService.Delete(userPostModel);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("update/password")]
        public async Task<ActionResult<Response>> ChangeUserPassword([FromBody] PasswordUpdateModel model)
        {
            try
            {
                Response response = await _userService.ChangePassword(model);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Data);
            }
        }
        [HttpPut("update/email")]
        public async Task<ActionResult<Response>> ChangeUserEmail([FromBody] EmailUpdateModel model)
        {
            try
            {
                Response response = await _userService.ChangeEmail(model);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("update/info")]
        public async Task<ActionResult<Response>> ChangeUserInfo([FromBody] UserInfoModel model)
        {
            try
            {
                Response response = await _userService.ChangeInfo(model);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
