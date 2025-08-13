using AccountSoftware.Data;
using AccountSoftware.Models;
using AccountSoftware.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
namespace AccountSoftware.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sales
        public async Task<IActionResult> Index()
        {
            var sales = await _context.Sales
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();
            return View(sales);
        }

        // GET: Sales/Create
        public IActionResult Create()
        {
            var model = new SaleViewModel
            {
                AvailableProducts = _context.Products
                    .Where(p => p.IsActive && p.QuantityInStock > 0)
                    .Select(p => new ProductSelection
                    {
                        Id = p.Id,
                        DisplayText = $"{p.Name} ({p.QuantityInStock} in stock) - ৳{p.SellingPrice}",
                        SellingPrice = p.SellingPrice,
                        QuantityInStock = p.QuantityInStock
                    }).ToList()
            };

            return View(model);
        }

        // POST: Sales/Create
        [HttpPost]
        public async Task<IActionResult> Create(SaleViewModel model)
        {
            // Get fresh product data for the view in case of errors
            model.AvailableProducts = _context.Products
                .Where(p => p.IsActive && p.QuantityInStock > 0)
                .Select(p => new ProductSelection
                {
                    Id = p.Id,
                    DisplayText = $"{p.Name} ({p.QuantityInStock} in stock) - ৳{p.SellingPrice}",
                    SellingPrice = p.SellingPrice,
                    QuantityInStock = p.QuantityInStock
                }).ToList();

            if (ModelState.IsValid)
            {
                using var transaction = _context.Database.BeginTransaction();
                try
                {
                    var sale = new Sale
                    {
                        CustomerName = model.CustomerName,
                        Discount = model.Discount,
                        PaymentMethod = model.PaymentMethod,
                        TotalAmount = model.SaleItems.Sum(i => i.Quantity * i.UnitPrice) - model.Discount
                    };

                    _context.Sales.Add(sale);
                    await _context.SaveChangesAsync();

                    foreach (var item in model.SaleItems)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product == null || product.QuantityInStock < item.Quantity)
                        {
                            throw new Exception("Invalid product or insufficient stock");
                        }

                        product.QuantityInStock -= item.Quantity;

                        _context.SaleItems.Add(new SaleItem
                        {
                            SaleId = sale.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            BuyingPrice = product.BuyingPrice
                        });
                    }

                    await _context.SaveChangesAsync();
                    transaction.Commit();

                    return RedirectToAction("Invoice", new { id = sale.Id });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", "Error processing sale: " + ex.Message);
                }
            }
            return View(model);
        }

        // GET: Sales/Invoice/5
        public async Task<IActionResult> Invoice(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        public async Task<IActionResult> PrintInvoice(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return new ViewAsPdf("Invoice", sale)
            {
                FileName = $"Invoice_{id}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageMargins = { Left = 10, Right = 10, Top = 10, Bottom = 10 },
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                CustomSwitches = "--print-media-type --header-spacing 5 --footer-spacing 5"
            };
        }

        // GET: Products/Details/5
        // GET: Sales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // GET: Sales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }

            var model = new SaleViewModel
            {
                Id = sale.Id,
                CustomerName = sale.CustomerName,
                Discount = sale.Discount,
                PaymentMethod = sale.PaymentMethod,
                SaleItems = sale.SaleItems.Select(i => new SaleItemViewModel
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                AvailableProducts = _context.Products
                    .Where(p => p.IsActive && p.QuantityInStock > 0)
                    .Select(p => new ProductSelection
                    {
                        Id = p.Id,
                        DisplayText = $"{p.Name} ({p.QuantityInStock} in stock) - ৳{p.SellingPrice}",
                        SellingPrice = p.SellingPrice,
                        QuantityInStock = p.QuantityInStock
                    }).ToList()
            };

            return View(model);
        }

        // POST: Sales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SaleViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            model.AvailableProducts = _context.Products
                .Where(p => p.IsActive && p.QuantityInStock > 0)
                .Select(p => new ProductSelection
                {
                    Id = p.Id,
                    DisplayText = $"{p.Name} ({p.QuantityInStock} in stock) - ৳{p.SellingPrice}",
                    SellingPrice = p.SellingPrice,
                    QuantityInStock = p.QuantityInStock
                }).ToList();

            if (ModelState.IsValid)
            {
                using var transaction = _context.Database.BeginTransaction();
                try
                {
                    var sale = await _context.Sales
                        .Include(s => s.SaleItems)
                        .FirstOrDefaultAsync(s => s.Id == id);

                    if (sale == null)
                    {
                        return NotFound();
                    }

                    // Update sale details
                    sale.CustomerName = model.CustomerName;
                    sale.Discount = model.Discount;
                    sale.PaymentMethod = model.PaymentMethod;
                    sale.TotalAmount = model.SaleItems.Sum(i => i.Quantity * i.UnitPrice) - model.Discount;

                    // Remove old SaleItems and restore stock
                    foreach (var item in sale.SaleItems)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product != null)
                        {
                            product.QuantityInStock += item.Quantity; // Restore stock
                        }
                    }
                    _context.SaleItems.RemoveRange(sale.SaleItems);

                    // Add new SaleItems and update stock
                    foreach (var item in model.SaleItems)
                    {
                        var product = await _context.Products.FindAsync(item.ProductId);
                        if (product == null || product.QuantityInStock < item.Quantity)
                        {
                            throw new Exception("Invalid product or insufficient stock");
                        }

                        product.QuantityInStock -= item.Quantity;
                        _context.SaleItems.Add(new SaleItem
                        {
                            SaleId = sale.Id,
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            BuyingPrice = product.BuyingPrice
                        });
                    }

                    await _context.SaveChangesAsync();
                    transaction.Commit();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    ModelState.AddModelError("", "Error updating sale: " + ex.Message);
                }
            }

            return View(model);
        }
    }
}

