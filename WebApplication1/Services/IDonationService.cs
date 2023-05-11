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
        Task<Response> DeleteDonation(int[] id, string token);
        Task<IEnumerable<object>> FindBy(string value);
        Task<Response> ValidateDonations(int[] id, string token);
        Task<Response> RejectDonations(int[] id, string token);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter filter);

    }
}
