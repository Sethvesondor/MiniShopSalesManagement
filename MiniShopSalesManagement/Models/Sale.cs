using System;

namespace MiniShopSalesManagement.Models
{
    /// <summary>
    /// Represents a single sales transaction record (one product per sale row).
    /// </summary>
    public class Sale
    {
        public string SaleId { get; set; }
        public DateTime SaleDate { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }

        public Customer Customer
        {
            get => default;
            set
            {
            }
        }

        public Product Product
        {
            get => default;
            set
            {
            }
        }

        public Sale()
        {
            SaleId = string.Empty;
            SaleDate = DateTime.Now;
            CustomerId = string.Empty;
            CustomerName = string.Empty;
            ProductId = string.Empty;
            ProductName = string.Empty;
            Quantity = 0;
            UnitPrice = 0m;
            Total = 0m;
        }
    }
}
