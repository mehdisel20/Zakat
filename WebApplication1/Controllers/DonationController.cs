using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using WebApplication1.Model;

namespace Coopzakat.Controllers
{
    [Route("[controller]")]
    [ApiController]
    
    public class DonationController : ControllerBase
    {
       

        public DonationController()
        {
      
        }

        [HttpPost]
        [Route("add-transcation")]
        public async Task<ActionResult<Transaction>> AddTransaction( TransactionModel transaction)
        {
            HttpClient httpClient = new HttpClient();
            String t = transaction.Token;
            // Serialize the transactionModel to JSON
           
            var json = JsonSerializer.Serialize(transaction);

            // Create a new HttpRequestMessage
            var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:44349/Transactions")
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };

            // Add the JWT Bearer token to the request headers
             //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJzYWRzYWZmZHMiLCJqdGkiOiI3YmQyMzE5NS00Y2U1LTQzYjAtYTNmYy1iNzhmODU2Y2U3YWYiLCJlbWFpbCI6Im91c3NhbWFAa3NqYWhkLmNvbSIsIkNpZiI6ImMyYTAwOWY1LWUwNjgtNGU5Zi1hZGRhLTc1ZDg1NTY3MTlkNiIsInJvbGVzIjpbIkFETUlOIiwiVVNFUiJdLCJleHAiOjE2NzgyMDc2MjQsImlzcyI6ImNvb3BoYWxhbCIsImF1ZCI6Ikljb29waGFsYWwifQ.PCnV9VTGwh6RDoiiov9GU4Bf17vYa2-lzivMCSsD6Do");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",t );

            // Send the request to the API endpoint
            var response = await httpClient.SendAsync(request);

            // Deserialize the response content to a TransactionActionResult
            

            // Return the TransactionActionResult to the client
            
            return Ok(response);
        }
    }
}
