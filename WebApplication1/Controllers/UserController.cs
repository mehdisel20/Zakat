using Coopzakat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        [HttpGet]
        [Route("current-user")]
        
        public async Task<IActionResult> GetCurrentUserAsync()
        {
            // Get the current user identity from the JWT token
          
            var u = await _userManager.FindByEmailAsync(HttpContext.User.Identity.Name);
            
            var id = u?.Id;
            var user = await _d.Users.FindAsync(id);
            string n = user.Name;




            // Return the current user information
            return Ok(user); 
        }

        /*  [HttpPost]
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
        */
        [HttpPost]
        [Route("validate")]
        public async Task<ActionResult<Response>> ValidateUsers([FromBody] List<string> users)
        {
            try
            {
                Response response = await _userService.Validate(users);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
