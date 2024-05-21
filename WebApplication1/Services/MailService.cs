using System.Net.Mail;
using System.Net;
using WebApplication1.Data;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using SmtpClient = System.Net.Mail.SmtpClient;
using Coopzakat.Model;
using Microsoft.AspNetCore.Identity;

namespace Coopzakat.Services
{
    public class MailService : IMailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;

        public MailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        MailMessage mail = new MailMessage();
        private void btnSend_Click(object sender, System.EventArgs e)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;


            // mail.From = new MailAddress("infos.coophalal@gmail.com"); //IMPORTANT: This must be same as your smtp authentication address.
            // mail.To.Add(user.Email);

            //set the content 
            //  mail.Subject = "test";
            // mail.Body = "test email";


            //send the message 
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 25);

            //IMPORANT:  Your smtp login email MUST be same as your FROM address. 
            NetworkCredential Credentials = new NetworkCredential("nahariseomaniak@gmail.com", "nxbi mggi vcee yykf");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            smtp.Send(mail);
            mail.IsBodyHtml = true;

        }
        /* public async Task SendMail()
         {
             /* send email
             using var smtp = new SmtpClient();
             smtp.Connect(_configuration["Mail:Host"], Convert.ToInt32(_configuration["Mail:Port"]),
                 SecureSocketOptions.StartTls);
             smtp.Authenticate(_configuration["Mail:Email"], _configuration["Mail:Password"]);
             await smtp.SendAsync(mail);
             smtp.Disconnect(true);



             SmtpClient sc = new SmtpClient();
             MailMessage mail = new MailMessage();

             // mail.From = new MailAddress("postmaster@halalbusinessinspain.com");
             //mail.To.Add(user.Email);
             //mail.Subject = "This is a Test Mail";

             // mail.Body = "test gmail";
             mail.IsBodyHtml = true;
             sc.Host = "smtp.gmail.com";
             sc.Port = 465;
             sc.UseDefaultCredentials = false;
             sc.Credentials = new System.Net.NetworkCredential("infos.coophalal@gmail.com", "ppgsdawkvkabhhff");
             sc.EnableSsl = true;



         }
        */
        public async Task<bool> SendConfirmMail(User user, string token)
        {
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 25);
            NetworkCredential Credentials = new NetworkCredential("ceiefi.es@gmail.com", "qphnhagprasckdaz");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            mail.IsBodyHtml = true;



            mail.From = new MailAddress("info@coophalal.eu");
            mail.To.Add(user.Email);
            mail.Subject = "Confirma tu correo";
            var builder = new BodyBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/ConfirmMail.cshtml"))
            {
                builder.HtmlBody = SourceReader.ReadToEnd();
            }

            string messageBody = string.Format(builder.HtmlBody,
                user.Name,
                token + '-' + user.Email
            );
            mail.Body = messageBody;

            smtp.Send(mail);
            return true;
        }
        public async Task<bool> SendRequestMail(RequestModel requestModel)
        {
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            NetworkCredential Credentials = new NetworkCredential("nahariseomaniak@gmail.com", "wtvb ylrb corw qlek");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            mail.IsBodyHtml = true;
            mail.From = new MailAddress("info@coophalal.eu");
            mail.To.Add("nahariseomaniak@gmail.com");
            mail.Subject = "Peticion del Usuario";
            var builder = new BodyBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/RequestMail.cshtml"))
            {
                builder.HtmlBody = SourceReader.ReadToEnd();
            }

            string messageBody = string.Format(builder.HtmlBody,
                requestModel.FullName,
                requestModel.Message,
                requestModel.SenderEmail,
                requestModel.SocialNumber
               


            );
            mail.Body = messageBody;

            smtp.Send(mail);
            return true;
        }
        


        public async Task<bool> SendForgetMail(IdentityUser user, string token)
        {
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            //NetworkCredential Credentials = new NetworkCredential("ceiefi.es@gmail.com", "qphnhagprasckdaz");
            NetworkCredential Credentials = new NetworkCredential("nahariseomaniak@gmail.com", "wtvb ylrb corw qlek");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            mail.IsBodyHtml = true;

            mail.From = new MailAddress("info@coophalal.eu");
            mail.To.Add(user.Email);
            mail.Subject = "Réinitialiser votre mot de passe Zakat By chafaf ";
            var builder = new BodyBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/ForgetMail.cshtml"))
            {
                builder.HtmlBody = SourceReader.ReadToEnd();
            }

            string messageBody = string.Format(builder.HtmlBody,
                user.UserName,
                token ,  user.Email
            );
            mail.Body = messageBody;

            smtp.Send(mail);
            return true;
        }

        public async Task<bool> SendValidationMail(MailModel mailer)
        {

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            NetworkCredential Credentials = new NetworkCredential("nahariseomaniak@gmail.com", "wtvb ylrb corw qlek");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            mail.IsBodyHtml = true;

            mail.From = new MailAddress("info@coophalal.eu");
            mail.To.Add(mailer.Email);
            mail.Subject = mailer.Subject;
            var builder = new BodyBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/ValidationMail.cshtml"))
            {
                builder.HtmlBody = SourceReader.ReadToEnd();
            }

            var values = mailer.Body.Split('-', 2);

            string messageBody = string.Format(builder.HtmlBody,
                values[0],
                values[1]
            );
            mail.Body = messageBody;

            smtp.Send(mail);
            return true;
        }

        

        public async Task<bool> SendDonationConfirmationEmail(MailModel mailer)
        {
            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            NetworkCredential Credentials = new NetworkCredential("nahariseomaniak@gmail.com", "wtvb ylrb corw qlek");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            mail.IsBodyHtml = true;
            mail.From = new MailAddress("info@coophalal.eu");
            mail.To.Add(mailer.Email);
            mail.Subject = mailer.Subject;
            var builder = new BodyBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/ValidationMail.cshtml"))
            {
                builder.HtmlBody = SourceReader.ReadToEnd();
            }
            var values = mailer.Body.Split('-', 2);
            string messageBody = string.Format(builder.HtmlBody,
                values[0],
                values[1]
            );
            mail.Body = messageBody;
            smtp.Send(mail);
            return true;
        }








        /* public async Task<bool> SendDonationConfirmationEmail(string recipientEmail, string GenerateUserID)
         {
             try
             {
                 // Configuration du client SMTP pour l'envoi d'e-mails
                 SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                 smtp.EnableSsl = true;
                 smtp.UseDefaultCredentials = false;
                 smtp.Credentials = new NetworkCredential("votreadresse@gmail.com", "votremotdepasse");

                 // Création du message e-mail
                 MailMessage mail = new MailMessage();
                 mail.From = new MailAddress("info@coophalal.eu");
                 mail.To.Add(recipientEmail);
                 mail.Subject = "Confirmation de votre don";

                 // Lecture du contenu HTML de votre modèle de courrier électronique
                 string body;
                 using (StreamReader reader = new StreamReader("./Mails/DonationConfirmationMail.cshtml"))
                 {
                     body = await reader.ReadToEndAsync();
                 }

                 // Remplacement des placeholders dans le contenu du courrier électronique avec les données de donation
                 body = body.Replace("{UserEmail}", recipientEmail);
                 body = body.Replace("{GenerateUserID}", generateUserID);

                 mail.Body = body;
                 mail.IsBodyHtml = true;

                 // Envoi de l'e-mail
                 smtp.Send(mail);

                 return true;
             }
             catch (Exception ex)
             {
                 // Gérer les exceptions liées à l'envoi de l'e-mail (par exemple, erreur d'authentification SMTP, problème de connexion Internet, etc.)
                 Console.WriteLine("Erreur lors de l'envoi de l'e-mail : " + ex.Message);
                 return false;
             }
         }*/

    }

}
