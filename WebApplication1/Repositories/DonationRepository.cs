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

        public async Task<object> GetAllArchivedDonations()
        {
            var response = await _context.Donations.Where(Donation => Donation.isArchived == true).ToListAsync();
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


        public async Task<object> getSoldeByMonth(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Liste pour stocker les soldes par mois
                var soldeByMonth = new List<object>();

                // Calcul du solde initial au début de la période
                var initialSolde = await GetInitialBalance(startDate);

                // Parcours de chaque mois entre startDate et endDate
                for (var date = startDate; date <= endDate; date = date.AddMonths(1))
                {
                    // Calcul de la somme totale des donations pour le mois actuel
                    var donationsForMonth = await _context.Donations
                        .Where(d => d.dateTransaction.Year == date.Year && d.dateTransaction.Month == date.Month)
                        .SumAsync(d => d.Amount);


                    // Calcul du solde pour ce mois en ajoutant les nouvelles donations et en soustrayant les dépenses
                    initialSolde += donationsForMonth;

                    // Ajout du solde pour ce mois à la liste balanceByMonth
                    soldeByMonth.Add(new
                    {
                        Month = date.Month,
                       // Year = date.Year,
                        solde = initialSolde
                    });
                }

                return soldeByMonth;
            }
            catch (Exception ex)
            {
                // Gérer l'exception selon votre logique
                throw new Exception("Une erreur s'est produite lors du calcul du solde par mois.", ex);
            }
        }



        //********************************  range date ********************************************* 
        public async Task<object> GetNumberOfDonationsByMonth(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Récupérer le nombre de donations par mois dans la plage de dates spécifiée
                var result = await _context.Donations
                    .Where(d => d.dateTransaction >= startDate && d.dateTransaction <= endDate)
                    .GroupBy(d => new { d.dateTransaction.Year, d.dateTransaction.Month })
                    .Select(g => new
                    {
                        Month = g.Key.Month,
                        //Year = g.Key.Year,
                        Number = g.Count()
                    }).ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                // Gérer l'exception selon votre logique
                throw new Exception("Une erreur s'est produite lors de la récupération du nombre de donations par mois dans la plage de dates spécifiée.", ex);
            }
        }



        //*************************************************************************

       

       

       

        public async Task<object> GetBalanceByMonth(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Liste pour stocker les soldes par mois
                var balanceByMonth = new List<object>();

                // Calcul du solde initial au début de la période
                var initialBalance = await GetInitialBalance(startDate);

                // Parcours de chaque mois entre startDate et endDate
                for (var date = startDate; date <= endDate; date = date.AddMonths(1))
                {
                    // Calcul de la somme totale des donations pour le mois actuel
                    var donationsForMonth = await _context.Donations
                        .Where(d => d.dateTransaction.Year == date.Year && d.dateTransaction.Month == date.Month)
                        .SumAsync(d => d.Amount);

                    // Calcul de la somme totale des dépenses de projet pour le mois actuel
                    var expensesForMonth = await _context.Projects
                        .Where(p => p.DateUpdateBalance.Year == date.Year && p.DateUpdateBalance.Month == date.Month)
                        .SumAsync(p => p.Balance);

                    // Calcul du solde pour ce mois en ajoutant les nouvelles donations et en soustrayant les dépenses
                    initialBalance += donationsForMonth - expensesForMonth;

                    // Ajout du solde pour ce mois à la liste balanceByMonth
                    balanceByMonth.Add(new
                    {
                        Month = date.Month,
                        Year = date.Year,
                        Balance = initialBalance
                    });
                }

                return balanceByMonth;
            }
            catch (Exception ex)
            {
                // Gérer l'exception selon votre logique
                throw new Exception("Une erreur s'est produite lors du calcul du solde par mois.", ex);
            }
        }

        public async Task<object> GetBalanceByYear()
        {
            try
            {
                // Liste pour stocker les soldes par année
                var balanceByYear = new List<object>();

                // Récupérer la première année de donation dans la base de données
                var minYear = await _context.Donations.MinAsync(d => d.dateTransaction.Year);

                // Récupérer la dernière année de donation dans la base de données
                var maxYear = await _context.Donations.MaxAsync(d => d.dateTransaction.Year);

                // Parcours de chaque année entre minYear et maxYear
                for (int year = minYear; year <= maxYear; year++)
                {
                    // Calcul du solde initial pour cette année
                    var initialBalance = await GetInitialBalance(new DateTime(year, 1, 1));

                    // Calcul de la somme totale des donations pour cette année
                    var donationsForYear = await _context.Donations
                        .Where(d => d.dateTransaction.Year == year)
                        .SumAsync(d => d.Amount);

                    // Calcul de la somme totale des dépenses de projet pour cette année
                    var expensesForYear = await _context.Projects
                        .Where(p => p.DateUpdateBalance.Year == year)
                        .SumAsync(p => p.Balance);

                    // Ajout des donations et soustraction des dépenses pour obtenir le solde final pour cette année
                    var balance = initialBalance + donationsForYear - expensesForYear;

                    // Ajout du solde pour cette année à la liste balanceByYear
                    balanceByYear.Add(new
                    {
                        Year = year,
                        Balance = balance
                    });
                }

                return balanceByYear;
            }
            catch (Exception ex)
            {
                // Gérer l'exception selon votre logique
                throw new Exception("Une erreur s'est produite lors du calcul du solde par année.", ex);
            }
        }


        private async Task<double> GetInitialBalance(DateTime startDate)
        { 
            // Calcul du solde initial au début de la période
            var donationsUntilDate = await _context.Donations
                .Where(d => d.dateTransaction < startDate)
                .SumAsync(d => d.Amount);

            var expensesUntilDate = await _context.Projects
                .Where(p => p.DateUpdateBalance < startDate)
                .SumAsync(p => p.Balance);

            return donationsUntilDate - expensesUntilDate;
        }

       

        //*************************************  Projets : **********************************************

        public async Task<string> DeleteProjects(int id)
        {  
            var entityToDelete = await _context.Projects.FindAsync(id);
            if (entityToDelete != null)
            {
                //entityToDelete.isArchived = true;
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

        public async Task<object> GetAllProjects(PaginationFilter filter)
        {
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);

            var response = await _context.Projects
            .OrderByDescending(d => d.DateCreation)
            .Skip((validFilter.PageNumber) * validFilter.PageSize)
            .Take(validFilter.PageSize).ToListAsync();

            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
                await _context.Projects.CountAsync(), 0);
            return new { response, pagination };
        }

        public async Task<String> InsertProjects(ProjectPost projectPost)
        {
            var totalDonations = await CalculateTotalDonations();

            Project p = new()
            {
                Name = projectPost.Name,
                Amount=projectPost.Amount,
                Balance= projectPost.Balance,
                Description=projectPost.Description,
                DateCreation = projectPost.DateCreation,
                DateUpdateBalance = projectPost.DateCreation
            };
            try
            {
                if (p.Amount < p.Balance)
                {
                    return "solde plus grand que goal!";
                }
                else
                {
                    if ((totalDonations > p.Balance) || (totalDonations == p.Balance))
                    {
                        _context.Projects.Add(p);
                        await _context.SaveChangesAsync();
                        return "Success";
                    }
                    else
                    {
                        return "Solde insuffisant";
                    }
                }
                
            }
            catch (Exception e) { return null; }

        }

        public async Task<string> UpdateProjects(UpdateProjectModel updateProjectModel)
        {
            try
            {
                var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == updateProjectModel.Id);
                if (project != null)
                {
                    // Récupérer l'ancien solde du projet
                    var oldBalance = project.Balance;

                    var newBalance =   updateProjectModel.Balance;

                    // Vérifier si le nouveau solde est supérieur ou égal à l'ancien solde
                    if (newBalance >= oldBalance)
                    {
                        // Calculer le total des donations
                        var totalDonations = await CalculateTotalDonations();

                        // Vérifier si le nouveau solde est suffisant par rapport au total des donations
                        if (((newBalance-oldBalance) <totalDonations) || ((newBalance-oldBalance) == totalDonations))
                        {
                            
                            project.Balance = newBalance;
                            project.DateUpdateBalance = DateTime.Now;

                            if(project.Balance == project.Amount)
                            {
                                project.isArchived = true;
                                await _context.SaveChangesAsync();
                            }

                            await _context.SaveChangesAsync();
                            return "Success"; 
                        }
                        else
                        {
                            return "Solde insuffisant"; 
                        }
                    }
                    else
                    {
                        return "Nouvelle balance invalide";
                    }
                }
                else
                {
                    return "Projet non trouvé";
                }
            }
            catch (Exception ex)
            { 
                return "Erreur lors de la mise à jour";
            }
        }

        private async Task<double> CalculateTotalDonations()
        {
            // Total des montants des donations approuvées dans la base de données
            var totalDonations = await _context.Donations
                .Where(d => d.Status == Status.Approuved)
                .SumAsync(d => d.Amount);

            // Total des montants des projets
            var totalProjects = await _context.Projects
                .SumAsync(p => p.Balance);

            return totalDonations - totalProjects;
        }
    }
}
