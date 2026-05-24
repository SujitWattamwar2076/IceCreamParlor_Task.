using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace IceCreamSalesReport
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string data = @"Date,SKU,Unit Price,Quantity,Total Price
2019-01-01,Death by Chocolate,180,5,900
2019-01-01,Cake Fudge,150,1,150
2019-01-01,Cake Fudge,150,1,150
2019-01-01,Cake Fudge,150,3,450
2019-01-01,Death by Chocolate,180,1,180
2019-01-01,Vanilla Double Scoop,80,3,240
2019-01-01,Butterscotch Single Scoop,60,5,300
2019-01-01,Vanilla Single Scoop,50,5,250
2019-01-01,Cake Fudge,150,5,750
2019-01-01,Hot Chocolate Fudge,120,3,360
2019-01-01,Butterscotch Single Scoop,60,5,300
2019-01-01,Chocolate Europa Double Scoop,100,1,100
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Caramel Crunch Single Scoop,70,4,280
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Hot Chocolate Fudge,120,4,480
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Cafe Caramel,160,5,800
2019-01-01,Vanilla Double Scoop,80,4,320
2019-01-01,Butterscotch Single Scoop,60,3,180

2019-02-01,Butterscotch Single Scoop,60,3,180
2019-02-01,Vanilla Single Scoop,50,2,100
2019-02-01,Butterscotch Single Scoop,60,3,180
2019-02-01,Vanilla Double Scoop,80,1,80
2019-02-01,Death by Chocolate,180,2,360
2019-02-01,Cafe Caramel,160,2,320
2019-02-01,Pista Single Scoop,60,3,180
2019-02-01,Hot Chocolate Fudge,120,2,240
2019-02-01,Vanilla Single Scoop,50,3,150
2019-02-01,Vanilla Single Scoop,50,5,250
2019-02-01,Cake Fudge,150,1,150
2019-02-01,Vanilla Single Scoop,50,4,200
2019-02-01,Vanilla Double Scoop,80,3,240
2019-02-01,Cake Fudge,150,1,150
2019-02-01,Vanilla Double Scoop,80,5,400
2019-02-01,Hot Chocolate Fudge,120,5,600
2019-02-01,Vanilla Double Scoop,80,2,160
2019-02-01,Vanilla Double Scoop,80,3,240
2019-02-01,Hot Chocolate Fudge,120,5,600
2019-02-01,Cake Fudge,150,5,750

2019-03-01,Vanilla Single Scoop,50,5,250
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Pista Single Scoop,60,1,60
2019-03-01,Butterscotch Single Scoop,60,2,120
2019-03-01,Vanilla Double Scoop,80,1,80
2019-03-01,Cafe Caramel,160,1,160
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Trilogy,160,5,800
2019-03-01,Butterscotch Single Scoop,60,3,180
2019-03-01,Death by Chocolate,180,2,360
2019-03-01,Butterscotch Single Scoop,60,1,60
2019-03-01,Hot Chocolate Fudge,120,3,360
2019-03-01,Cake Fudge,150,2,300
2019-03-01,Cake Fudge,150,2,300
2019-03-01,Vanilla Single Scoop,50,4,100
2019-03-01,Cafe Caramel,160,0,160
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Cafe Caramel,160,5,800
2019-03-01,Almond Fudge,150,1,150
2019-03-01,Cake Fudge,150,1,150";

            string[] lines = data.Split('\n');

            List<SaleRecord> sales = new List<SaleRecord>();

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (line == "")
                {
                    continue;
                }

                string[] columns = line.Split(',');

                DateTime parsedDate;

                if (!DateTime.TryParse(columns[0], out parsedDate))
                {
                    Console.WriteLine("Invalid Date");
                    continue;
                }

                SaleRecord sale = new SaleRecord();

                sale.Date = parsedDate;
                sale.SKU = columns[1];
                sale.UnitPrice = Convert.ToDouble(columns[2]);
                sale.Quantity = Convert.ToInt32(columns[3]);
                sale.TotalPrice = Convert.ToDouble(columns[4]);

                ValidationHelper.IsValidRecord(sale);

                sales.Add(sale);
            }

            // 1. Total Sales

            double totalSales = 0;

            foreach (SaleRecord item in sales)
            {
                totalSales += item.TotalPrice;
            }

            Console.WriteLine("===== TOTAL SALES =====");
            Console.WriteLine(totalSales);

            // 2. Month Wise Sales

            Dictionary<string, double> monthSales =
                new Dictionary<string, double>();

            foreach (SaleRecord item in sales)
            {
                string month = item.Date.ToString("yyyy-MM");

                if (!monthSales.ContainsKey(month))
                {
                    monthSales[month] = 0;
                }

                monthSales[month] += item.TotalPrice;
            }

            Console.WriteLine();
            Console.WriteLine("===== MONTH WISE SALES =====");

            foreach (var item in monthSales)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            // 3. Most Popular Item Each Month

            Console.WriteLine();
            Console.WriteLine("===== MOST POPULAR ITEM =====");

            Dictionary<string, Dictionary<string, int>> popularItems =
                new Dictionary<string, Dictionary<string, int>>();

            foreach (SaleRecord item in sales)
            {
                string month = item.Date.ToString("yyyy-MM");

                if (!popularItems.ContainsKey(month))
                {
                    popularItems[month] =
                        new Dictionary<string, int>();
                }

                if (!popularItems[month].ContainsKey(item.SKU))
                {
                    popularItems[month][item.SKU] = 0;
                }

                popularItems[month][item.SKU] += item.Quantity;
            }

            foreach (var month in popularItems)
            {
                string topItem = "";
                int maxQty = 0;

                foreach (var sku in month.Value)
                {
                    if (sku.Value > maxQty)
                    {
                        maxQty = sku.Value;
                        topItem = sku.Key;
                    }
                }

                Console.WriteLine(month.Key +
                    " -> " + topItem +
                    " Quantity Sold: " + maxQty);
            }

            // 4. Highest Revenue Item

            Console.WriteLine();
            Console.WriteLine("===== HIGHEST REVENUE ITEM =====");

            Dictionary<string, Dictionary<string, double>> revenueMap =
                new Dictionary<string, Dictionary<string, double>>();

            foreach (SaleRecord item in sales)
            {
                string month = item.Date.ToString("yyyy-MM");

                if (!revenueMap.ContainsKey(month))
                {
                    revenueMap[month] =
                        new Dictionary<string, double>();
                }

                if (!revenueMap[month].ContainsKey(item.SKU))
                {
                    revenueMap[month][item.SKU] = 0;
                }

                revenueMap[month][item.SKU] += item.TotalPrice;
            }

            foreach (var month in revenueMap)
            {
                string topItem = "";
                double maxRevenue = 0;

                foreach (var sku in month.Value)
                {
                    if (sku.Value > maxRevenue)
                    {
                        maxRevenue = sku.Value;
                        topItem = sku.Key;
                    }
                }

                Console.WriteLine(month.Key +
                    " -> " + topItem +
                    " Revenue: " + maxRevenue);
            }

            // 5. Month To Month Growth %

            Console.WriteLine();
            Console.WriteLine("===== MONTH TO MONTH GROWTH =====");

            Dictionary<string, Dictionary<string, double>> itemGrowth =
                new Dictionary<string, Dictionary<string, double>>();

            foreach (SaleRecord item in sales)
            {
                if (!itemGrowth.ContainsKey(item.SKU))
                {
                    itemGrowth[item.SKU] =
                        new Dictionary<string, double>();
                }

                string month = item.Date.ToString("yyyy-MM");

                if (!itemGrowth[item.SKU].ContainsKey(month))
                {
                    itemGrowth[item.SKU][month] = 0;
                }

                itemGrowth[item.SKU][month] += item.TotalPrice;
            }

            foreach (var item in itemGrowth)
            {
                double previous = 0;

                foreach (var month in item.Value)
                {
                    if (previous != 0)
                    {
                        double growth =
                            ((month.Value - previous) / previous) * 100;

                        Console.WriteLine(item.Key +
                            " -> " +
                            month.Key +
                            " Growth: " +
                            growth.ToString("0.00") + "%");
                    }

                    previous = month.Value;
                }
            }

            Console.ReadLine();
        }
    }
}


/*

1) Most complex part:
The most complex part was calculating
month-to-month growth percentage because
we need previous month data comparison for every item.

2) Expected bug:
Date parsing or invalid numeric conversion may cause issues.
I would debug using validation and Console.WriteLine statements.

3) Performance:
Yes. The solution uses dictionaries and single-pass loops,
so it can handle large datasets efficiently.

*/
