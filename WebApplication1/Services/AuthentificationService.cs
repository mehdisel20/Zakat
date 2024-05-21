using WebApplication1.Data;
using WebApplication1.Model;
using WebApplication1.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Microsoft.AspNetCore.Identity;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;
using Coopzakat.Model;
using Coopzakat.Services;

namespace WebApplication1.Services
{
    public class AuthentificationService : IAuthentificationService
    {
        private readonly IUserRepository _userRepository;

        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;
        

        public AuthentificationService(UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager, IUserRepository userRepository,
            IConfiguration configuration)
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
               /* HttpClient httpClient = new HttpClient();
                //String t = model.Token;
                var json = JsonSerializer.Serialize(model);

                var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:33124/authentification/register")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                // request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "");

                var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();*/
                User user = new()
                {
                    SocialNumber = model.SocialNumber,
                    Email = model.Email,
                    Name = model.Name,
                    PhoneNumber = model.Phone,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = model.Email,
                   // Id = responseContent,
                    DateCreated = DateTime.Now,
                    IdFiscal=model.IdFiscal,
                    IdFiscalNiDi=model.IdFiscalNiDi,
                    DataofBirth=model.DataofBirth,
                    Entity=model.Entity,
                    Address=model.Address,
                    Locality=model.Locality,
                    FirstName=model.FirstName,
                    LastName=model.LastName,
                    Country=model.Country,

                };
                //if (responseContent != null) { String responseObject = JsonSerializer.Deserialize<String>(responseContent); }
                //  user.Id = responseContent;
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
                // }
                //  else
                //  {
                //    return new Response { Status = "Error", Message = "User creation failed! Problem In Other Server" };
                //  }


            }
        }


        public async Task<Response> RegisterAdmin(RegisterModel model)
        {
            var userExists = await _userRepository.SelectByEmail(model.Email);
            if (userExists != null)
            {
                return new Response { Status = "Error", Message = "Admin creation failed!" };
            }
            else
            {
               /* HttpClient httpClient = new HttpClient();
                //String t = model.Token;
                var json = JsonSerializer.Serialize(model);

                var request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:33124/authentification/administrateur/register")
                {
                    Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                };
                // request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "");

                var response = await httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();*/
                User user = new()
                {
                    Email = model.Email,
                    Name = model.Name,
                    PhoneNumber = model.Phone,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = model.Email,
                    IsAdmin = true,
                   // Id = responseContent,
                    SocialNumber = model.SocialNumber,
                    DateCreated = DateTime.Now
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

        public async Task<string> ResetPasswordAsync(string email, string password, string Token)
        {
            var user = await _userManager.FindByEmailAsync(email);
            //var ptoken = await _userManager.GeneratePasswordResetTokenAsync(user);
            if (user == null)
            {
                return "User not found";
            }
            var result = await _userManager.ResetPasswordAsync(user, Token, password);
            if (result.Succeeded)
            {
                return "Succeeded";
            }
            return "Failed";
        }


    }
    }
