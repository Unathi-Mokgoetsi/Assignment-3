using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using Assignment_3.Models;
using Assignment_3.Models.ViewModels;

namespace Assignment_3.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        
        public async Task<ActionResult> Index()
        {
            var viewModel = new ReportsIVM
            {
                Reports = await GetArchivedReports()
            };
            return View(viewModel);
        }

        // Generating the reports parts
        [HttpPost]
        public async Task<ActionResult> Generate(string reportType, string startDate = null, string endDate = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate))
                start = DateTime.Parse(startDate);
            if (!string.IsNullOrEmpty(endDate))
                end = DateTime.Parse(endDate);

            var viewModel = new ReportsIVM
            {
                SelectedReportType = reportType,
                Reports = await GetArchivedReports()
            };

            if (reportType == "PopularProducts")
            {
                var query = db.order_items.AsQueryable();
                if (start.HasValue)
                    query = query.Where(o => o.orders.order_date >= start.Value);
                if (end.HasValue)
                    query = query.Where(o => o.orders.order_date <= end.Value);

                var data = await query
                    .GroupBy(oi => oi.products.product_name)
                    .Select(g => new { Product = g.Key, Count = g.Count() })
                    .ToListAsync();

                viewModel.PopularProducts = data.ToDictionary(x => x.Product, x => x.Count);
            }
            else if (reportType == "SalesFrequency")
            {
                var query = db.orders.AsQueryable();
                if (start.HasValue)
                    query = query.Where(o => o.order_date >= start.Value);
                if (end.HasValue)
                    query = query.Where(o => o.order_date <= end.Value);

                var data = await query
                    .GroupBy(o => DbFunctions.TruncateTime(o.order_date))
                    .Select(g => new { Date = g.Key.Value, Count = g.Count() })
                    .ToListAsync();

                viewModel.SalesFrequency = data.ToDictionary(x => x.Date.ToString("yyyy-MM-dd"), x => x.Count);
            }
            else if (reportType == "DurationAnalysis")
            {
                var query = db.orders.Where(o => o.shipped_date != null).AsQueryable();
                if (start.HasValue)
                    query = query.Where(o => o.order_date >= start.Value);
                if (end.HasValue)
                    query = query.Where(o => o.order_date <= end.Value);

                viewModel.DurationAnalysis = await query
                    .Select(o => DbFunctions.DiffDays(o.order_date, o.shipped_date))
                    .ToListAsync();
            }
            else if (reportType == "CustomerPerformance")
            {
                var query = db.orders.AsQueryable();
                if (start.HasValue)
                    query = query.Where(o => o.order_date >= start.Value);
                if (end.HasValue)
                    query = query.Where(o => o.order_date <= end.Value);

                var data = await query
                    .GroupBy(o => o.customers.first_name + " " + o.customers.last_name)
                    .Select(g => new { Customer = g.Key, Count = g.Count() })
                    .ToListAsync();

                viewModel.CustomerPerformance = data.ToDictionary(x => x.Customer, x => x.Count);
            }
            else if (reportType == "StaffPerformance")
            {
                var query = db.order_items.AsQueryable();
                if (start.HasValue)
                    query = query.Where(o => o.orders.order_date >= start.Value);
                if (end.HasValue)
                    query = query.Where(o => o.orders.order_date <= end.Value);

                var data = await query
                    .GroupBy(o => o.orders.staffs.first_name + " " + o.orders.staffs.last_name)
                    .Select(g => new { Staff = g.Key, Count = g.Count() })
                    .ToListAsync();

                viewModel.StaffPerformance = data.ToDictionary(x => x.Staff, x => x.Count);
            }

            return View("Index", viewModel);
        }

        // Saving the report
        [HttpPost]
        public async Task<ActionResult> SaveReport(string fileName, string fileType, string description)
        {
            string folderPath = Server.MapPath("~/App_Data/Reports");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, $"{fileName}.{fileType}");

            var reportData = new
            {
                Title = fileName,
                GeneratedOn = DateTime.Now,
                Description = description
            };

            string content = "";

            switch (fileType.ToLower())
            {
                case "json":
                    content = JsonConvert.SerializeObject(reportData, Formatting.Indented);
                    break;
                case "csv":
                    content = "Title,GeneratedOn,Description\n";
                    content += $"{reportData.Title},{reportData.GeneratedOn},{reportData.Description}";
                    break;
                default:
                    content = $"Report Name: {reportData.Title}\nGenerated On: {reportData.GeneratedOn}\nDescription: {reportData.Description}";
                    break;
            }

            await Task.Run(() => System.IO.File.WriteAllText(filePath, content));

            TempData["Message"] = "✅ Report saved successfully.";
            return RedirectToAction("Index");
        }

       //The dowmloading part
        public ActionResult Download(string fileName)
        {
            string path = Server.MapPath("~/App_Data/Reports/" + fileName);
            if (!System.IO.File.Exists(path))
                return HttpNotFound();

            byte[] fileBytes = System.IO.File.ReadAllBytes(path);
            return File(fileBytes, "application/octet-stream", fileName);
        }

        // The deleting section
        public ActionResult DeleteFile(string fileName)
        {
            string path = Server.MapPath("~/App_Data/Reports/" + fileName);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            TempData["Message"] = " Report deleted.";
            return RedirectToAction("Index");
        }

       
        private async Task<List<string>> GetArchivedReports()
        {
            string folderPath = Server.MapPath("~/App_Data/Reports");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var files = Directory.GetFiles(folderPath)
                .Select(Path.GetFileName)
                .ToList();

            return await Task.FromResult(files);
        }
    }
}
