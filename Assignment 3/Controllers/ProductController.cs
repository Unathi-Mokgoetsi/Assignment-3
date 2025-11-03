using System.Linq;
using System.Web.Mvc;
using Assignment_3.Models;

namespace Assignment_3.Controllers
{
    public class ProductController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        public ActionResult Index(int? brandId, int? categoryId)
        {
            // show all products and filtering
            var productsQuery = db.products.Include("brands").Include("categories").AsQueryable();

           
            if (brandId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            }

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);
            }

            var viewModel = new ProductViewModel
            {
                Products = productsQuery.ToList(),
                Brands = db.brands.ToList(),
                Categories = db.categories.ToList(),
                SelectedBrandId = brandId,
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }
    }
}
