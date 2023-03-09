using Coopzakat.Data;

namespace Coopzakat.Repositories
{
    public interface IBankAccountRepository
    {
        Task<string> InsertBankAccount(BankAccount account);
        Task<IEnumerable<BankAccount>> SelectByUser(string userId);
        Task<bool> HasActivated(string userId);
        Task Delete(BankAccount account);
    }
}
