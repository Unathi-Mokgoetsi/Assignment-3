using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Assignment_3.Models;

namespace Assignment_3.Controllers
{
    public class StaffController : Controller
    {
        private readonly BikeStoresEntities db = new BikeStoresEntities();

       
        public async Task<ActionResult> Index()
        {
            
            var staffList = await db.staffs
                .Include(s => s.stores)
                .Include(s => s.orders) 
                .ToListAsync();

            return View(staffList);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(int staff_id, string first_name, string last_name)
        {
            var staff = await db.staffs.FindAsync(staff_id);
            if (staff != null)
            {
                staff.first_name = first_name;
                staff.last_name = last_name;
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff != null)
            {
                db.staffs.Remove(staff);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
