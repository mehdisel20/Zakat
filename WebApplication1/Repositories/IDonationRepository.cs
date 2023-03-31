using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Coopzakat.Repositories
{
    public interface IDonationRepository
    {
        Task<String> InsertDonation(DonationModel donation);
        Task<String> UpdateDonation(DonationModel donation);
        Task<String> DeleteDonation(int[] id);
        Task<bool> ValidateDonations(int[] ids);
        Task<bool> RejectDonations(int[] ids);
        Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter);
        Task<object> GetAllDonations(PaginationFilter paginationFilter);
      
    }
}
