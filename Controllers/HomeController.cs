using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public HomeController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var vm = await _dashboardService.GetAdminDashboardAsync();
                return View(vm);
            }

            var customerId = int.Parse(User.FindFirstValue("CustomerId") ?? "0");
            var customerVm = await _dashboardService.GetCustomerDashboardAsync(customerId);
            return View(customerVm);
        }

        public IActionResult Error() => View();
    }
}
