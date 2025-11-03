using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Assignment_3.Models;
using System.Data.Entity;

namespace Assignment_3.Controllers
{
    public class CustomerController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

        // Customer Part
        public async Task<ActionResult> Index()
        {
            
            var customers = await db.customers
                                    .Include(c => c.orders)
                                    .ToListAsync();
            return View(customers);
        }
    }
}
