using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}
