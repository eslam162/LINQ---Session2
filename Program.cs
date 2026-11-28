using Linq_assignment2.Models;
using Linq_assignment2.DataSources;

namespace Linq_assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //===========================Q1==========================

            var q1 = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var item in q1)
            {
                Console.WriteLine(item.ProductName + " " + item.UnitPrice);
            }



            //===========================Q1==========================

            Console.WriteLine("====================================="); //serparator

            var page = 2;
            var size = 5;

            var q2 = Source.ProductList.Skip((page - 1) * size).Take(size);

            foreach (var item in q2)
            {
                Console.WriteLine(item.ProductName + " " + item.UnitPrice);
            }

            //===========================Q3==========================

            Console.WriteLine("====================================="); //serparator

            var q3 = Source.ProductList.OrderBy(p => p.UnitPrice).Where(p => p.UnitPrice < 25);

            foreach (var item in q3)
            {
                Console.WriteLine(item.ProductName + " " + item.UnitPrice);
            }
            ;


            //===========================Q4==========================

            Console.WriteLine("====================================="); //serparator

            var q4 = Source.ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);

            Console.WriteLine("All seafood products are in stock: " + q4);


            //===========================Q5==========================

            Console.WriteLine("====================================="); //serparator

            var q5 = Source.ProductList.Select(p => p.ProductID).Contains(9);

            Console.WriteLine("Product with ID 9 exists: " + q5);

            //===========================Q6==========================

            Console.WriteLine("====================================="); //serparator

            var q6 = Source.ProductList.GroupBy(p => p.Category);

            foreach (var group in q6)
            {
                Console.WriteLine("Category: " + group.Key + " (" + group.Count() + " products)");
            }

            //===========================Q7==========================

            Console.WriteLine("====================================="); //serparator

            var q7 = Source.ProductList.GroupBy(p => p.Category);

            foreach (var group in q7)
            {
                Console.WriteLine("Category: " + group.Key);
                foreach (var product in group)
                {
                    Console.WriteLine(" - " + product.ProductName);
                }
            }

            //===========================Q8==========================

            Console.WriteLine("====================================="); //serparator

            var q8 = Source.ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3);

            foreach (var group in q8)
            {
                Console.WriteLine("Category: " + group.Key + $" ({group.Count()} products)");
            }

            //===========================Q9==========================

            Console.WriteLine("====================================="); //serparator

            var q9 = from p in Source.CustomerList
                     group p by p.Country into g
                     select new
                     {
                         Country = g.Key,
                         count = g.Count(),
                         TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                     };

            foreach (var item in q9)
            {
                Console.WriteLine($"Country: {item.Country}, Customer Count: {item.count}, Total Order Value: {item.TotalOrderValue}");
            }


            //===========================Q10==========================

            Console.WriteLine("====================================="); //serparator

            var q10 = Source.ProductList.Sum(p => p.UnitsInStock);

            Console.WriteLine("Total Units in Stock: " + q10);


            //===========================Q11==========================

            Console.WriteLine("====================================="); //serparator

            var q11Max = Source.ProductList.Max(p => p.UnitPrice);
            var q11MIN = Source.ProductList.Min(p => p.UnitPrice);


            Console.WriteLine("Maximum Unit Price: " + q11Max);
            Console.WriteLine("Minimum Unit Price: " + q11MIN);


            //===========================Q12==========================

            Console.WriteLine("====================================="); //serparator

            var q12 = Source.ProductList.Select(p => p.Category).Distinct();

            foreach (var category in q12)
            {
                Console.WriteLine("Category: " + category);
            }

            //===========================Q13==========================

            Console.WriteLine("====================================="); //serparator

            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };

            int[] setB = { 3, 6, 9, 12, 15, 13 };


            var q13 = Source.ProductList.Select(p => p.ProductID).Intersect(setA).Except(setB);

            foreach (var productId in q13)
            {
                Console.WriteLine($"Product Name : {Source.ProductList.First(p => p.ProductID == productId).ProductName} /  Product ID: {productId}");
            }

            //===========================Q14==========================

            Console.WriteLine("====================================="); //serparator

            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };


            var q14 = list1.Select(list1 => list1.ToLower()).Except(list2.Select(list2 => list2.ToLower()));


            foreach (var country in q14)
            {
                Console.WriteLine("Country: " + country);
            }


            //===========================Q15==========================

            Console.WriteLine("====================================="); //serparator

            var q15 = Source.ProductList.ToDictionary(p => p.ProductID, p => p.ProductName);

            Console.WriteLine($"procuct name : {q15[18]}");


            //===========================Q16==========================

            Console.WriteLine("====================================="); //serparator

            var q16 = Source.ProductList.First(p => p.UnitPrice > 50);

            Console.WriteLine($"first product with price > 50: {q16.ProductName}");


            //===========================Q17==========================

            Console.WriteLine("====================================="); //serparator

            var q17 = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            if (q17 != null)
            {
                Console.WriteLine($"first product with price > 500: {q17.ProductName}");
            }
            else
            {
                Console.WriteLine("No product found with price > 500");
            }


            //===========================Q18==========================

            Console.WriteLine("====================================="); //serparator

            var q18 = Enumerable.Range(1, 10).Select(i => i * 7);

            foreach (var number in q18)
            {
                Console.WriteLine(number);
            }

            //===========================Q19==========================

            Console.WriteLine("====================================="); //serparator

            var q19 = Enumerable.Range(1, 30).Where(i => i % 2 == 0);

            Console.WriteLine("Even numbers from 1 to 30:");

            foreach (var isEven in q19)
            {
                Console.WriteLine(isEven);
            }

            //===========================Q20==========================

            Console.WriteLine("====================================="); //serparator

            var q20prod = Source.ProductList.Take(3);
            var q20cust = Source.CustomerList.Take(3);


            var q20 = q20prod.Zip(q20cust, (product, customer) => new
            {
                ProductName = product.ProductName,
                CustomerName = customer.CustomerName
            });

            foreach (var item in q20)
            {
                Console.WriteLine($"Product: {item.ProductName}, Customer: {item.CustomerName}");
            }


            //===========================Q21==========================

            Console.WriteLine("====================================="); //serparator


            var q21prod = Source.ProductList;
            var q21cust = Source.CustomerList;


            var q21 = q21prod.Zip(q21cust, (product, customer) => new
            {
                ProductName = product.ProductName,
                CustomerName = customer.CustomerName
            });

            foreach (var item in q21)
            {
                Console.WriteLine($"Product {item.ProductName} sold to {item.CustomerName}");
            }




        }
    }
}
