using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AccountSoftware.Data;
using AccountSoftware.Models;
using System.Linq;
using Rotativa.AspNetCore;
using ClosedXML.Excel;
using System.Globalization;
using AccountSoftware.ViewModels;
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    // Daily Sales Report
    public IActionResult DailySales(DateTime? startDate, DateTime? endDate)
    {
        endDate ??= DateTime.Today;
        startDate ??= endDate.Value.AddDays(-30);

        var sales = _context.Sales
            .Include(s => s.SaleItems)
            .ThenInclude(si => si.Product)
            .Where(s => s.SaleDate.Date >= startDate.Value.Date &&
                        s.SaleDate.Date <= endDate.Value.Date)
            .OrderBy(s => s.SaleDate)
            .ToList();

        var reportData = sales.Select(s => new DailySalesReportItem
        {
            Date = s.SaleDate,
            InvoiceNo = s.Id,
            Customer = s.CustomerName ?? "Walk-in",
            TotalAmount = s.TotalAmount,
            Discount = s.Discount,
            Profit = s.SaleItems.Sum(si => (si.UnitPrice - si.BuyingPrice) * si.Quantity)
        }).ToList();

        ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
        ViewBag.TotalAmount = reportData.Sum(r => r.TotalAmount);
        ViewBag.TotalProfit = reportData.Sum(r => r.Profit);
        ViewBag.TotalDiscount = reportData.Sum(r => r.Discount);

        return View(reportData);
    }

    // Monthly Sales Summary
    public IActionResult MonthlySales(int? year)
    {
        year ??= DateTime.Today.Year;

        // First get the base sales data with related items
        var salesData = _context.Sales
            .Include(s => s.SaleItems)
            .Where(s => s.SaleDate.Year == year)
            .AsEnumerable(); // Switch to client evaluation after this point

        // Now perform the grouping and aggregation in memory
        var monthlyData = salesData
            .GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
            .Select(g => new MonthlySalesReportItem
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                SalesCount = g.Count(),
                TotalAmount = g.Sum(s => s.TotalAmount),
                TotalProfit = g.Sum(s => s.SaleItems.Sum(si => (si.UnitPrice - si.BuyingPrice) * si.Quantity))
            })
            .OrderBy(r => r.Year)
            .ThenBy(r => r.Month)
            .ToList();

        ViewBag.Year = year;
        ViewBag.TotalSales = monthlyData.Sum(m => m.SalesCount);
        ViewBag.GrandTotal = monthlyData.Sum(m => m.TotalAmount);
        ViewBag.TotalProfit = monthlyData.Sum(m => m.TotalProfit);

        return View(monthlyData);
    }

    // Top-Selling Products
    public IActionResult TopSellingProducts(DateTime? startDate, DateTime? endDate)
    {
        endDate ??= DateTime.Today;
        startDate ??= endDate.Value.AddDays(-30);

        // First get the filtered sale items with product information
        var saleItems = _context.SaleItems
            .Include(si => si.Product)
                .ThenInclude(p => p.Category)
            .Include(si => si.Sale)
            .Where(si => si.Sale.SaleDate.Date >= startDate.Value.Date &&
                        si.Sale.SaleDate.Date <= endDate.Value.Date)
            .Select(si => new
            {
                si.Product.Id,
                si.Product.Name,
                Category = si.Product.Category.Name,
                si.Quantity,
                si.UnitPrice,
                si.BuyingPrice
            })
            .AsEnumerable(); // Switch to client evaluation

        // Now perform the grouping and aggregation in memory
        var products = saleItems
            .GroupBy(si => new { si.Id, si.Name, si.Category })
            .Select(g => new TopSellingProductReportItem
            {
                ProductId = g.Key.Id,
                ProductName = g.Key.Name,
                Category = g.Key.Category,
                QuantitySold = g.Sum(si => si.Quantity),
                TotalRevenue = g.Sum(si => si.Quantity * si.UnitPrice),
                Profit = g.Sum(si => (si.UnitPrice - si.BuyingPrice) * si.Quantity)
            })
            .OrderByDescending(p => p.QuantitySold)
            .Take(20)
            .ToList();

        ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
        ViewBag.TotalRevenue = products.Sum(p => p.TotalRevenue);
        ViewBag.TotalProfit = products.Sum(p => p.Profit);

        return View(products);
    }

    // Low Stock Report
    public IActionResult LowStock()
    {
        var products = _context.Products
            .Include(p => p.Category)
            .Where(p => p.QuantityInStock <= p.MinimumStockLevel && p.IsActive)
            .OrderBy(p => p.QuantityInStock)
            .ToList();

        ViewBag.TotalValue = products.Sum(p => p.QuantityInStock * p.BuyingPrice);

        return View(products);
    }

    // Stock Valuation Report
    public IActionResult StockValuation()
    {
        var products = _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToList();

        ViewBag.TotalQuantity = products.Sum(p => p.QuantityInStock);
        ViewBag.TotalCostValue = products.Sum(p => p.QuantityInStock * p.BuyingPrice);
        ViewBag.TotalRetailValue = products.Sum(p => p.QuantityInStock * p.SellingPrice);

        return View(products);
    }

    // Purchase Report
    public IActionResult Purchases(DateTime? startDate, DateTime? endDate)
    {
        endDate ??= DateTime.Today;
        startDate ??= endDate.Value.AddDays(-30);

        var purchases = _context.Purchases
            .Include(p => p.Product)
            .ThenInclude(p => p.Category)
            .Where(p => p.PurchaseDate.Date >= startDate.Value.Date &&
                        p.PurchaseDate.Date <= endDate.Value.Date)
            .OrderBy(p => p.PurchaseDate)
            .ToList();

        ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
        ViewBag.TotalQuantity = purchases.Sum(p => p.Quantity);
        ViewBag.TotalAmount = purchases.Sum(p => p.Quantity * p.BuyingPrice);

        return View(purchases);
    }

    // Profit and Loss Report
    public IActionResult ProfitAndLoss(DateTime? startDate, DateTime? endDate)
    {
        endDate ??= DateTime.Today;
        startDate ??= endDate.Value.AddDays(-30);

        var sales = _context.Sales
            .Include(s => s.SaleItems)
            .Where(s => s.SaleDate.Date >= startDate.Value.Date &&
                        s.SaleDate.Date <= endDate.Value.Date)
            .ToList();

        var purchases = _context.Purchases
            .Where(p => p.PurchaseDate.Date >= startDate.Value.Date &&
                       p.PurchaseDate.Date <= endDate.Value.Date)
            .ToList();

        var salesProfit = sales.Sum(s => s.SaleItems.Sum(si => (si.UnitPrice - si.BuyingPrice) * si.Quantity));
        var purchaseCost = purchases.Sum(p => p.Quantity * p.BuyingPrice);
        var totalSales = sales.Sum(s => s.TotalAmount);
        var totalPurchases = purchaseCost;

        var model = new ProfitAndLossReport
        {
            StartDate = startDate.Value,
            EndDate = endDate.Value,
            TotalSales = totalSales,
            TotalPurchases = totalPurchases,
            GrossProfit = salesProfit,
            NetProfit = salesProfit - purchaseCost
        };

        return View(model);
    }

    //// Export to PDF
    //public IActionResult ExportToPdf(string reportType, DateTime? startDate, DateTime? endDate)
    //{
    //    return reportType switch
    //    {
    //        "DailySales" => new ViewAsPdf("DailySales",
    //            DailySales(startDate, endDate).ViewData.Model)
    //        { FileName = $"DailySales_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "MonthlySales" => new ViewAsPdf("MonthlySales",
    //            MonthlySales(startDate?.Year).ViewData.Model)
    //        { FileName = $"MonthlySales_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "TopSellingProducts" => new ViewAsPdf("TopSellingProducts",
    //            TopSellingProducts(startDate, endDate).ViewData.Model)
    //        { FileName = $"TopProducts_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "LowStock" => new ViewAsPdf("LowStock",
    //            LowStock().ViewData.Model)
    //        { FileName = $"LowStock_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "StockValuation" => new ViewAsPdf("StockValuation",
    //            StockValuation().ViewData.Model)
    //        { FileName = $"StockValuation_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "Purchases" => new ViewAsPdf("Purchases",
    //            Purchases(startDate, endDate).ViewData.Model)
    //        { FileName = $"Purchases_{DateTime.Today:yyyyMMdd}.pdf" },
    //        "ProfitAndLoss" => new ViewAsPdf("ProfitAndLoss",
    //            ProfitAndLoss(startDate, endDate).ViewData.Model)
    //        { FileName = $"ProfitLoss_{DateTime.Today:yyyyMMdd}.pdf" },
    //        _ => RedirectToAction("Index")
    //    };
    //}

    //// Export to Excel
    //public IActionResult ExportToExcel(string reportType, DateTime? startDate, DateTime? endDate)
    //{
    //    using var workbook = new XLWorkbook();

    //    switch (reportType)
    //    {
    //        case "DailySales":
    //            var dailySales = DailySales(startDate, endDate).ViewData.Model as List<DailySalesReportItem>;
    //            AddWorksheet(workbook, dailySales, "Daily Sales");
    //            break;
    //        case "MonthlySales":
    //            var monthlySales = MonthlySales(startDate?.Year).ViewData.Model as List<MonthlySalesReportItem>;
    //            AddWorksheet(workbook, monthlySales, "Monthly Sales");
    //            break;
    //            // Add cases for other report types
    //    }

    //    using var stream = new MemoryStream();
    //    workbook.SaveAs(stream);
    //    var content = stream.ToArray();

    //    return File(content,
    //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    //        $"{reportType}_{DateTime.Today:yyyyMMdd}.xlsx");
    //}

    private void AddWorksheet<T>(XLWorkbook workbook, List<T> data, string sheetName)
    {
        var worksheet = workbook.Worksheets.Add(sheetName);
        var properties = typeof(T).GetProperties();

        // Add headers
        for (int i = 0; i < properties.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = properties[i].Name;
        }

        // Add data
        for (int row = 0; row < data.Count; row++)
        {
            for (int col = 0; col < properties.Length; col++)
            {
                worksheet.Cell(row + 2, col + 1).Value = properties[col].GetValue(data[row])?.ToString();
            }
        }
    }
}

// Report Models
public class DailySalesReportItem
{
    public DateTime Date { get; set; }
    public int InvoiceNo { get; set; }
    public string Customer { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal Profit { get; set; }
}



public class ProfitAndLossReport
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalPurchases { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal NetProfit { get; set; }
}