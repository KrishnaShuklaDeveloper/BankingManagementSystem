using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ITransactionService _transactionService;

        public ReportsController(ICustomerService customerService, ITransactionService transactionService)
        {
            _customerService = customerService;
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Customers()
        {
            var customers = await _customerService.SearchAsync(null);
            return View(customers);
        }

        public async Task<IActionResult> Transactions()
        {
            var transactions = await _transactionService.GetAllAsync();
            return View(transactions);
        }
    }
}
