using AccountSoftware.Interface;
using Microsoft.AspNetCore.Mvc;

namespace AccountSoftware.Controllers
{
    public class ForecastController : Controller
    {
        private readonly ISaleService _saleService;

        public ForecastController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        public async Task<IActionResult> Index()
        {
            var sales = await _saleService.GetSalesAsync();
            ViewBag.Products = sales
                .SelectMany(s => s.SaleItems) // প্রতিটি Sale এর সব SaleItems
                .Select(si => si.Product)     // প্রতিটি SaleItem এর Product
                .Where(p => p != null)        // null বাদ
                .DistinctBy(p => p.Id);       // unique Product

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Forecast(int productId, DateTime startDate, int horizon)
        {
            try
            {
                var forecast = await _saleService.ForecastSalesAsync(productId, startDate, horizon);
                ViewBag.Forecast = forecast;
                ViewBag.StartDate = startDate;
                ViewBag.Horizon = horizon;
                ViewBag.ProductId = productId;
            }
            catch (InvalidOperationException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
            }
            ViewBag.Products = _saleService.GetSalesAsync().Result.Select(s => s.SaleItems.FirstOrDefault()?.Product).Where(p => p != null).DistinctBy(p => p.Id);
            return View("Index");
        }
    }
}
