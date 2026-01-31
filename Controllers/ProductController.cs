using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Assignment1_AnamikaRawat.Models;

namespace Assignment1_AnamikaRawat.Controllers
{
    public class ProductController : Controller
    {
        ProductBL productBL = new ProductBL();
        private readonly ILogger<ProductController> _logger;

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View("Index");
        }

       // Getting all products action
        public IActionResult ShowAll()
        {
            var products = productBL.GetAllProducts();
            return View("ShowAll", products);
        }

        //Getting product by ID action
        public IActionResult ShowById(int id)
        {
        var product = productBL.GetProductById(id);
        if (product == null)
            {
                return NotFound("Product not found");
            }
            return View("ShowById", product);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}