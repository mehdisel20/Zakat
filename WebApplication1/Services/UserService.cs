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
                throw new Exception("No existe usuarios con este valor");
            }

            return users;
        }
        public async Task<Response> ChangeEmail(EmailUpdateModel model)
        {
            var user = await _userRepository.SelectById(model.Uid);
            bool temoin = await _userRepository.EmailExists(model.NewEmail);
            if (temoin)
            {
                throw new Exception("Este correo electrónico ya existe, ingrese otro correo electrónico válido");
            }

            user.Email = model.NewEmail;
            user.UserName = model.NewEmail;

            user.EmailConfirmed = false;

            var result = await _userRepository.UpdateUser((User)user);

            if (!result.Succeeded)
            {
                throw new Exception("Se produjo un error al actualizar al usuario, intente nuevamente más tarde");
            }

            string token = await _userRepository.GenerateConfirmationToken((User)user);

          //  await _mailService.SendConfirmMail(user, token);

            return new Response
            {
                Status = "success",
                Message =
                    "El correo electrónico se ha actualizado correctamente, debe confirmar su nuevo correo electrónico haciendo clic en el enlace enviado a su nuevo correo electrónico"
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
                throw new Exception("Se produjo un error al actualizar al usuario, intente nuevamente más tarde");
            }

            return new Response
            {
                Status = "Success",
                Message = "La información del usuario se ha cambiado con éxito"
            };
        }
        public async Task<Response> DeleteImage(string userId)
        {
            User user = (User)await _userRepository.SelectById(userId);
            user.ImagePath = null;
            var result = await _userRepository.UpdateUser(user);

            if (!result.Succeeded)
            {
                throw new Exception("Se produjo un error al actualizar al usuario, intente nuevamente más tarde");
            }

            return new Response
            {
                Status = "Success",
                Message = "La información del usuario se ha cambiado con éxito"
            };
        }

        public async Task<Response> ChangePassword(PasswordUpdateModel model)
        {
            Exception e = new Exception();
            var user = await _userRepository.SelectById(model.Uid);
            bool temoin = await _userRepository.CheckPassword((User)user, model.CurrentPassword);
            if (!temoin)
            {
                e.Data.Add("password_error", "La contraseña actual no es correcta");
                throw e;
            }

            string token = await _userRepository.GenerateResetToken((User)user);
            IdentityResult res = await _userRepository.ResetPassword((User)user, token, model.NewPassword);
            if (!res.Succeeded)
            {
                e.Data.Add("new_password_error", "La contraseña no cambia, intente nuevamente más tarde");
                throw e;
            }

            return new Response
            {
                Status = "success",
                Message = "Se ha cambiado la contraseña, puede iniciar sesión con una nueva contraseña"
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
                        "Este usuario tiene un BankAccount apropiado, y May ha realizado algunas transacciones con él, debe verificar su situación de cuenta bancaria antes de eliminar al usuario");
                }

             /*   var requests = await _requestRepository.SelectByUser(id);

                foreach (var request in requests)
                {
                    await _requestRepository.RemoveRequest(request);
                }*/

                var result = await _userRepository.DeleteUser(user);
                if (result.Succeeded)
                {
                   string message = "Desafortunadamente, su cuenta ha sido eliminada";
                    MailModel mailModel = new MailModel()
                    {
                        Email = user.Email,
                        Subject = "Cuenta borrada",
                        Body = user.Name + '-' + message,
                    };
                    if (!await _mailService.SendValidationMail(mailModel))
                    {
                        throw new Exception(
                            "Hay un problema con el envío del correo de contraseña de reinicio, verifique su correo electrónico");
                    }
                }
                else
                {
                    temoin = false;
                }
            }

            if (!temoin)
            {
                throw new Exception("El usuario no ha sido eliminado, inténtelo de nuevo más tarde");
            }

            return new Response
            {
                Status = "Success",
                Message = "El usuario ha sido eliminado con éxito"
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
                         string message = "Desafortunadamente, su cuenta ha sido rechazada";
                          MailModel mailModel = new MailModel()
                          {
                              Email = user.Email,
                              Subject = "Cuenta rechazada",
                              Body = user.Name + '-' + message,
                          };
                          if (!await _mailService.SendValidationMail(mailModel))
                          {
                              throw new Exception(
                                  "Hay un problema con el envío del correo de contraseña de reinicio, verifique su correo electrónico");
                          }
                    }
                   
                }
            }

            if (!temoin)
            {
                throw new Exception("Algunos usuarios no han sido rechazados, inténtelo de nuevo más tarde");
            }

            return new Response
            {
                Status = "Success",
                Message = "El usuario ha sido rechazado con éxito"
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
                         string message = "Felicitaciones que su cuenta se ha aprobado con éxito";
                         MailModel mailModel = new MailModel()
                         {
                             Email = user.Email,
                             Subject = "Cuenta Aprobada",
                             Body = user.Name + '-' + message,
                         };
                         if (!await _mailService.SendValidationMail(mailModel))
                         {
                             throw new Exception(
                                 "Hay un problema con el envío del correo de contraseña de reinicio, verifique su correo electrónico");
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
                throw new Exception("Algunos usuarios no han sido aprendidos, inténtelo de nuevo más tarde");
            }

            return new Response
            {
                Status = "Success",
                Message = "El usuario ha sido validado con éxito"
            };
        }

    }
}
