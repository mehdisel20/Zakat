using Microsoft.AspNetCore.Identity;
using WebApplication1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using WebApplication1.Repositories;
using WebApplication1.Model;
using Coopzakat.Repositories;
using Coopzakat.Data;
using Coopzakat.Model;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Diagnostics;

namespace Coopzakat.Services
{
    public class UserService:IUserService
    {
        private readonly IBankAccountRepository _bankRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMailService _mailService;

        public UserService(IBankAccountRepository bankAccount, IUserRepository userRepository, IMailService mailService) {

            _bankRepository = bankAccount; _userRepository = userRepository; _mailService = mailService;
            }
        public async Task makeRequestAsync(List<string> strings, string token, string endpoint)
        {
            HttpClient httpClient = new HttpClient();

            var json = JsonSerializer.Serialize(strings);

            // Create a new HttpRequestMessage
            var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:44349/User/" + endpoint)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };

            // Add the JWT Bearer token to the request headers
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbiIsImp0aSI6IjQwN2EzYjk4LTVmOTctNDhmNy1hMzI2LTM2MmYwZTVlYjkwNyIsImVtYWlsIjoiYWRtaW5AbWFpbC5jb20iLCJTb2NpYWxOdW1iZXIiOiIzNDQ0MTEiLCJDaWYiOiIzMDRiZDQ2Yi0xYzhhLTQzYzYtOTZlMC0wYjBkOGViZGMyMjQiLCJyb2xlcyI6WyJBRE1JTiIsIlVTRVIiXSwiZXhwIjoxNjc5ODQyNDQzLCJpc3MiOiJjb29waGFsYWwiLCJhdWQiOiJJY29vcGhhbGFsIn0.gv8biHWiSfBfZTk1M-K_Sp9NRURAc28nak9eGMHmTzM");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Send the request to the API endpoint
            var response = await httpClient.SendAsync(request);


        }
        public async Task<IEnumerable<User>> FindBy(string value)
        {
            IEnumerable<User> users = await _userRepository.SelectBy(value);
            if (users == null)
            {
                throw new Exception("There are no users with this value");
            }

            return users;
        }
        public async Task<Response> ChangeEmail(EmailUpdateModel model)
        {
            var user = await _userRepository.SelectById(model.Uid);
            bool temoin = await _userRepository.EmailExists(model.NewEmail);
            if (temoin)
            {
                throw new Exception("This email already exists, please enter another valid email");
            }

            user.Email = model.NewEmail;
            user.UserName = model.NewEmail;

            user.EmailConfirmed = false;

            var result = await _userRepository.UpdateUser((User)user);

            if (!result.Succeeded)
            {
                throw new Exception("An error occurred while updating the user, please try again later");
            }

            string token = await _userRepository.GenerateConfirmationToken((User)user);

          //  await _mailService.SendConfirmMail(user, token);

            return new Response
            {
                Status = "success",
                Message =
                    "The email has been successfully updated, you must confirm your new email by clicking on the link sent to your new email"
            };
        }

        public async Task<Response> ChangeInfo(UserInfoModel model)
        {
            User user = (User)await _userRepository.SelectById(model.Uid);
            if (model.Name is not null) user.Name = model.Name; 
            if (model.Email is not null) user.Email = model.Email; user.UserName = model.Email;

            if (model.SocialNumber is not null) user.SocialNumber = model.SocialNumber;
           if(model.Phone is not null) user.PhoneNumber = model.Phone;

            var result = await _userRepository.UpdateUser(user);

            if (!result.Succeeded)
            {
                throw new Exception("An error occurred while updating the user, please try again later");
            }

            return new Response
            {
                Status = "Success",
                Message = "The user's information has been successfully changed"
            };
        }
        public async Task<Response> DeleteImage(string userId)
        {
            User user = (User)await _userRepository.SelectById(userId);
            user.ImagePath = null;
            var result = await _userRepository.UpdateUser(user);

            if (!result.Succeeded)
            {
                throw new Exception("An error occurred while updating the user, please try again later");
            }

            return new Response
            {
                Status = "Success",
                Message = "The user information has been successfully changed"
            };
        }

        public async Task<Response> ChangePassword(PasswordUpdateModel model)
        {
            Exception e = new Exception();
            var user = await _userRepository.SelectById(model.Uid);
            bool temoin = await _userRepository.CheckPassword((User)user, model.CurrentPassword);
            if (!temoin)
            {
                e.Data.Add("password_error", "The current password is incorrect");
                throw e;
            }

            string token = await _userRepository.GenerateResetToken((User)user);
            IdentityResult res = await _userRepository.ResetPassword((User)user, token, model.NewPassword);
            if (!res.Succeeded)
            {
                e.Data.Add("new_password_error", "The password does not change, please try again later");
                throw e;
            }

            return new Response
            {
                Status = "success",
                Message = "The password has been changed, you can log in with a new password"
            };
        }

        public async Task<Response> Delete(UserPostModel userPostModel)
        {
            bool temoin = true;
        //  this.makeRequestAsync(userPostModel.Users, userPostModel.Token, "Delete");
           
            foreach (string id in userPostModel.Users)
            {
                User user = (User)await _userRepository.SelectById(id);

 
                if (await _bankRepository.HasActivated(id))
                {
                    throw new Exception(
                        "This user has a proper BankAccount, and May has made some transactions with it, you should check their bank account status before deleting the user.");
                }

             /*   var requests = await _requestRepository.SelectByUser(id);

                foreach (var request in requests)
                {
                    await _requestRepository.RemoveRequest(request);
                }*/

                var result = await _userRepository.DeleteUser(user);
                if (result.Succeeded)
                {
                   string message = "Unfortunately, your account has been deleted";
                    MailModel mailModel = new MailModel()
                    {
                        Email = user.Email,
                        Subject = "Account deleted",
                        Body = user.Name + '-' + message,
                    };
                    if (!await _mailService.SendValidationMail(mailModel))
                    {
                        throw new Exception(
                            "There is a problem with sending the password reset email, please check your email.");
                    }
                }
                else
                {
                    temoin = false;
                }
            }

            if (!temoin)
            {
                throw new Exception("The user has not been deleted, please try again later.");
            }

            return new Response
            {
                Status = "Success",
                Message = "The user has been successfully deleted."
            };
        }
        public async Task<object> GetAllUsers(PaginationFilter filter)
        {
            var users = await _userRepository.GetAllUsers(filter);

            return users;
        }

        public async Task<int> GetApprouvedUsers()
        { 
            var users = await _userRepository.GetApprouvedUsers();
            return users;
        }
        public async Task<Response> Reject(UserPostModel userPostModel)
        {
           // this.makeRequestAsync(userPostModel.Users, userPostModel.Token, "reject");
            bool temoin = false;
            foreach (string id in userPostModel.Users)
            {
                User user = (User)await _userRepository.SelectById(id);
                if (user.Status == Status.Progress)
                {
                    user.Status = Status.Rejected;
                    var result = await _userRepository.UpdateUser(user);
                    temoin = true;
                    if (result.Succeeded)
                    {
                         string message = "Unfortunately, your account has been rejected";
                          MailModel mailModel = new MailModel()
                          {
                              Email = user.Email,
                              Subject = "Account rejected",
                              Body = user.Name + '-' + message,
                          };
                          if (!await _mailService.SendValidationMail(mailModel))
                          {
                              throw new Exception(
                                  "There is a problem with sending the password reset email, please check your email");
                          }
                    }
                   
                }
            }

            if (!temoin)
            {
                throw new Exception("Some users have not been rejected, please try again later");
            }

            return new Response
            {
                Status = "Success",
                Message = "The user has been successfully rejected"
            };
        }

        public async Task<Response> UpdateUser(User user)
         {
             IdentityResult identityResult = await _userRepository.UpdateUser(user);
             if (identityResult.Succeeded)
             {
                 return new Response
                 {
                     Status = "Success",
                     Message = "User updated successfully!"
                 };
             }
             return new Response
             {
                 Status = "Failed",
                 Message = "User is Not Updated"
             };
         }
        public async Task<Response> Validate(UserPostModel userPostModel)
        {
            //this.makeRequestAsync(userPostModel.Users, userPostModel.Token, "validate");
            bool temoin = false;
            foreach (string id in userPostModel.Users)
            {
                User user = (User)await _userRepository.SelectById(id);
                if (user.Status == Status.Progress)
                {
                    user.Status = Status.Approuved;
                    var result = await _userRepository.UpdateUser(user);
                    if (result.Succeeded)
                    {
                         string message = "Congratulations your account has been approved";
                         MailModel mailModel = new MailModel()
                         {
                             Email = user.Email,
                             Subject = "Approved Account",
                             Body = user.Name + '-' + message,
                         };
                         if (!await _mailService.SendValidationMail(mailModel))
                         {
                             throw new Exception(
                                 "There is a problem with sending the password reset email, please check your email");
                         }

                        BankAccount account = new BankAccount()
                        {
                            AccountNumber = "Coopz-" + Guid.NewGuid().ToString("D"),
                            Balance = 0.0,
                            DateCreated = DateTime.Now,
                            UserId = user.Id,
                            Status = Status.Approuved
                        };
                        await _bankRepository.InsertBankAccount(account);
                        temoin = true;
                    }
                    
                }
            }

            if (!temoin)
            {
                throw new Exception("Some users have not been updated, please try again later");
            }

            return new Response
            {
                Status = "Success",
                Message = "The user has been successfully validated"
            };
        }

    }
}
