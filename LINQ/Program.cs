namespace LINQ
{
    internal class Program
    {
        static void Main()
        {



            List<Product> products = new List<Product>
        {
            new Product { ProductName = "Apple", UnitsInStock = 0, UnitPrice = 1.20m },
            new Product { ProductName = "Banana", UnitsInStock = 10, UnitPrice = 2.50m },
            new Product { ProductName = "Cherry", UnitsInStock = 5, UnitPrice = 3.50m },
            new Product { ProductName = "Dates", UnitsInStock = 0, UnitPrice = 4.00m },
            new Product { ProductName = "Eggfruit", UnitsInStock = 20, UnitPrice = 5.00m }
        };
            #region LINQ - Restriction Operators
            #region q1Find all products that are out of stock.

            var outOfStock =
           from p in products
           where p.UnitsInStock == 0
           select p.ProductName;

            Console.WriteLine("Out of Stock:");
            foreach (var p in outOfStock)
            Console.WriteLine(p);
            #endregion
            #region q2
            var inStockExpensive =
            from p in products
            where p.UnitsInStock > 0 && p.UnitPrice > 3.00m
            select p.ProductName;

            Console.WriteLine("\nIn Stock and > 3.00:");
            foreach (var p in inStockExpensive)
            Console.WriteLine(p);
            #endregion
            #region Q3
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var shortDigits =
                from d in Arr.Select((name, index) => new { Name = name, Value = index })
                where d.Name.Length < d.Value
                select d;

            Console.WriteLine("\nDigits with shorter name than value:");
            foreach (var d in shortDigits)
            Console.WriteLine($"{d.Value} - {d.Name}");

            #endregion
            #endregion


            #region LINQ - Ordering Operators
            #region
            var sortedByName =
            from p in products
            orderby p.ProductName
            select p;
            #endregion
            #region
            string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var caseInsensitive =
            Arr1.OrderBy(word => word, StringComparer.OrdinalIgnoreCase);

            #endregion
            #region
            var sortedByStock =
            from p in products
            orderby p.UnitsInStock descending
            select p;

            #endregion
            #region
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var sortedDigits =
                from d in digits
                orderby d.Length, d
                select d;


            #endregion
            #region
            string[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var lengthThenCaseInsensitive =
                Arr2.OrderBy(w => w.Length)
                    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);


            #endregion
            #region
            var sortedByCategoryAndPrice =
            from p in products
            orderby p.Category, p.UnitPrice descending
            select p;


            #endregion
            #region
            var lengthThenDescCaseInsensitive =
            Arr2.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            #endregion
            #region
            string[] digits2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var withSecondLetterI =
                digits2.Where(d => d.Length > 1 && d[1] == 'i')
                       .Reverse();


            #endregion
            #endregion

            #region LINQ – Transformation Operators
            #region q1
            var productNames =
            from p in products
            select p.ProductName;

            #endregion
            #region q2
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var upperLower =
                from w in words
                select new { Upper = w.ToUpper(), Lower = w.ToLower() };

            foreach (var item in upperLower)
                Console.WriteLine($"{item.Upper} / {item.Lower}");


            #endregion
            #region q3
            var productInfo =
                from p in products
                select new { p.ProductName, Price = p.UnitPrice, p.UnitsInStock };

            #endregion


            #region q4
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var query =
                Arr3.Select((num1, index) => new
                {
                    Number = num1,
                    InPlace = (num1 == index)
                });

            Console.WriteLine("Number: In-place?");
            foreach (var item in query)
            {
                Console.WriteLine($"{item.Number}: {item.InPlace}");
            }



            #endregion
            #region q5
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var pairs =
                from a in numbersA
                from b in numbersB
                where a < b
                select new { A = a, B = b };

            Console.WriteLine("Pairs where a < b:");
            foreach (var pair in pairs)
            {
                Console.WriteLine($"{pair.A} is less than {pair.B}");
            }

            #endregion
            #region q6
            List<Order> orders = new List<Order>
        {
            new Order { OrderID = 1, Total = 250.00m, OrderDate = new DateTime(1997, 12, 31) },
            new Order { OrderID = 2, Total = 750.00m, OrderDate = new DateTime(1998, 5, 21) },
            new Order { OrderID = 3, Total = 100.00m, OrderDate = new DateTime(1999, 7, 14) },
            new Order { OrderID = 4, Total = 450.00m, OrderDate = new DateTime(2000, 2, 1) }
        };
            var smallOrders =
                       from o in orders
                       where o.Total < 500.00m
                       select o;

            Console.WriteLine("Orders with Total < 500:");
            foreach (var order in smallOrders)
            {
                Console.WriteLine($"OrderID: {order.OrderID}, Total: {order.Total}, Date: {order.OrderDate.ToShortDateString()}");
            }


            #endregion
            #region q7
            var recentOrders =
            from o in orders
            where o.OrderDate.Year >= 1998
            select o;
            Console.WriteLine("\nOrders from 1998 or later:");
            foreach (var order in recentOrders)
            {
                Console.WriteLine($"OrderID: {order.OrderID}, Total: {order.Total}, Date: {order.OrderDate.ToShortDateString()}");
            }

            #endregion
            #endregion
        }
    }
}
