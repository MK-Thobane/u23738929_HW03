using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BikeStoreApp.Models
{
    public class ReportViewModel
    {

        // For the Chart and Table
        public IEnumerable<StaffSalesReportViewModel> StaffSales { get; set; }

        // For the "Save Report" form
        [Display(Name = "File Name")]
        public string FileName { get; set; }

        [Display(Name = "File Type")]
        public string FileType { get; set; }
        public string Description { get; set; }

        // For the "Document Archive" list
        public IEnumerable<ArchivedReport> ArchivedFiles { get; set; }
    }
}