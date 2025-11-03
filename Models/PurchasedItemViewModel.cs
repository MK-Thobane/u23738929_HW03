using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BikeStoreApp.Models
{
    public class PurchasedItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ListPrice { get; set; }
        public string OrderDate { get; set; } 
    }
}