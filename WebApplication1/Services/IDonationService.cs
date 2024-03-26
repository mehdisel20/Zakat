using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IDonationService
    {
        Task<Response> UpdateDonation(DonationModel donation);
        Task<Response> AddDonation(DonationPost donation);
        // Task<Response> DeleteDonation(int id);

        //Task<Response> ArchiveDonation(int  donationId);

       // Task<Response> DeleteAndArchiveDonation(int donationId);
        Task<object> GetAllArchivedDonations();

        Task<IEnumerable<object>> FindBy(string value);
        Task<Response> ValidateDonations(int[] id);
        Task<Response> UpdateProjects(UpdateProjectModel updateProjectModel);
        Task<Response> RejectDonations(int[] id);
        Task<Response> DeleteDonations(int[] id);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter filter);
        Task<object> GetProjects();
        Task<Response> AddProjects(ProjectPost projectPost);
        Task<Response> DeleteProjects(int projectid);




    }
}
