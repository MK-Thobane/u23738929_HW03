using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BikeStoreApp.Models
{
    public class MaintainViewModel
    {
        // --- Staff ---
        public IEnumerable<SelectListItem> StaffList { get; set; }
        public StaffDisplayViewModel CurrentStaff { get; set; }
        public int SelectedStaffId { get; set; }

        // --- Customer ---
        public IEnumerable<SelectListItem> CustomerList { get; set; }
        public CustomerDisplayViewModel CurrentCustomer { get; set; }
        public int SelectedCustomerId { get; set; }

        // --- Product ---
        public IEnumerable<SelectListItem> ProductList { get; set; }
        public ProductDisplayViewModel CurrentProduct { get; set; }
        public int SelectedProductId { get; set; }
    }
}