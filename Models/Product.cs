using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Assignment1_AnamikaRawat.Models
{
    public class Product
    {
        [Required]
        [Display(Name = "Product Name")]
        public int Id {get; set;}
        public string ProductName {get; set;}
        [Required]
        [Display(Name = "Price")]
        public double ProductPrice {get; set; }
        [Display(Name = "Image URL")]
        public string ImageUrl {get; set;}
        [Display(Name = "Description")]
        public string Description {get; set;}

        [Display(Name = "Category")]
         public int CategoryId { get; set; }

        public Category Category { get; set; }  
    }
}