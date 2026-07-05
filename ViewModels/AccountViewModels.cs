using System.ComponentModel.DataAnnotations;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.ViewModels
{
    public class CreateAccountViewModel
    {
        [Required, Display(Name = "Customer")]
        public int CustomerId { get; set; }

        public List<Customer> Customers { get; set; } = new();

        [Display(Name = "Account Type")]
        public AccountType AccountType { get; set; } = AccountType.Savings;

        [Range(0, double.MaxValue, ErrorMessage = "Opening balance cannot be negative.")]
        [Display(Name = "Opening Balance")]
        public decimal OpeningBalance { get; set; }
    }
}
