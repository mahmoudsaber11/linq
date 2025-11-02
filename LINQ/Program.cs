using ConsoleApp1322;
using LINQ;
using System;
using System.Runtime.Intrinsics.Arm;
using System.Threading;

namespace linq
{
    public record ProductSummary(string ProductName, string Category, decimal Price, int UnitsInStock, int TotalStockValue)
    {
   
    }

    internal class Program
    {
       

        static void Main(string[] args)
        {

            //q1
            /*
            var FilteredProducts = ListGenerator.ProductList
                .Where(p => p.UnitsInStock > 0);
            foreach (var product in FilteredProducts)
            {
                 Console.WriteLine(product);
            }
            

            // q2

            var FilteredProducts = ListGenerator.ProductList
                .Where(p => p.UnitPrice > 3.00m && p.UnitsInStock >0);

            foreach (var product in FilteredProducts)
            {
                Console.WriteLine(product);
            }
            

            // q3
            String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
               var  result = Arr
                .Select( (name ,index) => new { Name = name, Value = index })
                .Where(ar => ar.Name.Length < ar.Value);
            foreach (var item in result)
            {
                  Console.WriteLine(item);
            }
            
            // LINQ - Ordering Operators
            //q1
            var FilteredProducts = ListGenerator.ProductList
                .Select(p => p.Name);
            foreach (var product in FilteredProducts)
            {
                Console.WriteLine(product);
            }
            
            //q2

            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            
            var result = Arr
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
                {
                Console.WriteLine(item);
            }
            
            //q3
            var sortedProducts = ListGenerator.ProductList
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var product in sortedProducts)
            {
                Console.WriteLine(product);
            }
            
            //q4
            string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var result = Arr.
                OrderBy(s => s.Length)
                .ThenBy(s => s);
            foreach (var item in result)
                {
                Console.WriteLine(item);
            }
            //q5
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result = Arr
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ThenByDescending(s => s.Length);

            foreach (var item in result)
                Console.WriteLine(item);
            
            //q6
            var sortedProducts = ListGenerator.ProductList
                .OrderBy(p=>p.Category)
                .ThenByDescending(p=>p.UnitPrice);

            foreach (var product in sortedProducts)
                {
                Console.WriteLine(product);
            }
            //q7
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result = Arr
                .OrderBy(s => s.Length)
                .ThenByDescending(s => s , StringComparer.OrdinalIgnoreCase);
            
            //q8
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var filteredReversed = Arr
                .Where(s => s.Length > 1 && s[1] == 'i')
                .Reverse();
            foreach (var item in filteredReversed)
            {
                Console.WriteLine(item);

            }
            
            //LINQ – Transformation Operators
            //q1
            var productName = ListGenerator.ProductList
                .Select(p => p.Name);
            foreach (var name in productName)
            {
                Console.WriteLine(name);

            }
            
            //q2
            String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var result = words.
                Select(str => new
                {
                    Upper = str.ToUpper(),
                    Lower = str.ToLower(),
                });

            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
            
            //q3
            var products = ListGenerator.ProductList
                .Select(p => new
                {
                    Name = p.Name,
                    Category = p.Category,
                    Price = p.UnitPrice,
                });

            foreach (var product in products) { 
                Console.WriteLine(product);
            }
            
            //q4
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var result = arr.
                Select((value , index) => new
                {
                    Value = value,
                    Index = index,
                    IsMatch = value == index
                });
            foreach (var item in result)
                {
                Console.WriteLine(item);
            }
            
            //q5
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var pairs = 
                from a in numbersA
                from b in numbersB
                where a < b
                select new { A = a, B = b };
            foreach (var pair in pairs)
            {
                Console.WriteLine($"({pair.A}, {pair.B})");
            }
            
            
            var ordersProducts =
                ListGenerator.OrderList
                .Where(o => o.Total < 500.00m);
            foreach (var order in ordersProducts)
                {
                Console.WriteLine(order);
            }
            
            //q7
            var ordersProducts =
                ListGenerator.OrderList
                .Where(o => o.Date.Year >= 1998);

            foreach (var order in ordersProducts)
            {
                Console.WriteLine(order);
            }
            
            //q8
            var productSummaries =
                ListGenerator.ProductList
                .Select(p=> new ProductSummary(p.Name, p.Category, p.UnitPrice));

            foreach (var summary in productSummaries)
            {
                Console.WriteLine(summary);

            }
            
            //q9
            var dto = ListGenerator.ProductList
                .Select(p => p.ToDto());
            foreach (var item in dto)
                {
                Console.WriteLine(item);
            }
            
            //q10
            //q12
            var stortedProducts = ListGenerator.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice)
                .Select(p => new
                {
                    p.Name,
                    p.Category,
                    p.UnitPrice
                });

            foreach (var product in stortedProducts)
            {
                Console.WriteLine(product);
            }
            
            //q13
            var filteredProducts = ListGenerator.ProductList
                .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 10.00m);

            var calculatedProducts = ListGenerator.ProductList
                .Sum(p => p.UnitPrice * p.UnitsInStock);
            var filterProducts = ListGenerator.ProductList
                .OrderByDescending(p => p.UnitPrice)
                .ThenBy(p => p.Name);

            var projects = ListGenerator.ProductList
                .Select(p => new ProductSummary(
                    p.Name,
                   p.Category,
                 p.UnitPrice,
                  p.UnitsInStock,
                 (int)(p.UnitPrice * p.UnitsInStock)
                    )
              );
            
            //q14
            List<int> productIds = new List<int> { 1, 2, 3 ,4 ,5 };

            var selectedIds = ListGenerator.ProductList
                .Where(p => productIds.Contains((int)p.Id));
            foreach (var product in selectedIds)
            {
                Console.WriteLine(product);
            }
            var orders = ListGenerator.ProductList
                .OrderBy(p => p.Category)
                .ThenBy(p => p.Name);

            var projects = ListGenerator.ProductList
                .Select(p => new
                {
                    p.Name,
                    p.Category,
                    p.UnitPrice,
                    p.Id

                });
            
            //LINQ - Element Operators
            //q1
            var firstProduct = ListGenerator.ProductList
                .First();
          
           Console.WriteLine(firstProduct);
            
            var firstProductOrDefault = ListGenerator.ProductList
                .FirstOrDefault(p => p.UnitPrice >1000.00m);
            Console.WriteLine(firstProductOrDefault);

            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondElement = arr
                .Where(n => n > 5)
                .ElementAtOrDefault(1);
            Console.WriteLine(secondElement);
            
            //LINQ - Aggregate Operators
            //q1
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var countOddNumbers = arr.Count(n => n % 2 != 0);
            Console.WriteLine($"Count of odd numbers: {countOddNumbers}");
            
            //q2
            var countOrders = ListGenerator.CustomerList
                .Select(c => new
                {
                    c.Name,
                    OrderCount = c.Orders.Count()
                });
            foreach (var customer in countOrders)
            {
                Console.WriteLine(customer);
            }
            
            //q3
            var countProducts = (ListGenerator.ProductList ?? Enumerable.Empty<Product>())

                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    g.Key,
                    ProductCount = g?.Count() ?? 0,
                });
            foreach (var category in countProducts)
            {
                Console.WriteLine(category);
            }
            */
            //q4
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var sumOfNumbers = arr.Sum();
            //q5
            string[] words = { "apple", "banana", "cherry", "date", "fig", "grape" };
            var totalCharacters = words.Sum(w => w.Length);
            Console.WriteLine(totalCharacters);
            //q6
            var shortestWord = words.Min(w => w.Length);
            Console.WriteLine(shortestWord);
            //q7
            var longestWord = words.Max(w => w.Length);
            Console.WriteLine(longestWord);

            //q8
            var averageWordsLength = words.Average(w => w.Length);
            Console.WriteLine(averageWordsLength);

            //q9
            var totalStockValue = ListGenerator.ProductList
                .Sum(p => p.UnitPrice * p.UnitsInStock) ;
            Console.WriteLine(totalStockValue);

            //q10
            var cheapestPricesByCategory = ListGenerator.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    g.Key,
                    CheapestPrice = g.Min(p => p.UnitPrice)
                });
            //q12
            var mostExpensivePricesByCategory = ListGenerator.ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        MostExpensivePrice = g.Max(p => p.UnitPrice)
    })
    .ToList();
            //q13
            var mostExpensivePriceInCategory = ListGenerator.ProductList
                .GroupBy(p => p.Category)
                .Select(p => new
                {
                    Category = p.Key,
                    MostExpensivePrice = p.Min(p => p.UnitPrice)
                });
            //q14
            var mostAveragePriceInCategory = ListGenerator.ProductList
                .GroupBy(p => p.Category)
                .Select(p => new
                {
                    Category = p.Key,
                    MostExpensivePrice = p.Average(p => p.UnitPrice)
                });





        }
    }
}