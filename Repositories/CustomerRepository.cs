using Microsoft.EntityFrameworkCore;
using BankingManagementSystem.Data;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Customer>> SearchAsync(string? term)
        {
            var query = _dbSet.Include(c => c.Accounts).AsQueryable();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var t = term.Trim().ToLower();
                query = query.Where(c =>
                    c.FullName.ToLower().Contains(t) ||
                    c.Email.ToLower().Contains(t) ||
                    c.Phone.Contains(t));
            }

            return await query.OrderBy(c => c.FullName).ToListAsync();
        }

        public async Task<Customer?> GetWithAccountsAsync(int id) =>
            await _dbSet.Include(c => c.Accounts).FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null) =>
            await _dbSet.AnyAsync(c => c.Email == email && (excludeId == null || c.Id != excludeId));
    }
}
