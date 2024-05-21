using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading.Tasks;
using WebApplication1.Data;

namespace Coopzakat.Repositories
{
    public interface IDonationRepository
    {
        //********************Donations : *******************
        Task<String> InsertDonation(DonationPost donation);
        Task<String> UpdateDonation(DonationModel donation);
        //Task<bool> ValidateDonations(int[] ids);
        Task<bool> RejectDonations(int[] ids);
        Task<bool> DeleteDonations(int[] ids);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter paginationFilter);
        Task<Donation> GetDonationById(int id);
        Task<IEnumerable<object>> SelectBy(string value);
        Task<object> GetBalanceByMonth(DateTime startDate, DateTime endDate);
        Task<object> GetNumberOfDonationsByMonth(DateTime startDate, DateTime endDate);
        Task<object> getNumberOfDonationsByYear();
        Task<object> getSoldeByMonth(DateTime startDate, DateTime endDate);
        Task<object> GetAllArchivedDonations();
        Task<object> GetBalanceByYear();

        //********************Projets : *********************
        Task<String> DeleteProjects(int id);
        Task<String> UpdateProjects(UpdateProjectModel updateProjectModel);
        Task<String> InsertProjects(ProjectPost projectPost);
        Task<object> GetProjects();
        Task<object> GetAllProjects(PaginationFilter filter);




    }
}
