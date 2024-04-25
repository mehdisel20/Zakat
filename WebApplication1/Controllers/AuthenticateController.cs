using Coopzakat.Data;
using Coopzakat.Hubs;
using Coopzakat.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase    
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAuthentificationService _authservice;

        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        private readonly INotificationService _notificationService;
        private readonly IHubContext<NotificationHub> _notificationHubContext;

        public AuthenticateController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IAuthentificationService authservice,
            IConfiguration configuration, 
            INotificationService notificationService,
            IHubContext<NotificationHub> notificationHubContext)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _authservice = authservice;
            _notificationService = notificationService;
            _notificationHubContext = notificationHubContext;
        }


        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            User user = (User)await _userManager.FindByNameAsync(model.Username);
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                if (user.IsAdmin==false && user?.Status == Status.Progress)
                {
                    return NotFound("El usuario aún no ha sido aprobado");
                }
                else if (user.IsAdmin == false && (user?.Status == Status.Canceled || user?.Status == Status.Rejected))
                {
                    return NotFound("has sido eliminado");
                }

                var userRoles = await _userManager.GetRolesAsync(user);
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                };

                foreach (var userRole in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }

               var token = GetToken(authClaims);

                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo
                    
                });
            }
            return Unauthorized("Ha ocurrido un error de inicio de sesión. Por favor, verifique sus credenciales e intente de nuevo.");
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        { 
           var response= await _authservice.Register(model);
            if(response != null) {
                if (response.Status == "Success") {
                    var notificationInsertResult = await _notificationService.InsertNewUserNotification(model.Name);
                    if (notificationInsertResult.Status == "Success")
                    {
                        await _notificationHubContext.Clients.All.SendAsync("ReceiveNotification", "New user : " + model.Name);
                        return Ok(response); 
                    }
                    else
                    {
                        return BadRequest(new { Message = "Error while inserting notification" });
                    }
                }

            }
            else
            {
                return BadRequest(new { Message = "Error while registring" });
            }
            return BadRequest();
        }

        [HttpPost]
        [Route("register-admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterModel model)
        {
            var response = await _authservice.RegisterAdmin(model);
            if (response.Status == "Success") { return Ok(response); }
            else return BadRequest();
        }

        private JwtSecurityToken GetToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

            return token;
        }
    }
}
