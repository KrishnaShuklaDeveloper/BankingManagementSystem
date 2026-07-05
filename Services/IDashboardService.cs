using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetAdminDashboardAsync();
        Task<DashboardViewModel> GetCustomerDashboardAsync(int customerId);
    }
}
