using WebApplication1.Model;

namespace WebApplication1.Services
{
    public interface IAuthentificationService
    {
        public Task<Response> Register(RegisterModel model);
        public Task<Response> RegisterAdmin(RegisterModel model);

        Task<string> ResetPasswordAsync(string email, string password, string token);

    }
}
