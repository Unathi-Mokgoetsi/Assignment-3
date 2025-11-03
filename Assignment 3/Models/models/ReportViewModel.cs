using System;
using System.Collections.Generic;

namespace Assignment_3.Models
{
    public class ReportViewModel
    {
        public string ReportTitle { get; set; }

        // For charting
        public List<string> Labels { get; set; } = new List<string>();
        public List<int> Data { get; set; } = new List<int>();

        // Optional: detailed info for Popular Products
        public List<PopularProduct> PopularProducts { get; set; } = new List<PopularProduct>();

        // Optional: detailed info for Sales Frequency
        public List<SalesFrequency> SalesData { get; set; } = new List<SalesFrequency>();
    }

    public class PopularProduct
    {
        public string ProductName { get; set; }
        public int UnitsSold { get; set; }
    }

    public class SalesFrequency
    {
        public string Period { get; set; }  // e.g., "Nov 2025"
        public int UnitsSold { get; set; }
    }
}
