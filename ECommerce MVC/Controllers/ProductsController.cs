using ECommerce_MVC.Data;
using ECommerce_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_MVC.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PRODUCT LISTING
        public async Task<IActionResult> Index(
            string sortOrder,
            string currentFilter,
            string searchString,
            int? pageNumber)
        {
            // SORTING
            ViewData["CurrentSort"] = sortOrder;

            ViewData["NameSortParm"] =
                String.IsNullOrEmpty(sortOrder)
                ? "name_desc"
                : "";

            // SEARCHING
            if (searchString != null)
                pageNumber = 1;

            else
                searchString = currentFilter;

            ViewData["CurrentFilter"] = searchString;

            var products = _context.Products.Where(p => !p.IsDeleted);

            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchString));
            }

            // SORTING
            products = sortOrder == "name_desc"
                ? products.OrderByDescending(p => p.Name)
                : products.OrderBy(p => p.Name);

            // PAGINATION
            int pageSize = 3;

            return View(await PaginatedList<Product>.CreateAsync(
                products.AsNoTracking(),
                pageNumber ?? 1,
                pageSize));
        }

        // CREATE GET
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            bool productExists = await _context.Products
    .AnyAsync(p =>
        p.Name == product.Name &&
        !p.IsDeleted);

            if (productExists)
            {
                ModelState.AddModelError(
                    "Name",
                    "Product already exists. Kindly update it.");

                return View(product);
            }

            if (ModelState.IsValid)
            {
                _context.Add(product);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Product added successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // EDIT GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // EDIT POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
                return NotFound();

            
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.Name == product.Name &&
                    p.Id != product.Id);

            // IF SAME NAME EXISTS
            if (existingProduct != null)
            {
               
                existingProduct.Stock += product.Stock;

          
                var currentProduct =
                    await _context.Products.FindAsync(product.Id);

                if (currentProduct != null)
                {
                    currentProduct.IsDeleted = true;

                    _context.Products.Update(currentProduct);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Stock merged with existing product.";

                return RedirectToAction(nameof(Index));
            }

            // NORMAL UPDATE
            if (ModelState.IsValid)
            {
                _context.Update(product);

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Product updated successfully.";

                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // DELETE GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.IsDeleted = true;

            _context.Products.Update(product);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Product deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}