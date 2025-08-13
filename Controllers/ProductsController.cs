using AccountSoftware.Data;
using AccountSoftware.Models;
using AccountSoftware.ViewModels;
using Microsoft.AspNetCore.Hosting; // Added for IWebHostEnvironment
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO; // Added for file operations

namespace AccountSoftware.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // Added for file uploads

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToListAsync();
            return View(products);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            var viewModel = new ProductViewModel
            {
                CategoryList = new SelectList(_context.Categories, "Id", "Name")
            };
            return View(viewModel);
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    Name = viewModel.Name,
                    CategoryId = viewModel.CategoryId,
                    BuyingPrice = viewModel.BuyingPrice,
                    SellingPrice = viewModel.SellingPrice,
                    QuantityInStock = viewModel.QuantityInStock,
                    MinimumStockLevel = viewModel.MinimumStockLevel,
                    IsActive = true // Assuming new products are active
                };

                if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images/products");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(viewModel.ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(stream);
                    }

                    product.ImagePath = "/images/products/" + uniqueFileName;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            viewModel.CategoryList = new SelectList(_context.Categories, "Id", "Name");
            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var viewModel = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                CategoryId = product.CategoryId,
                BuyingPrice = product.BuyingPrice,
                SellingPrice = product.SellingPrice,
                QuantityInStock = product.QuantityInStock,
                MinimumStockLevel = product.MinimumStockLevel,
                ExistingImagePath = product.ImagePath, // Added to preserve existing image
                CategoryList = new SelectList(_context.Categories, "Id", "Name")
            };

            return View(viewModel);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                product.Name = viewModel.Name;
                product.CategoryId = viewModel.CategoryId;
                product.BuyingPrice = viewModel.BuyingPrice;
                product.SellingPrice = viewModel.SellingPrice;
                product.QuantityInStock = viewModel.QuantityInStock;
                product.MinimumStockLevel = viewModel.MinimumStockLevel;

                if (viewModel.ImageFile != null && viewModel.ImageFile.Length > 0)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(product.ImagePath))
                    {
                        var oldFilePath = Path.Combine(_env.WebRootPath, product.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Upload new image
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images/products");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(viewModel.ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(stream);
                    }

                    product.ImagePath = "/images/products/" + uniqueFileName;
                }
                // If no new image, keep the existing one (already handled via ExistingImagePath not being used directly)

                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            viewModel.CategoryList = new SelectList(_context.Categories, "Id", "Name");
            return View(viewModel);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Optionally delete the image file on soft delete
                // if (!string.IsNullOrEmpty(product.ImagePath))
                // {
                //     var filePath = Path.Combine(_env.WebRootPath, product.ImagePath.TrimStart('/'));
                //     if (System.IO.File.Exists(filePath))
                //     {
                //         System.IO.File.Delete(filePath);
                //     }
                // }

                // Soft delete (mark as inactive)
                product.IsActive = false;
                _context.Products.Update(product);

                // Or for hard delete:
                // _context.Products.Remove(product);

                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}