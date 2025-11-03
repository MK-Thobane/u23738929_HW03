using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace BikeStoreApp.Models
{
    public class ProductDisplayViewModel
    {
        public int ProductId { get; set; }

        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Display(Name = "Model Year")]
        public short ModelYear { get; set; }

        [Display(Name = "List Price")]
        public decimal ListPrice { get; set; }

        [Display(Name = "Brand")]
        public string BrandName { get; set; }

        [Display(Name = "Category")]
        public string CategoryName { get; set; }

        [Display(Name = "Image")]
        public string ImageFileName { get; set; } // e.g., "1.jpg"
    }
}