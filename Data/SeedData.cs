using BankingManagementSystem.Models;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            if (context.Users.Any()) return; // already seeded

            var admin = new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Hash("Admin@123"),
                Role = UserRole.Admin
            };

            var customer1 = new Customer
            {
                FullName = "Ravi Kumar",
                Email = "ravi.kumar@example.com",
                Phone = "9876543210",
                Address = "12 MG Road, Bengaluru, India"
            };

            var customer2 = new Customer
            {
                FullName = "Priya Sharma",
                Email = "priya.sharma@example.com",
                Phone = "9123456780",
                Address = "45 Park Street, Mumbai, India"
            };

            context.Customers.AddRange(customer1, customer2);
            context.Users.Add(admin);
            await context.SaveChangesAsync();

            var account1 = new Account
            {
                AccountNumber = GenerateSeedAccountNumber(1),
                CustomerId = customer1.Id,
                AccountType = AccountType.Savings,
                Balance = 50000m,
                Status = AccountStatus.Active
            };

            var account2 = new Account
            {
                AccountNumber = GenerateSeedAccountNumber(2),
                CustomerId = customer2.Id,
                AccountType = AccountType.Savings,
                Balance = 75000m,
                Status = AccountStatus.Active
            };

            context.Accounts.AddRange(account1, account2);
            await context.SaveChangesAsync();

            var customerUser1 = new User
            {
                Username = "ravi",
                PasswordHash = PasswordHasher.Hash("Customer@123"),
                Role = UserRole.Customer,
                CustomerId = customer1.Id
            };

            var customerUser2 = new User
            {
                Username = "priya",
                PasswordHash = PasswordHasher.Hash("Customer@123"),
                Role = UserRole.Customer,
                CustomerId = customer2.Id
            };

            context.Users.AddRange(customerUser1, customerUser2);

            context.Transactions.AddRange(
                new Transaction { AccountId = account1.Id, Type = TransactionType.Deposit, Amount = 50000m, BalanceAfter = 50000m, Description = "Initial deposit" },
                new Transaction { AccountId = account2.Id, Type = TransactionType.Deposit, Amount = 75000m, BalanceAfter = 75000m, Description = "Initial deposit" }
            );

            await context.SaveChangesAsync();
        }

        private static string GenerateSeedAccountNumber(int seed)
        {
            var suffix = (DateTime.UtcNow.Ticks + seed).ToString();
            return "AC" + suffix.Substring(suffix.Length - 10);
        }
    }
}
