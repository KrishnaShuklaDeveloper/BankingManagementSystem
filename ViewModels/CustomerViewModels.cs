using System.ComponentModel.DataAnnotations;

namespace BankingManagementSystem.ViewModels
{
    public class CustomerFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(100), Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, Phone, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Address { get; set; } = string.Empty;
    }
}
