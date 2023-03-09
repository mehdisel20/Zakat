using WebApplication1.Data;
using WebApplication1.Model;

namespace Coopzakat.Services
{
    public interface IUserService
    {
        // Task<Response> UpdateUser(User user);
        Task<Response> Validate(List<string> users);

    }
}
