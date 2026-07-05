using Microsoft.EntityFrameworkCore;
using BankingManagementSystem.Data;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId) =>
            await _dbSet.Include(t => t.Account)
                         .Where(t => t.AccountId == accountId)
                         .OrderByDescending(t => t.TransactionDate)
                         .ToListAsync();

        public async Task<IEnumerable<Transaction>> GetRecentAsync(int count) =>
            await _dbSet.Include(t => t.Account)
                         .ThenInclude(a => a!.Customer)
                         .OrderByDescending(t => t.TransactionDate)
                         .Take(count)
                         .ToListAsync();

        public async Task<IEnumerable<Transaction>> GetAllWithAccountAsync() =>
            await _dbSet.Include(t => t.Account)
                         .ThenInclude(a => a!.Customer)
                         .OrderByDescending(t => t.TransactionDate)
                         .ToListAsync();
    }
}
