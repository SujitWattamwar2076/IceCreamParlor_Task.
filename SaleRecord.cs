using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCreamSalesReport
{
  
        public class SaleRecord
        {
            public DateTime Date { get; set; }
            public string SKU { get; set; }
            public double UnitPrice { get; set; }
            public int Quantity { get; set; } = 0;
            public double TotalPrice { get; set; }
        }
    
}
