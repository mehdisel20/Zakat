using Coopzakat.Model;

namespace Coopzakat.Repositories
{
    public interface IPasswordResetTokenRepository
    {
        void SaveToken(PasswordResetToken token);
    }
}
