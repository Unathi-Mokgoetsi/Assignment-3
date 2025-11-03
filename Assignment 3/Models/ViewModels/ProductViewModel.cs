using System.Collections.Generic;
using Assignment_3.Models;

namespace Assignment_3.Controllers
{
    public class ProductViewModel
    {
        public List<products> Products { get; set; }

        public int? SelectedBrandId { get; set; }
        public int? SelectedCategoryId { get; set; }

        public List<brands> Brands { get; set; }
        public List<categories> Categories { get; set; }
    }
}
