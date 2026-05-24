using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCreamSalesReport
{
    internal class ValidationHelper
    {
        public static bool IsValidRecord(SaleRecord sale)
        {
            bool isValid = true;

            if ((sale.UnitPrice * sale.Quantity) != sale.TotalPrice)
            {
                Console.WriteLine("Invalid Total Price Calculation");
                isValid = false;
            }

            if (sale.Quantity < 1)
            {
                Console.WriteLine("Invalid Quantity");
                isValid = false;
            }

            if (sale.UnitPrice < 0)
            {
                Console.WriteLine("Invalid Unit Price");
                isValid = false;
            }

            if (sale.TotalPrice < 0)
            {
                Console.WriteLine("Invalid Total Price");
                isValid = false;
            }

            return isValid;
        }
    
    }
}
