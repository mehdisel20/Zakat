using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IDonationService
    {
        Task<Response> UpdateDonation(DonationModel donation);
        Task<Response> AddDonation(DonationModel donation);
        Task<Response> DeleteDonation(int[] id, string token);
        Task<Response> ValidateDonations(int[] id, string token);
        Task<Response> RejectDonations(int[] id, string token);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter filter);

    }
}
