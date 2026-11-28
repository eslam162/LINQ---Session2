using System;
using System.Collections.Generic;
using System.Text;

namespace Linq_assignment2.Models
{
    public class Product
    {
        public int ProductID { get; set; }

        public string ProductName { get; set; }

        public string Category {get; set;}

        public decimal UnitPrice { get; set; }

        public int UnitsInStock { get; set; }
    }
}
