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
using System.Reflection;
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
        private readonly IMailService _mailService;


        public UserController(
            IMailService mailService,
           UserManager<IdentityUser> userManager,
           ApplicationDbContext d,
           IUserService userService )
        {
            _userManager = userManager;
            _d = d;
            _userService = userService;
            _mailService = mailService;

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

        [HttpGet]
        [Route("ApprouvedUsers")]
        //[Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> GetApprouvedUsers()
        {
            var u = await _userService.GetApprouvedUsers();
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
        [Route("sendrequest")]
        [AllowAnonymous]
        public async Task<IActionResult> SendRequest([FromBody] RequestModel request)
        {
            var response = await _mailService.SendRequestMail(request);
            if (response)
            {
                return Ok("message sent");
            }
            else return BadRequest("problem sending message");
        }


        [HttpPost]
        [Route("addimg")]
        public async Task<IActionResult> UploadImage([FromForm] FilePost filePost)
        {
            if (filePost.file == null || filePost.file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var user = await _d.Users.FirstOrDefaultAsync(u => u.Id == filePost.userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            // Choose the directory to save the uploaded images
            var uploadDirectory = "./Uploads";
            //var uploadDirectory = "./ClientApp/src/assets/img";

            // Create the directory if it doesn't exist
            //Directory.CreateDirectory(uploadDirectory);

            // Generate a unique filename for the uploaded image
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(filePost.file.FileName)}";
            var filePath = uploadDirectory + "/" + fileName;

            // Save the uploaded image to the server
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await filePost.file.CopyToAsync(stream);
            }

            // Update the user's image path in the database
            user.ImagePath = filePath;
            await _d.SaveChangesAsync();

            return Ok(new { message = "Image uploaded successfully." });
        }


        [HttpGet]
        [Route("getimg")]
        public async Task<IActionResult> GetImage(string userId)
        {
            var user = await _d.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var path = user?.ImagePath;
            if (path != null)
            {
                // Read the file bytes
                var fileBytes = System.IO.File.ReadAllBytes(path);
                // Determine the content type based on the file extension
                var contentType = GetContentType(Path.GetExtension(path));
                // Return the image file with the appropriate content type
                return File(fileBytes, contentType);
            }
            else return NotFound("No image found.");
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



        /*[HttpPost]
        [Route("deleteimg")]
        public async Task<ActionResult<Response>> DeleteImage(string userId)
        {
            try
            {

                Response response = await _userService.DeleteImage(userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }*/

        [HttpDelete]
        [Route("deleteimg/{userId}")]
        public async Task<ActionResult<Response>> DeleteImage(string userId)
        {
            try
            {
                Response response = await _userService.DeleteImage(userId);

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
        public static string GetContentType(string fileExtension)
        {
            // Define the content types for different file extensions
            switch (fileExtension.ToLower())
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                // Add more cases for other supported file extensions if needed
                default:
                    return "application/octet-stream"; // Default content type for unknown file types
            }
        }

    }
}
