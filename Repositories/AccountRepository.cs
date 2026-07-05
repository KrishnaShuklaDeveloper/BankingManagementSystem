using Microsoft.EntityFrameworkCore;
using BankingManagementSystem.Data;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public class AccountRepository : Repository<Account>, IAccountRepository
    {
        public AccountRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Account?> GetByAccountNumberAsync(string accountNumber) =>
            await _dbSet.Include(a => a.Customer).FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

        public async Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId) =>
            await _dbSet.Where(a => a.CustomerId == customerId).ToListAsync();

        public async Task<IEnumerable<Account>> GetAllWithCustomerAsync() =>
            await _dbSet.Include(a => a.Customer).OrderByDescending(a => a.CreatedAt).ToListAsync();

        public async Task<Account?> GetByIdWithCustomerAsync(int id) =>
            await _dbSet.Include(a => a.Customer).FirstOrDefaultAsync(a => a.Id == id);

        public async Task<bool> AccountNumberExistsAsync(string accountNumber) =>
            await _dbSet.AnyAsync(a => a.AccountNumber == accountNumber);
    }
}
