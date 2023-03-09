using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Services
{
    public class AuthentificationService:IAuthentificationService
    {
        private readonly IUserRepository _userRepository;

        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;


        public AuthentificationService(UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager, IUserRepository userRepository,
            IConfiguration configuration )
        {
            _userRepository = userRepository;

            _configuration = configuration;
            _userManager = userManager;
            _roleManager = roleManager;


        }

        public async Task<Response> Register(RegisterModel model)
        {
            
            var userExists = await _userRepository.SelectByEmail(model.Email);
            if (userExists != null)
            {
                return new Response { Status = "Error", Message = "User already exists!" };
            }
            else
            {
                User user = new()
                {
                    Email = model.Email,
                    Name = model.Name,
                    PhoneNumber = model.Phone,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = model.Email
                };
                var result = await _userRepository.InsertUser(user, model.Password);
                if (result != null)
                {
                     return new Response
                    {
                        Status = "Success",
                        Message = "User created successfully!"
                    };
                }
                else
                {
                    return new Response { Status = "Error", Message = "User creation failed! Please check user details and try again." };
                }

            }
        }

        public async Task<Response> RegisterAdmin(RegisterModel model)
        {
            var userExists = await _userRepository.SelectByEmail(model.Email);
            if (userExists != null)
            {
                return new Response { Status = "Error", Message = "Admin creation failed!" };
            }
            User user = new()
            {
                Email = model.Email,
                Name = model.Name,
                PhoneNumber = model.Phone,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = model.Email
            };
            var result = await _userRepository.InsertUser(user, model.Password);
            if (result == null)
            {
                return new Response { Status = "Error", Message = "User already exists!" };
               
            }
            if (!await _roleManager.RoleExistsAsync(UserRoles.Admin))
                await _roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
            if (!await _roleManager.RoleExistsAsync(UserRoles.User))
                await _roleManager.CreateAsync(new IdentityRole(UserRoles.User));

            if (await _roleManager.RoleExistsAsync(UserRoles.Admin))
            {
                await _userManager.AddToRoleAsync(user, UserRoles.Admin);
            }
            if (await _roleManager.RoleExistsAsync(UserRoles.Admin))
            {
                await _userManager.AddToRoleAsync(user, UserRoles.User);
            }
            return new Response
            {
                Status = "Success",
                Message = "Admin created successfully!"
            };
        }
    }
    }
