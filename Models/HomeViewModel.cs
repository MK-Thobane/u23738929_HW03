using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace BikeStoreApp.Models
{
    public class HomeViewModel
    {
        // Filter Properties
        [Display(Name = "First Name")]
        public string StaffFirstNameSearch { get; set; }

        [Display(Name = "Last Name")]
        public string StaffLastNameSearch { get; set; }

        [Display(Name = "Brand")]
        public string BrandSearch { get; set; }

        [Display(Name = "Category")]
        public string CategorySearch { get; set; }

        // Data Lists for Display
        public List<StaffDisplayViewModel> StaffDisplays { get; set; }
        public List<CustomerDisplayViewModel> CustomerDisplays { get; set; }
        public List<ProductDisplayViewModel> ProductDisplays { get; set; }

        // Pagination Properties
        public int StaffCurrentPage { get; set; } = 1;
        public int StaffTotalPages => StaffDisplays != null && StaffPageSize > 0 ? (int)System.Math.Ceiling((double)StaffDisplays.Count() / StaffPageSize) : 0;
        public int StaffPageSize { get; set; } = 1; // Display one record at a time

        public int CustomerCurrentPage { get; set; } = 1;
        public int CustomerTotalPages => CustomerDisplays != null && CustomerPageSize > 0 ? (int)System.Math.Ceiling((double)CustomerDisplays.Count() / CustomerPageSize) : 0;
        public int CustomerPageSize { get; set; } = 1; // Display one record at a time

        public int ProductCurrentPage { get; set; } = 1;
        public int ProductTotalPages => ProductDisplays != null && ProductPageSize > 0 ? (int)System.Math.Ceiling((double)ProductDisplays.Count() / ProductPageSize) : 0;
        public int ProductPageSize { get; set; } = 1; // Display one record at a time
    }
}