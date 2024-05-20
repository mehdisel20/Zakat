using Coopzakat.Model;
using WebApplication1.Data;

namespace Coopzakat.Services
{
    public interface IMailService
    {// Task SendMail();
        Task<bool> SendConfirmMail(User user, string token);
        Task<bool> SendForgetMail(User user, string token);
        Task<bool> SendRequestMail(RequestModel requestModel);
        Task<bool> SendValidationMail(MailModel mailer);
        // Task<bool> SendDonationConfirmationEmail(User user, string référence,double Amount);
        Task<bool> SendDonationConfirmationEmail(MailModel mailer);
    };
}
