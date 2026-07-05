using Microsoft.EntityFrameworkCore;
using BankingManagementSystem.Data;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _dbSet.Include(u => u.Customer)
                         .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
    }
}
