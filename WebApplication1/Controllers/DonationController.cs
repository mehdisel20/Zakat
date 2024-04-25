
using Coopzakat.Data;
using Coopzakat.Model;
using Coopzakat.Repositories;
using Coopzakat.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Globalization;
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
    //[Authorize(Roles = UserRoles.User)]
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
            var u = await _donationService.DeleteDonations(update.ids);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }


        /* [HttpDelete("{id}")]
         public async Task<IActionResult> DeleteDonation(int id)
         {

             var archiveResponse = await _donationService.ArchiveDonation(id);
             if (archiveResponse.Status == "Success")
             {
                 return Ok("archived successfuly");
             }
             else
             {
                 // Si l'archivage de la donation échoue, renvoyer un message d'erreur
                 return BadRequest("Failed to archive donation");
             }

         }*/

        /*[HttpPost]
        [Route("archived/{id}")]
        public async Task<IActionResult> DeleteAndArchiveDonation(int id )
        {
            var result = await _donationService.DeleteAndArchiveDonation(id);

            if (result.Status == "Success")
            {
                return Ok("Donation archived successfully.");
            }
            else
            {
                return NotFound("Failed to  archive donation.");
            }
        }
        */

        [HttpGet]
        [Route("archive")]
        //[Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> GetAllArchivedDonations()
        {

            var u = await _donationService.GetAllArchivedDonations();
            return Ok(u);

        }

        [HttpPost]
        [Route("updateprojects")]
        public async Task<ActionResult<Response>> UpdateProjects(UpdateProjectModel updateProjectModel)
        {

            var u = await _donationService.UpdateProjects(updateProjectModel);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }
        [HttpPost]
        [Route("validate")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<Response>> ValidateDonations([FromBody] UpdateDonationModel update)
        {

            var u = await _donationService.ValidateDonations(update.ids);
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
            var u = await _donationService.RejectDonations(update.ids);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

        }
        [HttpGet("search/{value}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<ActionResult<IEnumerable<Donation>>> GetBy(string value)
        {
            try
            {
                var donations = await _donationService.FindBy(value);
                return Ok(donations);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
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
        [Route("projects")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> GetProjects()
        {

            var u = await _donationService.GetProjects();
            return Ok(u);

        }
        [HttpPost]
        [Route("addprojects")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> AddProjects(ProjectPost project)
        {

            var u = await _donationService.AddProjects(project);
            return Ok(u);

        }
        [HttpPost]
        [Route("deleteprojects")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<ActionResult<object>> DeleteProjects(int id)
        {

            var u = await _donationService.DeleteProjects(id);
            if (u.Status == "Success")
            {
                return Ok(u);
            }
            else { return BadRequest(u); }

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
        public async Task<ActionResult<Transaction>> AddTransaction(DonationPost donationPost)
        {

            var s = await _donationService.AddDonation(donationPost);

            if (s.Status == "Success")
            {
                return Ok(s);
            }
            else { return BadRequest(s); }
        }

        /*
        [HttpGet]
        [Route("donations-by-date")]
        // [Authorize(Roles = UserRoles.Admin)] 
        public async Task<ActionResult<object>> GetDonationsByDate(DateTime date)
        {
            try
            {
                var donations = await _donationService.GetDonationsByDate(date);
                return Ok(donations);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        */
        
        
        [HttpGet]
        [Route("ByMonth")]
        public async Task<ActionResult<object>> getNumberOfDonationsByTime()
        {
            var res = await _donationService.getNumberOfDonationsByMonth();
            return Ok(res);
        }

        [HttpGet]
        [Route("ByYear")]
        public async Task<ActionResult<object>> getNumberOfDonationsByYear()
        {
            var res = await _donationService.getNumberOfDonationsByYear();
            return Ok(res);
        }








    }
}
