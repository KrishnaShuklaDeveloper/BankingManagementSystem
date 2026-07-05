using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BankingManagementSystem.Services;
using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class BankAccountsController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ICustomerService _customerService;

        public BankAccountsController(IAccountService accountService, ICustomerService customerService)
        {
            _accountService = accountService;
            _customerService = customerService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var accounts = await _accountService.GetAllAsync();
                return View(accounts);
            }

            var customerId = int.Parse(User.FindFirstValue("CustomerId") ?? "0");
            var myAccounts = await _accountService.GetByCustomerIdAsync(customerId);
            return View(myAccounts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var account = await _accountService.GetByIdAsync(id);
            if (account == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var customerId = int.Parse(User.FindFirstValue("CustomerId") ?? "0");
                if (account.CustomerId != customerId) return Forbid();
            }

            return View(account);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var customers = await _customerService.SearchAsync(null);
            var model = new CreateAccountViewModel { Customers = customers.ToList() };
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAccountViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Customers = (await _customerService.SearchAsync(null)).ToList();
                return View(model);
            }

            var (success, error, account) = await _accountService.CreateAccountAsync(model.CustomerId, model.AccountType, model.OpeningBalance);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                model.Customers = (await _customerService.SearchAsync(null)).ToList();
                return View(model);
            }

            TempData["Success"] = $"Account {account!.AccountNumber} created successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
