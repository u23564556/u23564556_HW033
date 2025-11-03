using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23564556_HW033.Models
{
    public class TopProductReport
    {
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class StaffPerformanceReport
    {
        public string StaffName { get; set; }
        public string StoreName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class SalesByBrandReport
    {
        public string BrandName { get; set; }
        public decimal TotalSales { get; set; }
        public int TotalProducts { get; set; }
    }
}