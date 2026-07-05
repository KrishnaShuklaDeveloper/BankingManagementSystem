using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
        Task<IEnumerable<Transaction>> GetRecentAsync(int count);
        Task<IEnumerable<Transaction>> GetAllWithAccountAsync();
    }
}
