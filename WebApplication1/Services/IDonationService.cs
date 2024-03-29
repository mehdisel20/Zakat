using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IDonationService
    {
        // ************** Donation ********************
        Task<Response> UpdateDonation(DonationModel donation);
        Task<Response> AddDonation(DonationPost donation);
        Task<object> GetAllArchivedDonations();
        Task<IEnumerable<object>> FindBy(string value);
        Task<Response> ValidateDonations(int[] id);
        Task<Response> RejectDonations(int[] id);
        Task<Response> DeleteDonations(int[] id);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter filter);
        //Task<IEnumerable<Donation>> GetDonationsByDate(DateTime startDate, DateTime endDate);

        Task<object> getNumberOfDonationsByMonth();
        Task<object> getNumberOfDonationsByYear();


        // ******************* Projets ******************************
        Task<Response> UpdateProjects(UpdateProjectModel updateProjectModel);
        Task<object> GetProjects();
        Task<Response> AddProjects(ProjectPost projectPost);
        Task<Response> DeleteProjects(int projectid);




    }
}
