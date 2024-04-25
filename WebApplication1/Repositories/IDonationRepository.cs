using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WebApplication1.Data;

namespace Coopzakat.Repositories
{
    public interface IDonationRepository
    {
        //********************Donations : *******************
        Task<String> InsertDonation(DonationPost donation);
        Task<String> UpdateDonation(DonationModel donation);
        //Task<String> DeleteDonation(int id);
        Task<bool> ValidateDonations(int[] ids);
        Task<bool> RejectDonations(int[] ids);
        Task<bool> DeleteDonations(int[] ids);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter paginationFilter);
        Task<Donation> GetDonationById(int id);
        Task<IEnumerable<object>> SelectBy(string value);
        //Task<string> ArchiveDonation(int donationId);

        // Task<string> DeleteAndArchiveDonation(int donationId);
       
        Task<object> getNumberOfDonationsByMonth();
        Task<object> getNumberOfDonationsByYear();

        Task<object> GetAllArchivedDonations();

       // Task<string> SaveArchivedDonations();

        //********************Projets : *********************
        Task<String> DeleteProjects(int id);
        Task<String> UpdateProjects(UpdateProjectModel updateProjectModel);
        Task<String> InsertProjects(ProjectPost projectPost);
        Task<object> GetProjects();

        


    }
}
