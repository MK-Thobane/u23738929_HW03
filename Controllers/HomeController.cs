using System;
using BikeStoreApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Rotativa;
using System.IO;
using System.Web.UI;

namespace BikeStoreApp.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Home
        public async Task<ActionResult> Index(HomeViewModel searchModel)
        {
            var viewModel = new HomeViewModel
            {
                // Preserve search/filter criteria for the form
                StaffFirstNameSearch = searchModel.StaffFirstNameSearch,
                StaffLastNameSearch = searchModel.StaffLastNameSearch,
                BrandSearch = searchModel.BrandSearch,
                CategorySearch = searchModel.CategorySearch,

                // Initialize page numbers (or use values from searchModel)
                StaffCurrentPage = searchModel.StaffCurrentPage > 0 ? searchModel.StaffCurrentPage : 1,
                CustomerCurrentPage = searchModel.CustomerCurrentPage > 0 ? searchModel.CustomerCurrentPage : 1,
                ProductCurrentPage = searchModel.ProductCurrentPage > 0 ? searchModel.ProductCurrentPage : 1,

                // Set page sizes (display one record at a time for the wireframe)
                StaffPageSize = 1,
                CustomerPageSize = 1,
                ProductPageSize = 1
            };


            // --- Staff Logic ---
            var staffQuery = db.staffs
                .Include(s => s.store)
                .Include(s => s.staff1) // For manager name
                .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.product))) // For sold items
                .AsQueryable();

            if (!string.IsNullOrEmpty(viewModel.StaffFirstNameSearch))
            {
                staffQuery = staffQuery.Where(s => s.first_name.Contains(viewModel.StaffFirstNameSearch));
            }
            if (!string.IsNullOrEmpty(viewModel.StaffLastNameSearch))
            {
                staffQuery = staffQuery.Where(s => s.last_name.Contains(viewModel.StaffLastNameSearch));
            }

            var allStaff = await staffQuery.OrderBy(s => s.first_name).ThenBy(s => s.last_name).ToListAsync();
            viewModel.StaffDisplays = allStaff.Select(s => new StaffDisplayViewModel
            {
                StaffId = s.staff_id,
                FirstName = s.first_name,
                LastName = s.last_name,
                Email = s.email,
                Phone = s.phone,
                IsActive = s.active == 1,
                StoreName = s.store?.store_name ?? "N/A",
                ManagerName = (s.staff1?.first_name + " " + s.staff1?.last_name).Trim(),
                SoldItems = s.orders
                            .SelectMany(o => o.order_items)
                            .Select(oi => new SoldItemViewModel
                            {
                                ProductId = oi.product_id,
                                ProductName = oi.product.product_name,
                                ListPrice = oi.list_price,
                                OrderDate = oi.order.order_date != default(DateTime) ? oi.order.order_date.ToShortDateString() : "N/A"
                            })
                            .ToList(),
                Summary = $"Email: {s.email}\nPhone: {s.phone}\nStore: {s.store?.store_name ?? "N/A"}" // Example rich text summary
            }).ToList();


            // --- Customer Logic ---
            var customerQuery = db.customers
                .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.product))) // For purchased items
                .AsQueryable();

            // Note: No customer specific filters requested in this wireframe, but you can add them here.

            var allCustomers = await customerQuery.OrderBy(c => c.first_name).ThenBy(c => c.last_name).ToListAsync();
            viewModel.CustomerDisplays = allCustomers.Select(c => new CustomerDisplayViewModel
            {
                CustomerId = c.customer_id,
                FirstName = c.first_name,
                LastName = c.last_name,
                Email = c.email,
                Phone = c.phone,
                Street = c.street,
                City = c.city,
                State = c.state,
                ZipCode = c.zip_code,
                PurchasedItems = c.orders
                                .SelectMany(o => o.order_items)
                                .Select(oi => new PurchasedItemViewModel
                                {
                                    ProductId = oi.product_id,
                                    ProductName = oi.product.product_name,
                                    ListPrice = oi.list_price,
                                    OrderDate = oi.order.order_date != default(DateTime) ? oi.order.order_date.ToShortDateString() : "N/A"
                                })
                                .ToList(),
                Summary = $"Email: {c.email}\nPhone: {c.phone}\nAddress: {c.street}, {c.city}, {c.state} {c.zip_code}" // Example rich text summary
            }).ToList();


            // --- Product Filtering Logic ---
            var productQuery = db.products.Include(p => p.brand).Include(p => p.category).AsQueryable();
            if (!string.IsNullOrEmpty(viewModel.BrandSearch))
            {
                productQuery = productQuery.Where(p => p.brand.brand_name.Contains(viewModel.BrandSearch));
            }
            if (!string.IsNullOrEmpty(viewModel.CategorySearch))
            {
                productQuery = productQuery.Where(p => p.category.category_name.Contains(viewModel.CategorySearch));
            }

            var allProducts = await productQuery.OrderBy(p => p.product_name).ToListAsync();
            viewModel.ProductDisplays = allProducts.Select(p => new ProductDisplayViewModel
            {
                ProductId = p.product_id,
                ProductName = p.product_name,
                ModelYear = p.model_year,
                ListPrice = p.list_price,
                BrandName = p.brand?.brand_name ?? "N/A",
                CategoryName = p.category?.category_name ?? "N/A",
                ImageFileName = $"{p.product_id}.jpg" // Assuming images are named by product_id
            }).ToList();

            ViewBag.BrandList = new SelectList(await db.brands.Select(b => b.brand_name).Distinct().ToListAsync());
            ViewBag.CategoryList = new SelectList(await db.categories.Select(c => c.category_name).Distinct().ToListAsync());

            return View(viewModel);
        }

        // ... (Keep your CreatePartial methods for staff and customers here) ...

        // GET: staffs/CreatePartial
        public ActionResult CreatePartial()
        {
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name");
            ViewBag.manager_id = new SelectList(db.staffs, "staff_id", "first_name");
            return PartialView("_CreateStaffPartial");
        }

        // POST: staffs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staff staff)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(staff);
                await db.SaveChangesAsync();
                return Json(new { success = true }); // Return JSON success
            }

            // If we got this far, something failed
            // Note: A more complex solution would return the partial view with model errors.
            return Json(new { success = false, message = "Invalid data." });
        }

        // GET: customers/CreatePartial
        public ActionResult CreatePartialCustomer() // Renamed to avoid clash with staff's CreatePartial
        {
            return PartialView("_CreateCustomerPartial");
        }

        // POST: customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customer customer) // Renamed to avoid clash with staff's Create
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(customer);
                await db.SaveChangesAsync();
                return Json(new { success = true }); // Return JSON success
            }

            return Json(new { success = false, message = "Invalid data." });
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