using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignment1_AnamikaRawat.Models
{
    public class ProductBL
    {
        private List<Product> products;

        public ProductBL()
        {
            products = new List<Product>
            {
                new Product 
                { 
                    Id = 1, 
                    ProductName = "iPhone", 
                    ProductPrice = 999.99, 
                    Description = "Apple iPhone 15", 
                    ImageUrl = "iphone.png" 
                },
                new Product 
                { 
                    Id = 2, 
                    ProductName = "AirPods", 
                    ProductPrice = 199.99, 
                    Description = "Apple AirPods Pro", 
                    ImageUrl = "airpods.jpg" 
                },
                new Product 
                { 
                    Id = 3, 
                    ProductName = "iPad", 
                    ProductPrice = 599.99, 
                    Description = "Apple iPad 10th Gen", 
                    ImageUrl = "ipad.jpg" 
                },
                new Product 
                { 
                    Id = 4, 
                    ProductName = "Laptop", 
                    ProductPrice = 1299.99, 
                    Description = "MacBook Pro 16-inch", 
                    ImageUrl = "macbook.png" 
                },
                new Product 
                { 
                    Id = 5, 
                    ProductName = "Apple Watch", 
                    ProductPrice = 399.99, 
                    Description = "Apple Watch Series 9", 
                    ImageUrl = "watch.png" 
                }
            };
        }

       // All Products function
        public List<Product> GetAllProducts()
        {
            return products;
        }
       // Specific Product by ID function
        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
    }
}
