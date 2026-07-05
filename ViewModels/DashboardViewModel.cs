using BankingManagementSystem.Models;

namespace BankingManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalAccounts { get; set; }
        public decimal TotalBalance { get; set; }
        public List<Transaction> RecentTransactions { get; set; } = new();

        // Customer-specific view
        public bool IsCustomerView { get; set; }
        public List<Account> MyAccounts { get; set; } = new();
    }
}
