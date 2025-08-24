namespace Route_CSharp_Linq_S1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productList = ListGenerators.ProductList;
            var customerList = ListGenerators.CustomerList;

            #region Restriction Operators
            Console.WriteLine("=== Restriction Operators ===");

            // 1) Out of stock
            var outOfStock = productList.Where(p => p.UnitsInStock == 0);
            Console.WriteLine("Out of stock: " + string.Join(", ", outOfStock.Select(p => p.ProductName)));

            // 2) In stock & price > 3
            var expensive = productList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            Console.WriteLine("In stock > 3$: " + string.Join(", ", expensive.Select(p => p.ProductName)));

            // 3) Digits shorter than value
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var shorter = digits.Select((d, i) => new { d, i })
                                .Where(x => x.d.Length < x.i)
                                .Select(x => x.d);
            Console.WriteLine("Digits shorter: " + string.Join(", ", shorter));
            #endregion

            #region Element Operators
            Console.WriteLine("\n=== Element Operators ===");

            var firstOut = productList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine("First out of stock: " + (firstOut?.ProductName ?? "None"));

            var expensiveProduct = productList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine("First >1000$: " + (expensiveProduct?.ProductName ?? "None"));

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondBig = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine("Second number >5: " + secondBig);
            #endregion

            #region Aggregate Operators
            Console.WriteLine("\n=== Aggregate Operators ===");

            int oddCount = numbers.Count(n => n % 2 == 1);
            Console.WriteLine("Odd count = " + oddCount);

            var custOrders = customerList.Select(c => new { c.CustomerID, Count = c.Orders.Count()});
            foreach (var co in custOrders)
                Console.WriteLine($"{co.CustomerID} has {co.Count} orders");

            var customerOrderCounts = customerList.Select(c => new { c.CustomerID, OrderCount = c.Orders.Count() });
            Console.WriteLine("Customers and their order counts:");
            foreach (var customer in customerOrderCounts)
            {
                Console.WriteLine($"   {customer.CustomerID}: {customer.OrderCount} orders");
            }
            Console.WriteLine("Sum of numbers = " + numbers.Sum());

            string filePath = "dictionary_english.txt";
            var words = File.ReadAllLines(filePath);

            Console.WriteLine("Chars total = " + words.Sum(w => w.Length));
            Console.WriteLine("Shortest = " + words.Min(w => w.Length));
            Console.WriteLine("Longest = " + words.Max(w => w.Length));
            Console.WriteLine("Average = " + words.Average(w => w.Length));
            #endregion

            #region Ordering Operators
            Console.WriteLine("\n=== Ordering Operators ===");

            var byName = productList.OrderBy(p => p.ProductName);
            Console.WriteLine("Products by name: " + string.Join(", ", byName.Take(5).Select(p => p.ProductName)));

            string[] arrWords = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var ciSorted = arrWords.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Words case-insensitive: " + string.Join(", ", ciSorted));

            var stockDesc = productList.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("Top stock: " + string.Join(", ", stockDesc.Take(3).Select(p => $"{p.ProductName}({p.UnitsInStock})")));

            var sortedDigits = digits.OrderBy(d => d.Length).ThenBy(d => d);
            Console.WriteLine("Digits sorted: " + string.Join(", ", sortedDigits));

            var sortedByLen = arrWords.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Words by len: " + string.Join(", ", sortedByLen));

            var catPrice = productList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            Console.WriteLine("By category+price: " + string.Join(", ", catPrice.Take(3).Select(p => p.ProductName)));

            var sortedDesc = arrWords.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Words len+desc: " + string.Join(", ", sortedDesc));

            var withI = digits.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            Console.WriteLine("Digits with 'i': " + string.Join(", ", withI));
            #endregion

            #region Transformation Operators
            Console.WriteLine("\n=== Transformation Operators ===");

            var names = productList.Select(p => p.ProductName);
            Console.WriteLine("Names: " + string.Join(", ", names.Take(5)));

            var upperLower = arrWords.Select(w => new { U = w.ToUpper(), L = w.ToLower() });
            foreach (var x in upperLower)
                Console.WriteLine($"{x.U} | {x.L}");

            var info = productList.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            foreach (var i in info.Take(3))
                Console.WriteLine($"{i.ProductName}({i.Category}) = {i.Price}");

            Console.WriteLine("Number: In-place?");
            for (int i = 0; i < numbers.Length; i++)
            {
                bool inPlace = (numbers[i] == i);
                Console.WriteLine($"{numbers[i]}: {inPlace}");
            }

            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            Console.WriteLine("Pairs where a < b:");

            foreach (int a in numbersA)
            {
                foreach (int b in numbersB)
                {
                    if (a < b)
                    {
                        Console.WriteLine($"{a} is less than {b}");
                    }
                }
            }

            var smallOrders = customerList.SelectMany(c => c.Orders).Where(o => o.Total < 500);
            Console.WriteLine("Orders <500: " + string.Join(", ", smallOrders.Take(3).Select(o => o.Total)));

            var after98 = customerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            foreach (var o in after98.Take(3))
                Console.WriteLine($"{o.OrderID} at {o.OrderDate:yyyy-MM-dd}");
            #endregion
        }
    }
}
