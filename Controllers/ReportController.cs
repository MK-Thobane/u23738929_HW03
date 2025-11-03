using BikeStoreApp.Models;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text; 
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using PagedList;

namespace BikeStoreApp.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public ReportController()
        {
            // Set the command timeout to 2 minutes (120 seconds)
            db.Database.CommandTimeout = 120;
        }

        // GET: Report
        public async Task<ActionResult> Index()
        {
            // 1. Get data for the chart/table
            var staffSales = await db.orders
                .GroupBy(o => new { o.staff.first_name, o.staff.last_name })

                // --- THIS IS THE CRITICAL FIX ---
                .Select(g => new StaffSalesReportViewModel
                {
                    StaffName = g.Key.first_name + " " + g.Key.last_name,
                    TotalOrders = g.Count()
                })
                // ----------------------------------

                .OrderByDescending(s => s.TotalOrders)
                .ToListAsync();

            // 2. Get data for the archive
            var archivedFiles = await db.ArchivedReports.OrderByDescending(r => r.CreatedAt).ToListAsync();

            // 3. Create the master ViewModel
            var viewModel = new ReportViewModel
            {
                StaffSales = staffSales, // This now correctly assigns the list
                ArchivedFiles = archivedFiles
            };

            return View(viewModel);
        }

        // UPDATED "SaveReport" ACTION
        [HttpPost]
        public async Task<ActionResult> SaveReport(ReportViewModel model)
        {
            // 1. Get the report data again
            var staffSales = await db.orders
                .GroupBy(o => new { o.staff.first_name, o.staff.last_name })

                // --- THIS IS THE CRITICAL FIX (Applied again) ---
                .Select(g => new StaffSalesReportViewModel
                {
                    StaffName = g.Key.first_name + " " + g.Key.last_name,
                    TotalOrders = g.Count()
                })
                // ------------------------------------------------

                .OrderByDescending(s => s.TotalOrders)
                .ToListAsync();

            // 2. Determine file name and path
            string fileName;
            string filePath;

            if (model.FileType == "PDF")
            {
                // --- PDF LOGIC ---
                fileName = model.FileName.Trim() + ".pdf";
                filePath = Path.Combine(Server.MapPath("~/ReportsArchive"), fileName);

                var reportPdf = new ViewAsPdf("ReportPrint", staffSales)
                {
                    FileName = fileName
                };

                var pdfData = reportPdf.BuildFile(this.ControllerContext);
                System.IO.File.WriteAllBytes(filePath, pdfData);
            }
            else if (model.FileType == "CSV")
            {
                // --- CSV (EXCEL) LOGIC ---
                fileName = model.FileName.Trim() + ".csv";
                filePath = Path.Combine(Server.MapPath("~/ReportsArchive"), fileName);

                var sb = new StringBuilder();
                sb.AppendLine("StaffName,TotalOrders"); // Headers
                foreach (var item in staffSales) // Data
                {
                    sb.AppendLine($"\"{item.StaffName}\",{item.TotalOrders}");
                }

                System.IO.File.WriteAllText(filePath, sb.ToString());
            }
            else
            {
                TempData["Error"] = "Please select a valid file type.";
                return RedirectToAction("Index");
            }

            // 4. Save the entry to the database
            var archiveEntry = new ArchivedReport
            {
                FileName = fileName,
                Description = model.Description,
                CreatedAt = DateTime.Now
            };
            db.ArchivedReports.Add(archiveEntry);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // UPDATED "DownloadReport" ACTION
        public ActionResult DownloadReport(string fileName)
        {
            var filePath = Path.Combine(Server.MapPath("~/ReportsArchive"), fileName);
            if (!System.IO.File.Exists(filePath))
            {
                return HttpNotFound();
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

            string mimeType = "application/octet-stream";
            if (Path.GetExtension(fileName).ToLower() == ".pdf")
            {
                mimeType = "application/pdf";
            }
            else if (Path.GetExtension(fileName).ToLower() == ".csv")
            {
                mimeType = "text/csv";
            }

            return File(fileBytes, mimeType, fileName);
        }

        // NEW ACTION: Delete a saved report
        [HttpPost]
        public async Task<ActionResult> DeleteReport(int id)
        {
            var report = await db.ArchivedReports.FindAsync(id);
            if (report != null)
            {
                var filePath = Path.Combine(Server.MapPath("~/ReportsArchive"), report.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                db.ArchivedReports.Remove(report);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}