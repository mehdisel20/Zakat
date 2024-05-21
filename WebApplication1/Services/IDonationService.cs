using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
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

        Task<object> GetNumberOfDonationsByMonth(DateTime startDate, DateTime endDate);
        Task<object> getNumberOfDonationsByYear();

        Task<object> getSoldeByMonth(DateTime startDate, DateTime endDate);
        Task<object> GetBalanceByMonth(DateTime startDate, DateTime endDate);
        Task<object> GetBalanceByYear();

        // ******************* Projets ******************************
        Task<Response> UpdateProjects(UpdateProjectModel updateProjectModel);
        Task<object> GetProjects();
        Task<Response> AddProjects(ProjectPost projectPost);
        Task<object> GetAllProjects(PaginationFilter filter);
        Task<Response> DeleteProjects(int projectid);




    }
}
