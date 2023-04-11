using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto;

namespace Coopzakat.Repositories
{
    public class DonationRepository:IDonationRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;

        public DonationRepository(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor,IUserRepository userRepository)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
        }

        public  async Task<string> DeleteDonation(int[] ids)
        {
            foreach (int id in ids)
            {
                var entityToDelete = await _context.Donations.FindAsync(id);
                if (entityToDelete != null)
                {
                    _context.Donations.Remove(entityToDelete);
                    await _context.SaveChangesAsync();
                   
                }
                else return "Failed";
            } return "Success";
        }

        public async Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter)
        {
            var uid = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);
           var response=  await _context.Donations
        .Where(d => d.UserId == uid).OrderByDescending(d => d.dateTransaction)
            .Skip((validFilter.PageNumber) * validFilter.PageSize)
            .Take(validFilter.PageSize)
        .ToListAsync();
            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
               await _context.Donations.CountAsync());


            return new { response, pagination };

        }
        public async Task<object> GetAllDonations(PaginationFilter filter)
        {
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);

            var response = await _context.Donations
            
            
            .OrderByDescending(d => d.dateTransaction)
            .Skip((validFilter.PageNumber ) * validFilter.PageSize)
            .Take(validFilter.PageSize).ToListAsync();

            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
                await _context.Donations.CountAsync());


            return new { response, pagination };
        }

        public async Task<String> InsertDonation(DonationModel donation)
        {
            Donation d = new()
            {  Id=donation.id,
                Status = donation.Status,
                DonationInfo = donation.DonationInfo,
                dateTransaction = donation.dateDonation,
                Amount = donation.Amount,
                ProjectInfo=donation.ProjectInfo

               
            };
            var uid = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (uid != null)
            {
               
                var userObj = await _userRepository.SelectById(uid);
                d.user = (User?)userObj;
            }
            try
            {
                _context.Donations.Add(d);
                await _context.SaveChangesAsync();
                return "Success";
            }catch(Exception e) { return null; }

           
           
        }


        public async Task<string> UpdateDonation(DonationModel donation)
        {
            Donation d = new()
            {
                Status = donation.Status,
                DonationInfo=donation.DonationInfo,
                dateTransaction=donation.dateDonation,
                Amount=donation.Amount };
            _context.Donations.Update(d);
            int result = await _context.SaveChangesAsync();

            if (result > 0)
            {
                return "Success";
            }
            else
            {
                return "Failed";
            }
        }

        public async Task<bool> ValidateDonations(int[] ids)
        {
            int s = 0;
            foreach (int i in ids)
            {
             var d= await  _context.Donations.FindAsync(i);
               
                if (d?.Status == Status.Progress)
                {
                    d.Status = Status.Approuved;
                 int x=  await  _context.SaveChangesAsync();
                    s += x;
                }
                

            }
            if (s != 0) { return true; } else return false;
        }

        public async Task<bool> RejectDonations(int[] ids)
        {
            int s = 0;
            foreach (int i in ids)
            {
                var d = await _context.Donations.FindAsync(i);
                if (d?.Status == Status.Progress)
                {
                    d.Status = Status.Rejected;
                    int x = await _context.SaveChangesAsync();
                    s += x;
                }


            }
            if (s != 0) { return true; } else return false;
        }
    }
}
