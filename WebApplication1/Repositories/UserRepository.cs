
using Coopzakat.Data;
using Coopzakat.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Repositories
{
    public class UserRepository : IUserRepository
    {
        private const int PageSize = 10;

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public UserRepository(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IdentityUser> SelectById(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

       
        public async Task<User> getUserInfoByEmail(string email)
        {
            var useridentity = await _userManager.FindByEmailAsync(email);
            var id = useridentity?.Id;
               return await _context.Users.FindAsync(id);
            
        }


        public async Task<IdentityUser> SelectByEmail(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }




        public async Task<string> InsertUser(User user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "USER");
                return user.Id;
            }

            return null;
        }

        public async Task<string> InsertAdmin(User user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "ADMIN");
                await _userManager.AddToRoleAsync(user, "USER");
                return user.Id;
            }

            return null;
        }

        public async Task<IdentityUser> SelectUser(LoginModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Username);
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return user;
            }

            return null;
        }

        public async Task<bool> CheckPassword(User user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        public async Task<List<string>> SelectUserRoles(User user)
        {
            return (List<string>)await _userManager.GetRolesAsync(user);
        }

        public async Task<string> GenerateConfirmationToken(User user)
        {
            return await _userManager.GenerateEmailConfirmationTokenAsync(user);
        }

        public async Task<string> GenerateResetToken(User user)
        {
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }
        public async Task<IEnumerable<User>> SelectBy(string value)
        {
            string key = "";
            if (value.Contains('!')) { key = value.Replace('!', '/'); }
            else { key = value; }
            return await _context.Users.Where(u =>
                    !u.IsAdmin && (u.Id.Contains(key) || u.IdFiscalNiDi.Contains(key) || u.Name.Contains(key) || u.SocialNumber.Contains(key) || u.Email.Contains(key))).ToListAsync();
        }

        public async Task<IdentityResult> ConfirmEmail(User user, string token)
        {
            return await _userManager.ConfirmEmailAsync(user, token);
        }

        public async Task<IdentityResult> ResetPassword(User user, string token, string password)
        {
            return await _userManager.ResetPasswordAsync(user, token, password);
        }


        public async Task<bool> EmailExists(string email)
        {
            int count = await _userManager.Users.Where(u => u.Email == email)
                .CountAsync();
            return count > 0;
        }

        public async Task<IdentityResult> UpdateUser(User user)
        {
            return await _userManager.UpdateAsync(user);
        }

        public async Task<IdentityResult> DeleteUser(User user)
        {
            var u = await _context.Users.FindAsync(user.Id);
            if (u?.Status == Status.Progress || u?.Status == Status.Approuved || u?.Status == Status.Rejected)
            {
                u.Status = Status.Canceled;
            }
           int res =  await _context.SaveChangesAsync();
            //return await _userManager.DeleteAsync(user);
             return await _userManager.UpdateAsync(user); 
            
        }
        public async Task<object> GetAllUsers(PaginationFilter filter)
        {
            var validFilter = new PaginationFilter(filter.PageNumber, filter.PageSize);

            var response = await _context.Users

            .Where(u => !u.IsAdmin)
            .OrderByDescending(d => d.DateCreated)
            .Skip((validFilter.PageNumber) * validFilter.PageSize)
            .Take(validFilter.PageSize).ToListAsync();

            var pagination = new PaginationResponse(validFilter.PageNumber, validFilter.PageSize,
                await _context.Users.CountAsync(),0);
            return new { response, pagination };
        }

        public async Task<int> GetApprouvedUsers()
        {
            var res = await _context.Users
                .Where(u => u.Status == Status.Approuved )
                .CountAsync();

            return res;
        }
        Task<User> IUserRepository.SelectUser(LoginModel model)
        {
       
            throw new NotImplementedException();
        }
    }
}