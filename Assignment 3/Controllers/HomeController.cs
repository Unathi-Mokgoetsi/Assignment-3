using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Assignment_3.Models;

namespace Assignment_3.Controllers
{
    public class HomeController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        //Home page
        public async Task<ActionResult> Index(
            string brandFilter,
            string categoryFilter,
            int staffPage = 1,
            int customerPage = 1,
            int productPage = 1,
            int? productSelect = null)
        {
            int pageSize = 1;

            ViewBag.Brands = new SelectList(await db.brands.OrderBy(b => b.brand_name).ToListAsync(), "brand_name", "brand_name");
            ViewBag.Categories = new SelectList(await db.categories.OrderBy(c => c.category_name).ToListAsync(), "category_name", "category_name");
            ViewBag.Products = new SelectList(await db.products.OrderBy(p => p.product_name).ToListAsync(), "product_id", "product_name", productSelect);

            // for staff
            var staffList = await db.staffs.Include(s => s.stores).OrderBy(s => s.staff_id)
                .Skip((staffPage - 1) * pageSize).Take(pageSize).ToListAsync();
            int totalStaff = await db.staffs.CountAsync();

            // for customeer
            var customerList = await db.customers.OrderBy(c => c.customer_id)
                .Skip((customerPage - 1) * pageSize).Take(pageSize).ToListAsync();
            int totalCustomers = await db.customers.CountAsync();

            // for product
            var productQuery = db.products.Include(p => p.brands).Include(p => p.categories).AsQueryable();
            if (!string.IsNullOrEmpty(brandFilter)) productQuery = productQuery.Where(p => p.brands.brand_name == brandFilter);
            if (!string.IsNullOrEmpty(categoryFilter)) productQuery = productQuery.Where(p => p.categories.category_name == categoryFilter);
            if (productSelect.HasValue && productSelect.Value > 0) { productQuery = productQuery.Where(p => p.product_id == productSelect.Value); productPage = 1; }
            int totalProducts = await productQuery.CountAsync();
            var productList = await productQuery.OrderBy(p => p.product_id)
                .Skip((productPage - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.StaffPage = staffPage;
            ViewBag.TotalStaffPages = (int)Math.Ceiling((double)totalStaff / pageSize);
            ViewBag.CustomerPage = customerPage;
            ViewBag.TotalCustomerPages = (int)Math.Ceiling((double)totalCustomers / pageSize);
            ViewBag.ProductPage = productPage;
            ViewBag.TotalProductPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.SelectedBrand = brandFilter;
            ViewBag.SelectedCategory = categoryFilter;
            ViewBag.SelectedProduct = productSelect;

            // 
            ViewBag.Stores = await db.stores.ToListAsync();

            var vm = new HomeViewModel { StaffList = staffList, CustomerList = customerList, ProductList = productList };
            return View(vm);
        }

        // ===== CREATE STAFF =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff(staffs newStaff)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(newStaff);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Staff created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create staff.";
            }
            return RedirectToAction("Index");
        }

        // Customr part creating a customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer(customers newCustomer)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(newCustomer);
                await db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create customer.";
            }
            return RedirectToAction("Index");
        }

        

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class HomeViewModel
    {
        public List<staffs> StaffList { get; set; }
        public List<customers> CustomerList { get; set; }
        public List<products> ProductList { get; set; }
    }
}
