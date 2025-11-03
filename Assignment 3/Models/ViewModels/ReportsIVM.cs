using System;
using System.Collections.Generic;

namespace Assignment_3.Models.ViewModels
{
    public class ReportsIVM
    {
        public string SelectedReportType { get; set; }

        // Filters
        public string FilterType { get; set; } // "Month", "Week", "Custom"
        public string Month { get; set; }
        public DateTime? WeekStart { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Report Data
        public Dictionary<string, int> PopularProducts { get; set; }
        public Dictionary<string, int> SalesFrequency { get; set; }
        public List<int?> DurationAnalysis { get; set; }
        public Dictionary<string, int> CustomerPerformance { get; set; }
        public Dictionary<string, int> StaffPerformance { get; set; }

        // Archived reports
        public List<string> Reports { get; set; }
    }
}
