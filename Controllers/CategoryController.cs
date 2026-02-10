using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assignment1_AnamikaRawat.Models;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Assignment1_AnamikaRawat.Controllers
{
    public class CategoryController : Controller
    {
        AppDbContext _context = new AppDbContext();

        // GET: Category
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // GET: Category/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Category category)
        {
            if(category.CategoryName == null)
            {
                return View("Create", category);
            }
                _context.Categories.Add(category);
                _context.SaveChanges();
                TempData["Message"] = "Category created successfully!";  
                return RedirectToAction("Index");
        }

        // GET: Category/Edit/5
        [HttpGet]
        // GET: Category/Edit/5
        public IActionResult Edit(int id)
        {
            Category? cat = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (cat == null) return NotFound();
            return View("Edit", cat);
        }

        // POST: Category/Edit/5
        [HttpPost]
        public IActionResult EditSave(Category catForm)
        {
            if (catForm.Id == 0) // Id is int, so check for 0
            {
                return RedirectToAction("Index");
            }

            Category? dbCat = _context.Categories.FirstOrDefault(c => c.Id == catForm.Id);
            if (dbCat == null) return NotFound();

            dbCat.CategoryName = catForm.CategoryName;

            _context.SaveChanges();

            TempData["Message"] = "Category updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: Category/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Category/Details/5
        public IActionResult Details(int id)
        {
            var category = _context.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);

            if (category == null) return NotFound();
            return View(category);
        }
    }
}
