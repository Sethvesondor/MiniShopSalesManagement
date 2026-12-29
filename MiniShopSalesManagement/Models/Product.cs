using System;

namespace MiniShopSalesManagement.Models
{
    /// <summary>
    /// Represents a single product in the shop inventory.
    /// </summary>
    public class Product
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public Product()
        {
            ProductId = string.Empty;
            ProductName = string.Empty;
            Category = string.Empty;
            Price = 0m;
            Stock = 0;
        }

        public Product(string productId, string productName, string category, decimal price, int stock)
        {
            ProductId = productId;
            ProductName = productName;
            Category = category;
            Price = price;
            Stock = stock;
        }
    }
}
