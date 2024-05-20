using Coopzakat.Data;
using Coopzakat.Hubs;
using Coopzakat.Model;
using Coopzakat.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;
using NETCore.MailKit.Core;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Repositories;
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

        private readonly IUserRepository _userRepository;
       // private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
        private readonly IMailService _mailService;

        public AuthenticateController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IAuthentificationService authservice,
            IConfiguration configuration,
            INotificationService notificationService,
            IMailService mailService,
            IHubContext<NotificationHub> notificationHubContext )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _authservice = authservice;
            _notificationService = notificationService;
            _notificationHubContext = notificationHubContext;
            _mailService= mailService;
            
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

        //Reset password : 
       /* [HttpPost("request")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
        {
            //User user = (User)await _userManager.FindByNameAsync(model.Username);

            //var user = _userRepository.FindByEmail(email);
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            var token = GenerateResetToken();

            var resetToken = new PasswordResetToken { UserId = user.Id, Token = token, ExpiryDate = DateTime.UtcNow.AddHours(1) };
            _passwordResetTokenRepository.SaveToken(resetToken);

            await _emailService.SendPasswordResetEmail(email, token);

            return Ok("Email sent for password reset");
        }*/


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

        [HttpPost]
        [Route("forgotpassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return NotFound("Utilisateur non trouvé.");
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _mailService.SendForgetMail(user, token);

            return Ok("Un e-mail de réinitialisation de mot de passe a été envoyé à votre adresse e-mail enregistrée.");
      
        }


        [HttpPost("ResetPassword")]
        public async Task<ActionResult<string>> ResetPassword([FromBody] ResetPass model)
        {
            var user = await _userManager.FindByIdAsync(model.Email);
             if (user == null)
             {
                 return "User not found";
             }

            var result = await _authservice.ResetPasswordAsync(model.Email, model.NewPassword, model.Token);
            if (result == "Succeeded")
            {
                return Ok(new { str = "Succeeded" });
            }
            else if (result == "Failed")
            {
                return BadRequest(new { str = "Failed" });

            }
            return BadRequest(new { str = "user not found" });


        }


    }
}
