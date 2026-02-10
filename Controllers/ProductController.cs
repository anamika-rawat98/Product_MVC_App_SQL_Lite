using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Assignment1_AnamikaRawat.Models;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Assignment1_AnamikaRawat.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context = new AppDbContext();


        // GET: Product
        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .ToList();
            return View(products);
        }

        // GET: Product/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "CategoryName");
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Product product)
        {
            if(product.ProductName== null)
            {
                return View("Create", product);
            }
                _context.Products.Add(product);
                _context.SaveChanges();
                TempData["Message"] = "Product created successfully!";  
                return RedirectToAction("Index");
        }

        // GET: Product/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        // POST: Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSave(Product productForm)
        {
            if (productForm.Id == 0) // Ensure we have a valid product Id
            {
                return RedirectToAction("Index");
            }
            // Find the product in the database
            Product? dbProduct = _context.Products.FirstOrDefault(p => p.Id == productForm.Id);
            if (dbProduct == null) return NotFound();

            // Update the fields from the form
            dbProduct.ProductName = productForm.ProductName;
            dbProduct.ProductPrice = productForm.ProductPrice;
            dbProduct.ImageUrl = productForm.ImageUrl;
            dbProduct.Description = productForm.Description;
            dbProduct.CategoryId = productForm.CategoryId;

            // Save changes to the database
            _context.SaveChanges();

            // Optional: show a success message
            TempData["Message"] = "Product updated successfully!";

            return RedirectToAction("Index");
        }

        // GET: Product/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Product/Details/5
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }
    }
}
