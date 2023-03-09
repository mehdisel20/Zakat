using Coopzakat.Data;

namespace Coopzakat.Services
{
    public interface IBankAccountService
    {
        Task<BankAccount> GetBankAccount(string userId);
    }
}
