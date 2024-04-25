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

        //*************************************  Donation : **********************************************
        public async Task<Donation> GetDonationById(int id)
        {
            return await _context.Donations.FindAsync(id);
        }

        /* public  async Task<string> DeleteDonation(int[] ids)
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
        */


        public async Task<bool> DeleteDonations(int[] ids)
        {
            int s = 0;
            foreach (int i in ids)
            {
                var d = await _context.Donations.FindAsync(i);
                d.isArchived = true;
                if (d?.Status == Status.Progress || d?.Status == Status.Approuved || d?.Status == Status.Rejected)
                {
                    d.Status = Status.Canceled;
                    int x = await _context.SaveChangesAsync();
                    s += x;
                }
            }
            if (s != 0) { return true; } else return false;
        }


        /*public async Task<string> DeleteAndArchiveDonation(int donationId)
        {
            var donationToDelete = await _context.Donations.FindAsync(donationId);
            if (donationToDelete != null)
            {
                donationToDelete.isArchived = true;
                donationToDelete.Status = Status.Canceled;
                _context.Donations.Update(donationToDelete);
                await _context.SaveChangesAsync();
                // Create new  instance ArchiveDonation
                var archiveDonation = new ArchiveDonations
                {
                    dateArchive = DateTime.Now,
                    DonationId = donationId,
                    donation = donationToDelete
                };

                // Add archive  donation to table archives
                _context.ArchiveDonations.Add(archiveDonation);
                //_context.Donations.Update(donationToDelete);
                await _context.SaveChangesAsync();
                return "Success";
            }
            return "Failed";
        }
        */



        public async Task<object> GetAllArchivedDonations()
        {
            var response =  await _context.ArchiveDonations
                .Include(d => d.donation)
                .Include (d => d.donation.userInfo)
                .Include (d => d.donation.user)
                .ToListAsync();
            //var don = await _context.Donations.Where(Donation => Donation.isArchived == true).ToListAsync();
            return new { response };
        }



        public async Task<object> GetDonationsByUserId([FromQuery] PaginationFilter filter)
        {
            var uid = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);
            var response = await _context.Donations
                  .Include(d => d.userInfo)
             .Include(d => d.user)
         .Where(d => d.UserId == uid).OrderByDescending(d => d.dateTransaction)
             .Skip((validFilter.PageNumber) * validFilter.PageSize)
             .Take(validFilter.PageSize)
         .ToListAsync();
            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
               await _context.Donations.CountAsync(), 0);


            return new { response, pagination };

        }

        public async Task<object> GetAllDonations(PaginationFilter filter)
        {
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);

            var response = await _context.Donations
            .Include(d => d.userInfo)
            .Include(d => d.user)
            .OrderByDescending(d => d.dateTransaction)
            .Skip((validFilter.PageNumber) * validFilter.PageSize)
            .Take(validFilter.PageSize).ToListAsync();
            var totaldono = _context.Donations.Where(donation => donation.Status == Status.Approuved)
                .Sum(donation => donation.Amount);
            var totalproject = _context.Projects.Sum(project => project.Balance);
            var total = totaldono - totalproject;
            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
                await _context.Donations.CountAsync(), total);

            return new { response, pagination };
        }

        public async Task<String> InsertDonation(DonationPost donation)
        {
            UserInfo userInfo = new()
            {
                Address = donation.Address,
                SocialNumber = donation.SocialNumber,
                Country = donation.Country,
                DataofBirth = donation.DataofBirth,
                IdFiscalNiDi = donation.IdFiscalNiDi,
                Email = donation.Email,
                Entity = donation.Entity,
                FirstName = donation.FirstName,
                IdFiscal = donation.IdFiscal,
                LastName = donation.LastName,
                Locality = donation.Locality,
                Phone = donation.Phone
            };

            Donation d = new()
            {
                dateTransaction = donation.transaction.dateTransaction,
                Amount = donation.transaction.Amount,
              //  ProjectInfo = donation.ProjectInfo,
                DonationInfo = "s",
                userInfo = userInfo,
                //ReceiverAccount = donation.transaction.ReceiverBankAccountNumber,
                //SenderAccount = donation.transaction.SenderBankAccountNumber,
               // title = donation.transaction.title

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
            }
            catch (Exception e) { return null; }
        }


        public async Task<IEnumerable<object>> SelectBy(string value)
        {
            string key = "";
            if (value.Contains('!')) { key = value.Replace('!', '/'); }
            else { key = value; }
            return await _context.Donations.Where(u =>
                       u.ProjectInfo.Contains(key) || u.userInfo.FirstName.Contains(key)).ToListAsync();
            //u.ReceiverAccount.Contains(key) || u.SenderAccount.Contains(key) ||
        }


        public async Task<string> UpdateDonation(DonationModel donation)
        {
            Donation d = new()
            {
                Status = donation.Status,
                DonationInfo = donation.DonationInfo,
                dateTransaction = donation.dateDonation,
                Amount = donation.Amount,
                //title = donation.title
            };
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
                var d = await _context.Donations.FindAsync(i);

                if (d?.Status == Status.Progress)
                {
                    d.Status = Status.Approuved;
                    int x = await _context.SaveChangesAsync();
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

        /* public async Task<IEnumerable<Donation>> GetDonationsByDate(DateTime startDate, DateTime endDate)
         {
             var donations = await _context.Donations
                 .Where(d => d.dateTransaction >= startDate && d.dateTransaction <= endDate ).ToListAsync();
             return donations;   
         }*/

        public async Task<object> getNumberOfDonationsByMonth()
        {
            var result = await _context.Donations
                .GroupBy(d => d.dateTransaction.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Number = g.Count()
                }).ToListAsync();
            return result;
        }

        public async Task<object> getNumberOfDonationsByYear()
        {
            var result = await _context.Donations
                .GroupBy(d => d.dateTransaction.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Number = g.Count()
                }).ToListAsync();
            return result;
        }
        








        //*************************************  Projets : **********************************************

        public async Task<string> DeleteProjects(int id)
        {  
            var entityToDelete = await _context.Projects.FindAsync(id);
            if (entityToDelete != null)
            {
                _context.Projects.Remove(entityToDelete);
                await _context.SaveChangesAsync();
            return "Success";
            }
            else return "Failed";
            
        }

        
        public async Task<object> GetProjects()
        {
            var response = await _context.Projects.ToListAsync();
            return response;
        }

        
        public async Task<String> InsertProjects(ProjectPost projectPost)
        {
            Project p = new()
            {
                Name = projectPost.Name,
                Amount=projectPost.Amount,
                Balance= projectPost.Balance,
                Description=projectPost.Description,
            };
            try
            {
                _context.Projects.Add(p);
                await _context.SaveChangesAsync();
                return "Success";
            }
            catch (Exception e) { return null; }

        }
        
  

        public async Task<string> UpdateProjects(UpdateProjectModel updateProjectModel)
        {
            var totaldono = _context.Donations
                .Where(donation => donation.Status==Status.Approuved)
                .Sum(donation => donation.Amount);
            var totalproject=_context.Projects.Sum(project => project.Balance);
            var total = totaldono - totalproject;
            if (updateProjectModel.Balance <= total )
            {
                Project p = _context.Projects.FirstOrDefault(p => p.Id == updateProjectModel.Id);
                p.Balance = updateProjectModel.Balance;
                _context.Projects.Update(p);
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
            else { return "NotAllowed"; }
        }

       
    }
}
