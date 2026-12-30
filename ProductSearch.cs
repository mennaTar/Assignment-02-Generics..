
using ShopMaster.Models;

namespace ShopMaster.Services
{
    public static class ProductSearch
    {
        #region Task 01 : Smart Product Search

        // Func<Product, bool>: takes a product and returns true/false. so the caller chooses the filter

        // The caller supplies the condition, so new filters never require changing this method.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
        {
            List<Product> result = new List<Product>();
            
            foreach (Product product in products)
            {
                if (condition(product))
                    result.Add(product);
            }

            return result;
        }

        #endregion
    }
}
