using AccountSoftware.Data;
using AccountSoftware.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountSoftware.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var model = new DashboardViewModel
            {
                TodaysSales = _context.Sales
                    .Where(s => s.SaleDate.Date == today)
                    .Sum(s => s.TotalAmount - s.Discount),
                TotalProfit = _context.Sales
                    .Where(s => s.SaleDate.Date == today)
                    .SelectMany(s => s.SaleItems)
                    .Sum(i => (i.UnitPrice - i.BuyingPrice) * i.Quantity),
                LowStockProducts = _context.Products
                    .Where(p => p.QuantityInStock <= p.MinimumStockLevel && p.IsActive)
                    .ToList()
            };
            return View(model);
        }
    }
}
