using ATM_Core_WebAPI_Backend.Models;
namespace ATM_Core_WebAPI_Backend.Repository
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction tx);
        Task<IEnumerable<Transaction>> GetLastTransactionsAsync(int accountId, int count);
        Task SaveChangesAsync();
    }
}
