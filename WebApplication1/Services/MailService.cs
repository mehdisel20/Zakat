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
using System.Net.Security;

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
            SmtpClient smtp = new SmtpClient("mail.chafaf.org", 587);
            NetworkCredential Credentials = new NetworkCredential("noreply@chafaf.org", "1nbBZq51Rt@");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;
            mail.IsBodyHtml = true;



            mail.From = new MailAddress("noreply@chafaf.org");
            mail.To.Add(user.Email);
            mail.Subject = "Confirm your email";
            mail.ReplyToList.Add(new MailAddress("info.chafaf@gmail.com"));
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
            SmtpClient smtp = new SmtpClient("mail.chafaf.org", 587);
            NetworkCredential Credentials = new NetworkCredential("noreply@chafaf.org", "1nbBZq51Rt@");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;
            mail.IsBodyHtml = true;
            mail.From = new MailAddress("noreply@chafaf.org");
            mail.To.Add("nahariseomaniak@gmail.com");
            mail.Subject = "User Request";
            mail.ReplyToList.Add(new MailAddress("info.chafaf@gmail.com"));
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
            SmtpClient smtp = new SmtpClient("mail.chafaf.org", 587);
            NetworkCredential Credentials = new NetworkCredential("noreply@chafaf.org", "1nbBZq51Rt@");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;
            mail.IsBodyHtml = true;

            mail.From = new MailAddress("noreply@chafaf.org");
            mail.To.Add(user.Email);
            mail.Subject = "Reset your Zakat By chafaf password ";
            mail.ReplyToList.Add(new MailAddress("info.chafaf@gmail.com"));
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

            SmtpClient smtp = new SmtpClient("mail.chafaf.org", 587);
            NetworkCredential Credentials = new NetworkCredential("noreply@chafaf.org", "1nbBZq51Rt@");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;
            mail.IsBodyHtml = true;

            mail.From = new MailAddress("noreply@chafaf.org");
            mail.To.Add(mailer.Email);
            mail.Subject = mailer.Subject;
            mail.ReplyToList.Add(new MailAddress("info.chafaf@gmail.com"));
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
            using (SmtpClient smtp = new SmtpClient("mail.chafaf.org", 587))
            {
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("noreply@chafaf.org", "1nbBZq51Rt@");
                smtp.EnableSsl = true;
                ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, SslPolicyErrors) => true;

                using (MailMessage mail = new MailMessage())
                {
                    mail.IsBodyHtml = true;
                    mail.From = new MailAddress("noreply@chafaf.org");
                    mail.To.Add(mailer.Email);
                    mail.Subject = mailer.Subject;
                    mail.ReplyToList.Add(new MailAddress("info.chafaf@gmail.com"));


                    var builder = new BodyBuilder();
                    using (StreamReader SourceReader = System.IO.File.OpenText("./Mails/ValidationMail.cshtml"))
                    {
                        builder.HtmlBody = await SourceReader.ReadToEndAsync();
                    }
                    var values = mailer.Body.Split('-', 2);
                    string messageBody = string.Format(builder.HtmlBody,
                        values[0],
                        values[1]
                    );
                    mail.Body = messageBody;

                    smtp.Send(mail);
                }
            }
            return true;
        }




    }

}
