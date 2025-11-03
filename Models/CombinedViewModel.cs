using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u23564556_HW033.Models
{
    public class CombinedViewModel
    {
        public IEnumerable<staffs> Staffs { get; set; }
        public IEnumerable<customers> Customers { get; set; }
        public IEnumerable<products> Products { get; set; }
        public IEnumerable<brands> Brands { get; set; }
        public IEnumerable<categories> Categories { get; set; }
        public IEnumerable<stores> Stores { get; set; } 
    }
}