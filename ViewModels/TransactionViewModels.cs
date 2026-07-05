using System.ComponentModel.DataAnnotations;
using BankingManagementSystem.Models;

namespace BankingManagementSystem.ViewModels
{
    public class DepositWithdrawViewModel
    {
        [Required, Display(Name = "Account")]
        public int AccountId { get; set; }

        public List<Account> Accounts { get; set; } = new();

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }
    }

    public class TransferViewModel
    {
        [Required, Display(Name = "From Account")]
        public int FromAccountId { get; set; }

        [Required, Display(Name = "To Account")]
        public int ToAccountId { get; set; }

        public List<Account> Accounts { get; set; } = new();

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
