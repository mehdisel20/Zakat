
using Coopzakat.Model;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Repositories
{
    public interface IUserRepository
    {
        Task<string> InsertUser(User user, string password);
        Task<IdentityUser> SelectByEmail(string email);
        Task<User> getUserInfoByEmail(string email);
        //Task<User> getCurrentUser(HttpContext httpContext);
        Task<IdentityUser> SelectById(string id);
        // Task<IdentityUser> SelectByIdWithAccount(string id);
         
        // Task<User> SelectBySocialNumber(long socialNumber);
      
         Task<string> InsertAdmin(User user, string password);
         Task<User> SelectUser(LoginModel model);
         Task<List<string>> SelectUserRoles(User user);
         Task<string> GenerateConfirmationToken(User user);
         Task<string> GenerateResetToken(User user);
         Task<IdentityResult> ConfirmEmail(User user, string token);
         Task<IdentityResult> ResetPassword(User user, string token, string password);
         //Task<IEnumerable<UserItemModel>> SelectAll(int page);
         //Task<int> SelectCount();
         //Task<int> SelectProgressCount();
         //Task<IEnumerable<UserItemModel>> SelectBy(string value);
         Task<bool> EmailExists(string email);
         Task<bool> CheckPassword(User user, string password);
         Task<IdentityResult> UpdateUser(User user);
         Task<IdentityResult> DeleteUser(User user);
        Task<IEnumerable<User>> SelectBy(string value);
        Task<object> GetAllUsers(PaginationFilter filter);
        Task<int> GetApprouvedUsers();
    }
}