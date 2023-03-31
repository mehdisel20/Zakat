using Coopzakat.Model;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IUserService
    {
         Task<Response> UpdateUser(User user);
        Task<Response> Validate(List<string> users);
        // Task<Response> GetCurrentUser(User user);
        Task<Response> Reject(List<string> users);
        Task<Response> Delete(List<string> users);
        Task<Response> ChangeInfo(UserInfoModel model);
        Task<Response> ChangeEmail(EmailUpdateModel model);
        Task<Response> ChangePassword(PasswordUpdateModel model);
        Task<object> GetAllUsers(PaginationFilter filter);
    }
}
