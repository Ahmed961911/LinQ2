using System.Collections.Generic;
using static ConsoleApp1.ListGenerator;


namespace ConsoleApp1
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators


            #region Question_1


            //var result = ProductList.First(p=>p.UnitsInStock == 0);

            //Console.Write(result);

            #endregion

            #region Question_2


            //Null is returned by using "first or defaul" if we use only "first" itwill throw exception

            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);

            #endregion

            #region Question_3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Where((n) => n > 5).Order().ToList()[1];

            //Console.WriteLine(result);


            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Question_1

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int oddnumb = Arr.Where(n=>n%2 !=0).Count();
            //Console.WriteLine(oddnumb);
            #endregion

            #region Question_2
            //var customerOrderCounts = CustomerList
            //   .Select(c => new
            //   {
            //       Customer = c.CustomerName,
            //       OrderCount = c.Orders.Count()
            //   });

            //foreach (var customer in customerOrderCounts) { Console.WriteLine(customer); }
            #endregion

            #region Question_3

            //var CategoriesProducts = from p in ProductList
            //                         group p by p.Category
            //                         into productGroup
            //                         select new
            //                         {
            //                             Category = productGroup.Key,
            //                             Count = productGroup.Count(),

            //                         };

            //foreach (var p in CategoriesProducts) { Console.WriteLine(p); }


            #endregion

            #region Question_4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //Console.WriteLine(result);
            #endregion

            #region Question_5
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.Sum(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_6
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.MinBy(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_7
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.MaxBy(w => w.Length).Length;
            //Console.WriteLine(result);
            #endregion

            #region Question_8
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.Average(w => w.Length);
            //Console.WriteLine(result);
            #endregion

            #region Question_9

            //var CategoriesProducts = from p in ProductList
            //                         group p by p.Category
            //                         into groupProduct
            //                         select new
            //                         {
            //                             Category = groupProduct.Key,
            //                             ProductsInStock = groupProduct.Sum(g => g.UnitsInStock),
            //                         };

            //foreach (var p in CategoriesProducts) { Console.WriteLine(p); }
            #endregion

            #region Question_10


            //var SheapestProducts = from p in ProductList
            //                       group p by p.Category
            //                         into groupProduct
            //                       select new
            //                       {
            //                           Category = groupProduct.Key,
            //                           ProductPrice = groupProduct.Select(g => g.UnitPrice).Min(),
            //                       };

            //foreach (var p in SheapestProducts) { Console.WriteLine(p); }


            #endregion

            #region Question_11
            //var chepeast = from p in ProductList
            //               group p by p.Category into c 
            //               let MinPrice = c.Min(p=>p.UnitPrice)
            //               select new
            //               {
            //                   Category = c.Key,
            //                   CheapestProduct = c.FirstOrDefault(p => p.UnitPrice == MinPrice)
            //               };


            //foreach (var p in chepeast) { Console.WriteLine(p); }
            #endregion

            #region Question_12
            //var ExpProducts = from p in ProductList
            //                       group p by p.Category
            //             into groupProduct
            //                       select new
            //                       {
            //                           Category = groupProduct.Key,
            //                           ProductPrice = groupProduct.Select(g => g.UnitPrice).Max(),
            //                       };

            //foreach (var p in ExpProducts) { Console.WriteLine(p); }
            #endregion

            #region Question_13
            //var Expensive = from p in ProductList
            //               group p by p.Category into c
            //               let MaxPrice = c.Max(p => p.UnitPrice)
            //               select new
            //               {
            //                   Category = c.Key,
            //                   CheapestProduct = c.FirstOrDefault(p => p.UnitPrice == MaxPrice)
            //               };


            //foreach (var p in Expensive) { Console.WriteLine(p); }
            #endregion

            #region Question_14
            //var AvgProducts = from p in ProductList
            //                  group p by p.Category
            //              into groupProduct
            //                  select new
            //                  {
            //                      Category = groupProduct.Key,
            //                      ProductPrice = groupProduct.Select(g => g.UnitPrice).Average(),
            //                  };

            //foreach (var p in AvgProducts) { Console.WriteLine(p); }
            #endregion

            #endregion

            #region LINQ - Set Operators

            #region Question_1

            //var result = ProductList.Select(p => p.Category).Distinct();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question_2
            //var seq01 = ProductList.Select(p => p.ProductName[0]);
            //var seq02 = CustomerList.Select(c => c.CustomerName[0]);

            //var result = seq01.Concat(seq02);

            //var uniqueChar = result.Distinct();

            //foreach (var item in uniqueChar)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_3
            //var seq01 = ProductList.Select(p => p.ProductName[0]);
            //var seq02 = CustomerList.Select(c => c.CustomerName[0]);


            //var commonChar = seq01.Intersect(seq02);

            //foreach (var item in commonChar)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_4

            //var seq01 = ProductList.Select(p => p.ProductName[0]);
            //var seq02 = CustomerList.Select(c => c.CustomerName[0]);


            //var DiffChar = seq01.Except(seq02);

            //foreach (var item in DiffChar)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question_5
            //var seq01 = ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length-3));
            //var seq02 = CustomerList.Select(c => c.CustomerName.Substring(c.CustomerName.Length - 3));


            //var result = seq01.Concat(seq02);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion



            #endregion

            #region LINQ – Quantifiers

            #region Question_1
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //bool containsEI = words.Any(w => w.Contains("ei", StringComparison.OrdinalIgnoreCase));

            //if (containsEI)
            //{
            //    Console.WriteLine("There is at least one word contains the substring 'ei'.");
            //}
            //else
            //{
            //    Console.WriteLine("No words contain the substring 'ei'.");
            //}
            #endregion

            #region Question_2

            //var result = from p in ProductList
            //             group p by p.Category
            //             into g
            //             where g.Any(p => p.UnitsInStock == 0)
            //             select new
            //             {
            //                 category = g.Key,
            //                 Products = g.ToList()
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.category);
            //    foreach (var product in item.Products)
            //    {
            //        Console.WriteLine($"  - {product.ProductName} (Stock: {product.UnitsInStock})");
            //    }
            //}
            #endregion

            #region Question_3

            //var result = from p in ProductList
            //             group p by p.Category
            //                into g
            //             where g.All(p => p.UnitsInStock > 0)
            //             select new
            //             {
            //                 category = g.Key,
            //                 Products = g.ToList()
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.category);
            //    foreach (var product in item.Products)
            //    {
            //        Console.WriteLine($"  - {product.ProductName} (Stock: {product.UnitsInStock})");
            //    }
            //}
            #endregion



            #endregion

            #region LINQ – Grouping Operators

            #region Question_1

            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = from n in numbers
            //             group n by n % 5
            //             into g
            //             select new
            //             {
            //                 Remainder = g.Key,
            //                 numbers = g

            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Remainder of devision by five = {item.Remainder}: {string.Join(", ", item.numbers)}");
            //}
            #endregion

            #region Question_2
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = from w in words
            //             group w by char.ToLower(w[0])
            //             into g
            //             select new
            //             {
            //                 Letter = g.Key,
            //                 words = g
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Words starts with Letter {item.Letter}:");
            //    Console.WriteLine();
            //    Console.Write($" {string.Join(", ", item.words)}");
            //    Console.WriteLine();
            //    Console.WriteLine();


            //}

            #endregion

            #region Question_3
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr.Select(w => w.Trim())
            //                .GroupBy(w => w.ToCharArray(), new Comparer());

            //foreach (var item in result)
            //{
            //    Console.WriteLine($" {string.Join(", ", item)}");
            //    Console.WriteLine("................");
            //}
            #endregion



            #endregion

        }
    }
}