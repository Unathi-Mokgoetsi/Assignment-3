using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Assignment_3.Models;

namespace Assignment_3.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        
        public async Task<ActionResult> Index(int? brandId, int? categoryId)
        {
            var staffList = await db.staffs.Include(s => s.stores).ToListAsync();
            var customerList = await db.customers.ToListAsync();
            var brandList = await db.brands.ToListAsync();
            var categoryList = await db.categories.ToListAsync();

            // Compute SoldItems for Staff
            var staffViewModels = staffList.Select(s => new StaffViewModel
            {
                staff_id = s.staff_id,
                first_name = s.first_name,
                last_name = s.last_name,
                store_name = s.stores != null ? s.stores.store_name : "",
                soldItems = db.orders.Count(o => o.staff_id == s.staff_id)
            }).ToList();

           
            var customerViewModels = customerList.Select(c => new CustomerViewModel
            {
                customer_id = c.customer_id,
                first_name = c.first_name,
                last_name = c.last_name,
                purchasedItems = db.orders.Count(o => o.customer_id == c.customer_id)
            }).ToList();

            // Products, filtering
            var productsQuery = db.products.Include(p => p.brands).Include(p => p.categories).AsQueryable();
            if (brandId.HasValue && brandId > 0)
                productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue && categoryId > 0)
                productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);
            var productList = await productsQuery.ToListAsync();

            var viewModel = new MaintainViewModel
            {
                StaffList = staffViewModels,
                CustomerList = customerViewModels,
                BrandList = brandList,
                CategoryList = categoryList,
                ProductList = productList
            };

            ViewBag.SelectedBrand = brandId;
            ViewBag.SelectedCategory = categoryId;

            return View(viewModel);
        }

        // The staff section
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(staffs staff)
        {
            if (ModelState.IsValid)
            {
                db.Entry(staff).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int? id)
        {
            if (!id.HasValue) return RedirectToAction("Index");

            var staff = await db.staffs.FindAsync(id.Value);
            if (staff == null) return RedirectToAction("Index");

            bool hasOrders = await db.orders.AnyAsync(o => o.staff_id == id.Value);
            if (hasOrders) return RedirectToAction("Index");

            db.staffs.Remove(staff);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // The customers part
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(customers cust)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cust).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int? id)
        {
            if (!id.HasValue) return RedirectToAction("Index");

            var cust = await db.customers.FindAsync(id.Value);
            if (cust == null) return RedirectToAction("Index");

            bool hasOrders = await db.orders.AnyAsync(o => o.customer_id == id.Value);
            if (hasOrders) return RedirectToAction("Index");

            db.customers.Remove(cust);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Prooduct part
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct(products prod)
        {
            if (ModelState.IsValid)
            {
                db.Entry(prod).State = EntityState.Modified;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int? id)
        {
            if (!id.HasValue) return RedirectToAction("Index");

            var prod = await db.products.FindAsync(id.Value);
            if (prod == null) return RedirectToAction("Index");

            bool hasOrderItems = await db.order_items.AnyAsync(oi => oi.product_id == id.Value);
            if (hasOrderItems) return RedirectToAction("Index");

            db.products.Remove(prod);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }

    
    public class MaintainViewModel
    {
        public List<StaffViewModel> StaffList { get; set; }
        public List<CustomerViewModel> CustomerList { get; set; }
        public List<products> ProductList { get; set; }
        public List<brands> BrandList { get; set; }
        public List<categories> CategoryList { get; set; }
    }

    public class StaffViewModel
    {
        public int staff_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string store_name { get; set; }
        public int soldItems { get; set; }      
    }

    public class CustomerViewModel
    {
        public int customer_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public int purchasedItems { get; set; }  
    }
}
