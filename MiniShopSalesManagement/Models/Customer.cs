using System;

namespace MiniShopSalesManagement.Models
{
    /// <summary>
    /// Represents a single customer.
    /// </summary>
    public class Customer
    {
        private int field;

        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public Customer()
        {
            CustomerId = string.Empty;
            CustomerName = string.Empty;
            Gender = string.Empty;
            Phone = string.Empty;
            Address = string.Empty;
        }

        public Customer(string customerId, string customerName, string gender, string phone, string address)
        {
            CustomerId = customerId;
            CustomerName = customerName;
            Gender = gender;
            Phone = phone;
            Address = address;
        }
    }
}
