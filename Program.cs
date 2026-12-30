
using ShopMaster.Data;
using ShopMaster.Models;
using ShopMaster.Services;

namespace ShopMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = ProductCatalog.GetProducts();

            #region Task 01 : Smart Product Search

            // Each lambda is a Func<Product, bool> describing a different filter.
            // Action<Product> holds the shared print format so it isn't repeated.
            Action<Product> printWithStock = p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("--- Electronics ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics"), printWithStock);

            Console.WriteLine("\n--- Under $50 ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Price < 50), printWithStock);

            Console.WriteLine("\n--- In Stock ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Stock > 0), printWithStock);

            Console.WriteLine("\n--- Clothing Under $100 ---");
            ReportGenerator.PrintReport(
                ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100), printWithStock);

            #endregion

            #region Task 03 : Custom Report Generator

            #region Scenario 1 : Short Report

            // Action<Product>: print only, no return value.
            Console.WriteLine("\n--- Short Report ---");
            ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            #endregion

            #region Scenario 2 : Detailed Report

            // Same method, different Action<Product>, different format.
            Console.WriteLine("\n--- Detailed Report ---");
            ReportGenerator.PrintReport(catalog,
                p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            #endregion

            #region Scenario 3 : Summary List

            // Func<Product, string>: turns each product into a summary string.
            Console.WriteLine("\n--- Summary List ---");
            List<string> summaries = ReportGenerator.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

            foreach (string summary in summaries)
                Console.WriteLine(summary);

            #endregion

            #region Scenario 4 : Price Labels

            // Func<Product, string>: returns "Name: Label" based on the price.
            Console.WriteLine("\n--- Price Labels ---");
            List<string> labels = ReportGenerator.TransformProducts(catalog,
                p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");

            foreach (string label in labels)
                Console.WriteLine(label);

            #endregion

            #region Scenario 5 : Low-Stock Alert

            // Predicate<Product>: the condition for low stock.
            Console.WriteLine("\n--- Low-Stock Alert ---");
            List<Product> lowStock = ReportGenerator.FilterProducts(catalog, p => p.Stock < 20);

            ReportGenerator.PrintReport(lowStock,
                p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));

            #endregion

            #endregion
        }
    }
}
