using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BankingManagementSystem.Models;
using BankingManagementSystem.Services;
using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly IAccountService _accountService;

        public TransactionsController(ITransactionService transactionService, IAccountService accountService)
        {
            _transactionService = transactionService;
            _accountService = accountService;
        }

        private async Task<List<Account>> GetSelectableAccountsAsync()
        {
            if (User.IsInRole("Admin"))
                return (await _accountService.GetAllAsync()).ToList();

            var customerId = int.Parse(User.FindFirstValue("CustomerId") ?? "0");
            return (await _accountService.GetByCustomerIdAsync(customerId)).ToList();
        }

        public async Task<IActionResult> History(int? accountId)
        {
            if (accountId.HasValue)
            {
                var account = await _accountService.GetByIdAsync(accountId.Value);
                if (account == null) return NotFound();

                if (!User.IsInRole("Admin"))
                {
                    var customerId = int.Parse(User.FindFirstValue("CustomerId") ?? "0");
                    if (account.CustomerId != customerId) return Forbid();
                }

                ViewBag.Account = account;
                var transactions = await _transactionService.GetByAccountIdAsync(accountId.Value);
                return View(transactions);
            }

            if (User.IsInRole("Admin"))
            {
                var all = await _transactionService.GetAllAsync();
                return View(all);
            }

            return RedirectToAction("Index", "BankAccounts");
        }

        public async Task<IActionResult> Deposit()
        {
            var model = new DepositWithdrawViewModel { Accounts = await GetSelectableAccountsAsync() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(DepositWithdrawViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            var (success, error) = await _transactionService.DepositAsync(model.AccountId, model.Amount, model.Description);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            TempData["Success"] = "Deposit completed successfully.";
            return RedirectToAction("Index", "BankAccounts");
        }

        public async Task<IActionResult> Withdraw()
        {
            var model = new DepositWithdrawViewModel { Accounts = await GetSelectableAccountsAsync() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(DepositWithdrawViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            var (success, error) = await _transactionService.WithdrawAsync(model.AccountId, model.Amount, model.Description);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            TempData["Success"] = "Withdrawal completed successfully.";
            return RedirectToAction("Index", "BankAccounts");
        }

        public async Task<IActionResult> Transfer()
        {
            var model = new TransferViewModel { Accounts = await GetSelectableAccountsAsync() };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Transfer(TransferViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            var (success, error) = await _transactionService.TransferAsync(model.FromAccountId, model.ToAccountId, model.Amount, model.Description);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                model.Accounts = await GetSelectableAccountsAsync();
                return View(model);
            }

            TempData["Success"] = "Transfer completed successfully.";
            return RedirectToAction("Index", "BankAccounts");
        }
    }
}
