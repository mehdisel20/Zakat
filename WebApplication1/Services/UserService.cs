using Microsoft.AspNetCore.Identity;
using WebApplication1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using WebApplication1.Repositories;
using WebApplication1.Model;
using Coopzakat.Repositories;
using Coopzakat.Data;

namespace Coopzakat.Services
{
    public class UserService:IUserService
    {
        private readonly IBankAccountRepository _bankRepository;
        private readonly IUserRepository _userRepository;

        public UserService(IBankAccountRepository bankAccount, IUserRepository userRepository) {

            _bankRepository = bankAccount; _userRepository = userRepository;
            }

        /* public async Task<Response> UpdateUser(User user)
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
         }*/
        public async Task<Response> Validate(List<string> users)
        {
            bool temoin = true;
            foreach (string id in users)
            {
                User user = (User)await _userRepository.SelectById(id);
                user.Status = Status.Approuved;
                var result = await _userRepository.UpdateUser(user);
                if (result.Succeeded)
                {
                    /* string message = "Felicitaciones que su cuenta se ha aprobado con éxito";
                     MailModel mailModel = new MailModel()
                     {
                         Email = user.Email,
                         Subject = "User Approuved",
                         Body = user.Name + '-' + message,
                     };
                     if (!await _mailService.SendValidationMail(mailModel))
                     {
                         throw new Exception(
                             "Hay un problema con el envío del correo de contraseña de reinicio, verifique su correo electrónico");
                     }*/

                    BankAccount account = new BankAccount()
                    {
                        AccountNumber = "Coopz-" + Guid.NewGuid().ToString("D"),
                        Balance = 0.0,
                        DateCreated = DateTime.Now,
                        UserId = user.Id,
                        Status = Status.Approuved
                    };
                    await _bankRepository.InsertBankAccount(account);
                }
                else
                {
                    temoin = false;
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
