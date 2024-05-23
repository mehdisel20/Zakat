using Coopzakat.Data;
using Coopzakat.Hubs;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using System.Net.Http.Headers;
using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public class DonationService : IDonationService
    {
        private readonly IHubContext<NotificationHub> _notificationHubContext;
        private readonly IMailService _mailService;
        private readonly ApplicationDbContext _context;
        IDonationRepository _donationRepository { get; set; }
        public DonationService(IDonationRepository donationRepository  , IHubContext<NotificationHub> notificationHubContext, IMailService mailService, ApplicationDbContext context)
        {
            _donationRepository = donationRepository;
            _notificationHubContext = notificationHubContext;
            _mailService = mailService;
            _context = context;
        }
        public async Task makeRequestAsync(int[] id, string token, string endpoint)
        {
            HttpClient httpClient = new HttpClient();

            var json = JsonSerializer.Serialize(id);

            // Create a new HttpRequestMessage
            var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:44349/transactions/" + endpoint)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };

            // Add the JWT Bearer token to the request headers
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbiIsImp0aSI6IjQwN2EzYjk4LTVmOTctNDhmNy1hMzI2LTM2MmYwZTVlYjkwNyIsImVtYWlsIjoiYWRtaW5AbWFpbC5jb20iLCJTb2NpYWxOdW1iZXIiOiIzNDQ0MTEiLCJDaWYiOiIzMDRiZDQ2Yi0xYzhhLTQzYzYtOTZlMC0wYjBkOGViZGMyMjQiLCJyb2xlcyI6WyJBRE1JTiIsIlVTRVIiXSwiZXhwIjoxNjc5ODQyNDQzLCJpc3MiOiJjb29waGFsYWwiLCJhdWQiOiJJY29vcGhhbGFsIn0.gv8biHWiSfBfZTk1M-K_Sp9NRURAc28nak9eGMHmTzM");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Send the request to the API endpoint
            var response = await httpClient.SendAsync(request);

        }

        //****************************  Donations ******************************** 
        public async Task<IEnumerable<object>> FindBy(string value)
        {
            IEnumerable<object> users = await _donationRepository.SelectBy(value);
            if (users == null)
            {
                throw new Exception("There are no users with this value.");
            }

            return users;
        }
        public async Task<Response> AddDonation(DonationPost donation)
        {
            var u = await _donationRepository.InsertDonation(donation);
            if (u != null)
            {
                return new Response() { Message = u, Status = "Success" };
            }
            else { return new Response() { Message = "Donation Insert Failed", Status = "Failed" }; }
        }


      
        public async Task<Response> DeleteDonations(int[] id)
        {

            var b = await _donationRepository.DeleteDonations(id);
            if (b) { return new Response() { Message = "Donation Status Updated ", Status = "Success" }; }
            else
            {
                return new Response() { Message = "Donation Status Update Failed", Status = "Failed" };
            }
        }

        public async Task<object> GetAllArchivedDonations()
        {
            return await _donationRepository.GetAllArchivedDonations();
        }

        public async Task<Response> UpdateDonation(DonationModel donation)
        {
            //  if(u== "Success") {
            return new Response() { Message = "Donation Updated Successfully", Status = "Success" };
            //  }else { return new Response() { Message = "Donation Update Failed", Status = "Failed" }; }
        }

        public async Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter)
        {
            return await _donationRepository.GetDonationsByUserId(filter);


        }

        public async Task<object> GetAllDonations(PaginationFilter filter)
        {
            var donations = await _donationRepository.GetAllDonations(filter);

            return donations;
        }

        public async Task<Response> ValidateDonations(int[] ids)
        {


            int s = 0;
            foreach (int i in ids)
            {
                var d = await _context.Donations
                    .Include(d => d.userInfo)
                    .Include(d => d.user)
                    .FirstOrDefaultAsync(d => d.Id == i);

                if (d != null)
                {
                    if (d.reference == null)
                    {
                        if (d.Status == Status.Progress)
                        {
                            d.Status = Status.Approuved;
                            int x = await _context.SaveChangesAsync();
                            s += x;
                        }
                    }
                    else
                    {
                        string email = null;

                        if (d.userInfo != null && d.UserId != null)
                        {
                             email = d.user.Email;

                        }
                        else if (d.userInfo != null && d.UserId == null)
                        {
                             email = d.userInfo.Email;
                        }

                        if (d.Status == Status.Progress)
                        {
                            d.Status = Status.Approuved;
                            int x = await _context.SaveChangesAsync();
                            s += x;

                            string message =  "RIB : " + "XXXX XXXX XXXX XXXX " + "  Reference :"+ d.reference;
                            MailModel mailModel = new MailModel()
                            {
                                Email = email ,
                                Subject = "Confirmed donation",
                                Body =  d.user.Name + '-' + message,
                            };
                            if (!await _mailService.SendDonationConfirmationEmail(mailModel))
                            {
                                throw new Exception(
                                    "erreeur d envoie");
                            }
                        }
                    }
                }
                else
                {
                    return new Response
                    {
                        Status = "Failed"
                    };
                }
            }
            return new Response
            {
                Status = "Success",
                Message = "tst"

            };
            
        }
        
        public async Task<Response> RejectDonations(int[] id)
        {

            var b = await _donationRepository.RejectDonations(id);
            if (b) { return new Response() { Message = "Donation Status Updated ", Status = "Success" }; }
            else
            {
                return new Response() { Message = "Donation Status Update Failed", Status = "Failed" };
            }
        }


        public async Task<object> GetNumberOfDonationsByMonth(DateTime startDate, DateTime endDate)
        {
            var donationByMonth = await _donationRepository.GetNumberOfDonationsByMonth(startDate, endDate);

            return donationByMonth;
        }

        public async Task<object> GetBalanceByMonth(DateTime startDate, DateTime endDate)
        {
            var BalanceByMonth = await _donationRepository.GetBalanceByMonth(startDate, endDate);

            return BalanceByMonth;
        }

        public async Task<object> GetBalanceByYear()
        {
            var BalanceByYear = await _donationRepository.GetBalanceByYear();

            return BalanceByYear;
        }


        public async Task<object> getNumberOfDonationsByYear()
        {
            var donationByYear = await _donationRepository.getNumberOfDonationsByYear();

            return donationByYear;
        }


        public async Task<object> getSoldeByMonth(DateTime startDate, DateTime endDate)
        {
            var soldeByMonth = await _donationRepository.getSoldeByMonth(startDate, endDate);

            return soldeByMonth;
        }


        //****************************  Projets ******************************** 

        public async Task<Response> DeleteProjects(int id)
        {
            var u = await _donationRepository.DeleteProjects(id);
            if (u == "Success")
            {
                return new Response() { Message = "Project Deleted Successfully", Status = "Success" };
            }
            else { return new Response() { Message = "Project Delete Failed", Status = "Failed" }; }
        }

      
        public async Task<object> GetProjects()
        {
            var donations = await _donationRepository.GetProjects();

            return donations;
        }

        public async Task<Response> AddProjects(ProjectPost projectPost)
        {
            var u = await _donationRepository.InsertProjects(projectPost);
            if (u != null)
            {
                return new Response() { Message = u, Status = "Success" };
            }
            else { return new Response() { Message = "Project Insert Failed", Status = "Failed" }; }
        }

        public async Task<object> GetAllProjects(PaginationFilter filter)
        {
            var projects = await _donationRepository.GetAllProjects(filter);

            return projects;
        }

        public async Task<Response> UpdateProjects(UpdateProjectModel updateProjectModel)
        {
            var result = await  _donationRepository.UpdateProjects(updateProjectModel);
            if (result == "Success") { return new Response() { Message = "Project Updated ", Status = "Success" }; }
            else if (result == "Failed")
            {
                return new Response() { Message = "Project Update Failed", Status = "Failed" };
            }
            else return new Response() { Message = "Debe ingresar una cantidad inferior o igual al pago total", Status = "Failed" };
        }
    }
}
