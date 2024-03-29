using Coopzakat.Model;
using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IUserService
    {
         Task<Response> UpdateUser(User user);
        Task<Response> Validate(UserPostModel userPostModel);
        // Task<Response> GetCurrentUser(User user);
        Task<Response> Reject(UserPostModel userPostModel);
        Task<Response> Delete(UserPostModel userPostModel);
        Task<Response> DeleteImage(string userId);

        Task<Response> ChangeInfo(UserInfoModel model);
        Task<Response> ChangeEmail(EmailUpdateModel model);
        Task<IEnumerable<User>> FindBy(string value);
        Task<Response> ChangePassword(PasswordUpdateModel model);
        Task<object> GetAllUsers(PaginationFilter filter);
        Task<int> GetApprouvedUsers();
    }
}
