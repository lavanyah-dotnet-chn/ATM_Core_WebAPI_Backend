using ATM_Core_WebAPI_Backend.Models;

namespace ATM_Core_WebAPI_Backend.Repository
{
    public interface IAccountRepository
    {
        Task<Account> GetByNumberAsync(string accountNumber);
        Task<Account> GetByIdAsync(int accountId);
        Task<IEnumerable<Account>> GetAllAsync();
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
        Task SaveChangesAsync();
    }
}