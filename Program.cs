using System.Threading;
using DemoG01.Data;
using static DemoG01.Data.ListGenerator;
namespace Linq1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //var outOfStock = ProductList.Where(p => p.UnitsInStock == 0);
            //foreach(var item in outOfStock)
            //{
            //    Console.WriteLine(item);
            //}

            //var morethan3 = ProductList.Where(p => p.UnitsInStock != 0 && p.UnitPrice > 3);
            //foreach (var item in morethan3)
            //{
            //    Console.WriteLine(item);
            //}

            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((e, i) => e.Length < i);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //--------------------------------------------

            //var result = ProductList.OrderBy(p => p.ProductName).Select(p=>p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(ele => ele.Length).ThenBy(ele => ele);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(e => e.Length).ThenByDescending(e => e, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //--------------------------------------------
            //var result = ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(word => new { lower=word.ToLower(),upper=word.ToUpper()});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = ProductList.Select(p => new { p.ProductName, Price = p.UnitPrice });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var Result=Arr.Select((e, i) => new { element = e, result = (i == e) });
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result = numbersA.SelectMany(a => numbersB, (a, b) => new { a, b }).Where(p=>p.a<p.b);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.a} < {item.b}");
            //}

            //var result = CustomerList.SelectMany(
            //    c => c.Orders.Where(o=>o.Total<500)
            //    );
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >=1998);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
