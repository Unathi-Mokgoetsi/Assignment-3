using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Assignment_3.Controllers
{
    public class WelcomeController : Controller
    { // Welcome page
        public ActionResult Index()
        {
            ViewBag.Title = "Welcome";
            return View();
        }
    }
}