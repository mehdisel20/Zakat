using Coopzakat.Data;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Coopzakat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = UserRoles.User)]
    public class DonationController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        
        public IDonationService _donationService;
        private readonly UserManager<IdentityUser> _userManager;
        public DonationController(IDonationService donationService, IHttpContextAccessor httpContextAccessor, UserManager<IdentityUser> userManager)
        {
            _donationService = donationService;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        [HttpPost]
        [Route("delete")]
        public async Task<ActionResult<Response>> DeleteDonation([FromBody] UpdateDonationModel update)
        {
           
            var u = await _donationService.DeleteDonation(update.ids, update.token);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }
        [HttpPost]
        [Route("validate")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<Response>> ValidateDonations([FromBody]UpdateDonationModel update)
        {

            var u = await _donationService.ValidateDonations(update.ids,update.token);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }
        [HttpPost]
        [Route("reject")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<Response>> RejectDonations([FromBody] UpdateDonationModel update)
        {

            var u = await _donationService.RejectDonations(update.ids, update.token);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }
        [HttpGet]
        [Route("userdonations")]
        [Authorize(Roles = UserRoles.User)]
        public async Task<ActionResult<object>> GetDonations([FromQuery] PaginationFilter filter)
        {

            var u = await _donationService.GetDonationsByUserId(filter);
           return Ok(u);

        }
       
        [HttpGet]
        [Route("get-transactions")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> GetAllDonations([FromQuery] PaginationFilter filter)
        {

            var u = await _donationService.GetAllDonations(filter);
            return Ok(u);

        }
        [HttpPost]
        [Route("add-donation")]
        [AllowAnonymous]
        public async Task<ActionResult<Transaction>> AddDonation(TransactionModel transaction)
        {
            return Ok();
        }
            [HttpPost]
        [Route("add-transaction")]
        [AllowAnonymous]
        public async Task<ActionResult<Transaction>> AddTransaction( DonationPost donationPost)
        {
             HttpClient httpClient = new HttpClient();
             String t = donationPost.transaction.Token;
             // Serialize the transactionModel to JSON

             var json = JsonSerializer.Serialize(donationPost.transaction);

             // Create a new HttpRequestMessage
             var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:44349/transactions")
             {
                 Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
             };

             // Add the JWT Bearer token to the request headers
             //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbiIsImp0aSI6IjQwN2EzYjk4LTVmOTctNDhmNy1hMzI2LTM2MmYwZTVlYjkwNyIsImVtYWlsIjoiYWRtaW5AbWFpbC5jb20iLCJTb2NpYWxOdW1iZXIiOiIzNDQ0MTEiLCJDaWYiOiIzMDRiZDQ2Yi0xYzhhLTQzYzYtOTZlMC0wYjBkOGViZGMyMjQiLCJyb2xlcyI6WyJBRE1JTiIsIlVTRVIiXSwiZXhwIjoxNjc5ODQyNDQzLCJpc3MiOiJjb29waGFsYWwiLCJhdWQiOiJJY29vcGhhbGFsIn0.gv8biHWiSfBfZTk1M-K_Sp9NRURAc28nak9eGMHmTzM");
            //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",t );

             // Send the request to the API endpoint
             var response = await httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            // Deserialize the response content to the desired object type
            int responseObject = JsonSerializer.Deserialize<int>(responseContent);
           

            DonationModel donationModel = new DonationModel();
            donationModel.dateDonation = donationPost.transaction.dateTransaction;
            donationModel.Amount = donationPost.transaction.Amount;
            donationModel.DonationInfo = donationPost.transaction.Motif;
            donationModel.ProjectInfo = donationPost.ProjectInfo;
            donationModel.id = responseObject;
            
            var s = await _donationService.AddDonation(donationModel);


            // Return the TransactionActionResult to the client
            if (s.Status=="Success")
            {
                return Ok(responseObject);
            }else { return BadRequest(s); }
        }
    }
}
