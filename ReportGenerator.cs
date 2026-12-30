
using ShopMaster.Models;

namespace ShopMaster.Services
{
    public static class ReportGenerator
    {
        #region Task 03.1 : Print Reports

        // Action<Product>: takes a product and returns nothing.
        // Used because the caller only needs to DO something (print) with each product.
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
                action(product);
        }

        #endregion

        #region Task 03.2 : Transform Products

        // Func<Product, TResult>: takes a product and RETURNS a new value.
        // The generic TResult lets the caller transform a product into any type.
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
        {
            List<TResult> result = new List<TResult>();

            foreach (Product product in products)
                result.Add(transform(product));

            return result;
        }

        #endregion

        #region Task 03.3 : Filter Products

        // Predicate<Product>: a built-in delegate made for conditions (always returns bool).
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (match(product))
                    result.Add(product);
            }

            return result;
        }

        #endregion
    }
}
