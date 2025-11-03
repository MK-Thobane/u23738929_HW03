using BikeStoreApp.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStoreApp.Controllers
{
    public class MaintainController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Maintain/Index
        public async Task<ActionResult> Index(int? staffId, int? customerId, int? productId)
        {
            var viewModel = new MaintainViewModel();

            // --- 1. Populate Dropdown Lists (Refactored) ---

            // Staff: Get raw data from SQL first
            var staffData = await db.staffs.OrderBy(s => s.first_name)
                                      .Select(s => new { Id = s.staff_id, Text = s.first_name + " " + s.last_name })
                                      .ToListAsync();
            // Create the list and add the "Name Staff" default item
            var staffList = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Staff List" } // The default item
            };
            staffList.AddRange(staffData.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Text
            }));
            viewModel.StaffList = staffList;

            // Customer: Get raw data from SQL first
            var customerData = await db.customers.OrderBy(c => c.first_name)
                                          .Select(c => new { Id = c.customer_id, Text = c.first_name + " " + c.last_name })
                                          .ToListAsync();
            var customerList = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Customer List" } // Default
            };
            customerList.AddRange(customerData.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Text
            }));
            viewModel.CustomerList = customerList;

            // Product: Get raw data from SQL first
            var productData = await db.products.OrderBy(p => p.product_name)
                                        .Select(p => new { Id = p.product_id, Text = p.product_name })
                                        .ToListAsync();
            var productList = new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "Product List" } // Default
            };
            productList.AddRange(productData.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Text
            }));
            viewModel.ProductList = productList;


            // --- 2. Get Currently Selected Staff ---
            viewModel.SelectedStaffId = staffId ?? 0; // Default to 0 ("Staff List")
            if (viewModel.SelectedStaffId > 0)
            {
                var staffEntity = await db.staffs.Include(s => s.store).Include(s => s.staff1)
                                      .FirstOrDefaultAsync(s => s.staff_id == viewModel.SelectedStaffId);
                if (staffEntity != null)
                {
                    viewModel.CurrentStaff = new StaffDisplayViewModel
                    {
                        StaffId = staffEntity.staff_id,
                        FirstName = staffEntity.first_name,
                        LastName = staffEntity.last_name,
                        Email = staffEntity.email,
                        Phone = staffEntity.phone,
                        Summary = $"Email: {staffEntity.email}\nPhone: {staffEntity.phone}\nStore: {staffEntity.store?.store_name ?? "N/A"}"
                    };
                }
            }

            // --- 3. Get Currently Selected Customer ---
            viewModel.SelectedCustomerId = customerId ?? 0;
            if (viewModel.SelectedCustomerId > 0)
            {
                var customerEntity = await db.customers.FindAsync(viewModel.SelectedCustomerId);
                if (customerEntity != null)
                {
                    viewModel.CurrentCustomer = new CustomerDisplayViewModel
                    {
                        CustomerId = customerEntity.customer_id,
                        FirstName = customerEntity.first_name,
                        LastName = customerEntity.last_name,
                        Email = customerEntity.email,
                        Phone = customerEntity.phone,
                        Street = customerEntity.street,
                        City = customerEntity.city,
                        State = customerEntity.state,
                        ZipCode = customerEntity.zip_code,
                        Summary = $"Email: {customerEntity.email}\nPhone: {customerEntity.phone}\nAddress: {customerEntity.street}, {customerEntity.city}, {customerEntity.state} {customerEntity.zip_code}"
                    };
                }
            }

            // --- 4. Get Currently Selected Product ---
            viewModel.SelectedProductId = productId ?? 0;
            if (viewModel.SelectedProductId > 0)
            {
                var productEntity = await db.products.Include(p => p.brand).Include(p => p.category)
                                       .FirstOrDefaultAsync(p => p.product_id == viewModel.SelectedProductId);
                if (productEntity != null)
                {
                    viewModel.CurrentProduct = new ProductDisplayViewModel
                    {
                        ProductId = productEntity.product_id,
                        ProductName = productEntity.product_name,
                        ListPrice = productEntity.list_price,
                        ImageFileName = $"{productEntity.product_id}.jpg"
                    };
                }
            }

            return View(viewModel);
        }

        // ==========================================================
        // (The SaveStaff, DeleteStaff, SaveCustomer, DeleteCustomer,
        // SaveProduct, and DeleteProduct actions remain 
        // exactly the same as before. No changes are needed.)
        // ==========================================================

        [HttpPost]
        public async Task<ActionResult> SaveStaff(StaffDisplayViewModel model)
        {
            if (model == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var staffEntity = await db.staffs.FindAsync(model.StaffId);
            if (staffEntity == null) return HttpNotFound();
            staffEntity.first_name = model.FirstName;
            staffEntity.last_name = model.LastName;
            staffEntity.email = model.Email;
            staffEntity.phone = model.Phone;
            db.Entry(staffEntity).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Staff updated successfully!" });
        }
        [HttpPost]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            staff staffEntity = await db.staffs.FindAsync(id);
            if (staffEntity == null) return HttpNotFound();
            db.staffs.Remove(staffEntity);
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Staff deleted successfully." });
        }
        [HttpPost]
        public async Task<ActionResult> SaveCustomer(CustomerDisplayViewModel model)
        {
            if (model == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var customerEntity = await db.customers.FindAsync(model.CustomerId);
            if (customerEntity == null) return HttpNotFound();
            customerEntity.first_name = model.FirstName;
            customerEntity.last_name = model.LastName;
            customerEntity.email = model.Email;
            customerEntity.phone = model.Phone;
            customerEntity.street = model.Street;
            customerEntity.city = model.City;
            customerEntity.state = model.State;
            customerEntity.zip_code = model.ZipCode;
            db.Entry(customerEntity).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Customer updated successfully!" });
        }
        [HttpPost]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            customer customerEntity = await db.customers.FindAsync(id);
            if (customerEntity == null) return HttpNotFound();
            db.customers.Remove(customerEntity);
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Customer deleted successfully." });
        }
        [HttpPost]
        public async Task<ActionResult> SaveProduct(ProductDisplayViewModel model)
        {
            if (model == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var productEntity = await db.products.FindAsync(model.ProductId);
            if (productEntity == null) return HttpNotFound();
            productEntity.product_name = model.ProductName;
            productEntity.list_price = model.ListPrice;
            db.Entry(productEntity).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Product updated successfully!" });
        }
        [HttpPost]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            product productEntity = await db.products.FindAsync(id);
            if (productEntity == null) return HttpNotFound();
            db.products.Remove(productEntity);
            await db.SaveChangesAsync();
            return Json(new { success = true, message = "Product deleted successfully." });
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