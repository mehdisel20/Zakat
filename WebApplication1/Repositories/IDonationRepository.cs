using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WebApplication1.Data;

namespace Coopzakat.Repositories
{
    public interface IDonationRepository
    {
        Task<String> InsertDonation(DonationPost donation);
        Task<String> UpdateDonation(DonationModel donation);
        Task<String> DeleteDonation(int[] id);
        Task<String> DeleteProjects(int id);
        Task<String> UpdateProjects(UpdateProjectModel updateProjectModel);

        Task<String> InsertProjects(ProjectPost projectPost);


        Task<bool> ValidateDonations(int[] ids);
        Task<bool> RejectDonations(int[] ids);
        Task<IEnumerable<object>> SelectBy(string value);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter paginationFilter);
        Task<object> GetProjects();


    }
}
