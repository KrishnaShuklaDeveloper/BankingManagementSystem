using BankingManagementSystem.Models;
using BankingManagementSystem.Repositories;
using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Task<IEnumerable<Customer>> SearchAsync(string? term) => _customerRepository.SearchAsync(term);

        public Task<Customer?> GetByIdAsync(int id) => _customerRepository.GetByIdAsync(id);

        public Task<Customer?> GetWithAccountsAsync(int id) => _customerRepository.GetWithAccountsAsync(id);

        public async Task<(bool Success, string? Error)> CreateAsync(CustomerFormViewModel model)
        {
            if (await _customerRepository.EmailExistsAsync(model.Email))
                return (false, "A customer with this email already exists.");

            var customer = new Customer
            {
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(CustomerFormViewModel model)
        {
            var customer = await _customerRepository.GetByIdAsync(model.Id);
            if (customer == null) return (false, "Customer not found.");

            if (await _customerRepository.EmailExistsAsync(model.Email, model.Id))
                return (false, "A customer with this email already exists.");

            customer.FullName = model.FullName;
            customer.Email = model.Email;
            customer.Phone = model.Phone;
            customer.Address = model.Address;

            _customerRepository.Update(customer);
            await _customerRepository.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetWithAccountsAsync(id);
            if (customer == null) return (false, "Customer not found.");

            if (customer.Accounts.Any(a => a.Balance > 0))
                return (false, "Cannot delete a customer with a positive account balance. Please close or empty the accounts first.");

            _customerRepository.Remove(customer);
            await _customerRepository.SaveChangesAsync();
            return (true, null);
        }
    }
}
