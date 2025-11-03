using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace BikeStoreApp.Models
{
    public class StaffDisplayViewModel
    {
        public int StaffId { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Store")]
        public string StoreName { get; set; }

        [Display(Name = "Manager")]
        public string ManagerName { get; set; }

        public List<SoldItemViewModel> SoldItems { get; set; } = new List<SoldItemViewModel>();
        public string Summary { get; set; } // For the rich textbox summary
    }
}