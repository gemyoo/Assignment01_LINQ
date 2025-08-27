
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using sol;

namespace Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Assignment 01

            #region Element Operators
            // First, FirstOrDefault, Last, ElementAt, SingleOrDefault
            var products = ListGenerator.ProductList;
            Console.WriteLine("First product name: " + products.First().ProductName);
            var firstExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine("First expensive (>1000) exists? " + (firstExpensive != null));
            Console.WriteLine("Last product id: " + products.Last().ProductID);
            Console.WriteLine("ElementAt(2) product name: " + products.ElementAt(2).ProductName);
            var singleWithId1 = products.SingleOrDefault(p => p.ProductID == 1);
            Console.WriteLine("SingleOrDefault(ProductID==1) null? " + (singleWithId1 == null));
            #endregion

            #region Aggregate Operators
            // Count, Sum, Min, Max, Average, Aggregate
            Console.WriteLine("Total products: " + products.Count());
            Console.WriteLine("Sum units in stock: " + products.Sum(p => p.UnitsInStock));
            Console.WriteLine("Min price: " + products.Min(p => p.UnitPrice));
            Console.WriteLine("Max price: " + products.Max(p => p.UnitPrice));
            Console.WriteLine("Average price: " + Math.Round(products.Average(p => p.UnitPrice), 2));
            var nameConcat = products.Select(p => p.ProductName).Aggregate((acc, n) => acc + "," + n);
            Console.WriteLine("Names aggregated sample: " + nameConcat.Split(',')[0] + " ...");
            #endregion

            #region Ordering Operators
            // OrderBy, OrderByDescending, ThenBy
            var orderedByPriceThenName = products
                .OrderBy(p => p.UnitPrice)
                .ThenBy(p => p.ProductName)
                .ToList();
            Console.WriteLine("Cheapest: " + orderedByPriceThenName.First().ProductName);
            Console.WriteLine("Most Expensive: " + orderedByPriceThenName.Last().ProductName);

            var descByStock = products.OrderByDescending(p => p.UnitsInStock).ToList();
            Console.WriteLine("Top stock: " + descByStock.First().UnitsInStock);
            #endregion

            #region Transformation Operators
            // Select, SelectMany, Anonymous Types, ToDictionary
            var summaries = products.Select(p => new { p.ProductID, p.ProductName, p.UnitPrice });
            foreach (var s in summaries.Take(3))
                Console.WriteLine($"Summary: {s.ProductID} - {s.ProductName} - {s.UnitPrice}");

            var customers = ListGenerator.CustomerList;
            var allOrderIds = customers.SelectMany(c => c.Orders ?? new Order[0]).Select(o => o.OrderID);
            Console.WriteLine("Total orders: " + allOrderIds.Count());

            var dictById = products.ToDictionary(p => p.ProductID, p => p.ProductName);
            Console.WriteLine("Dictionary sample: id 1 -> " + (dictById.ContainsKey(1) ? dictById[1] : "N/A"));
            #endregion

            #region LINQ to XML - Customers.xml
            try
            {
                var xdoc = XDocument.Load("Customers.xml");
                var xmlCustomers = xdoc.Descendants("Customer")
                    .Select(x => new
                    {
                        ID = (string)x.Element("CustomerID"),
                        Name = (string)x.Element("CompanyName"),
                        City = (string)x.Element("City")
                    }).ToList();
                Console.WriteLine("XML customers count: " + xmlCustomers.Count);
                foreach (var c in xmlCustomers.Take(3))
                    Console.WriteLine($"XML: {c.ID} - {c.Name} - {c.City}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("XML load failed: " + ex.Message);
            }
            #endregion
        }
    }
}
