using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using MiniShopSalesManagement.Models;

namespace MiniShopSalesManagement.Data
{
    /// <summary>
    /// Static data store shared across all forms. Data is kept in memory
    /// in BindingList collections (so DataGridViews update automatically)
    /// and is persisted to a SQL Server database (see DatabaseConfig.cs
    /// for the connection string, and SQL/CreateDatabase.sql to create
    /// the database and tables).
    ///
    /// The public methods (LoadAll, SaveProducts, SaveCustomers, SaveSales,
    /// GenerateNextXxxId) keep the exact same names and signatures as the
    /// original JSON-file version, so none of the Form code needed to change.
    /// </summary>
    public static class DataStore
    {
        public static BindingList<Product> Products { get; private set; } = new BindingList<Product>();
        public static BindingList<Customer> Customers { get; private set; } = new BindingList<Customer>();
        public static BindingList<Sale> Sales { get; private set; } = new BindingList<Sale>();

        private static string ConnectionString => DatabaseConfig.ConnectionString;

        /// <summary>
        /// Loads all data from SQL Server. Call once when the application starts.
        /// </summary>
        public static void LoadAll()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    Products = new BindingList<Product>(LoadProducts(connection));
                    Customers = new BindingList<Customer>(LoadCustomers(connection));
                    Sales = new BindingList<Sale>(LoadSales(connection));
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not connect to the SQL Server database.\n\n" +
                    "Please check:\n" +
                    " - SQL Server is running\n" +
                    " - The connection string in Data\\DatabaseConfig.cs is correct\n" +
                    " - The MiniShopDB database exists (run SQL\\CreateDatabase.sql)\n\n" +
                    "Details: " + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Fall back to empty in-memory lists so the app can still open.
                Products = new BindingList<Product>();
                Customers = new BindingList<Customer>();
                Sales = new BindingList<Sale>();
            }
        }

        private static List<Product> LoadProducts(SqlConnection connection)
        {
            var list = new List<Product>();
            const string sql = "SELECT ProductId, ProductName, Category, Price, Stock FROM dbo.Products ORDER BY ProductId;";

            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Product(
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        reader.GetDecimal(3),
                        reader.GetInt32(4)));
                }
            }
            return list;
        }

        private static List<Customer> LoadCustomers(SqlConnection connection)
        {
            var list = new List<Customer>();
            const string sql = "SELECT CustomerId, CustomerName, Gender, Phone, Address FROM dbo.Customers ORDER BY CustomerId;";

            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Customer(
                        reader.GetString(0),
                        reader.GetString(1),
                        reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        reader.IsDBNull(4) ? string.Empty : reader.GetString(4)));
                }
            }
            return list;
        }

        private static List<Sale> LoadSales(SqlConnection connection)
        {
            var list = new List<Sale>();
            const string sql = @"SELECT SaleId, SaleDate, CustomerId, CustomerName, ProductId, ProductName,
                                         Quantity, UnitPrice, Total
                                  FROM dbo.Sales ORDER BY SaleId;";

            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new Sale
                    {
                        SaleId = reader.GetString(0),
                        SaleDate = reader.GetDateTime(1),
                        CustomerId = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        CustomerName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        ProductId = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        ProductName = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        Quantity = reader.GetInt32(6),
                        UnitPrice = reader.GetDecimal(7),
                        Total = reader.GetDecimal(8)
                    });
                }
            }
            return list;
        }

        /// <summary>
        /// Saves the whole Products collection back to SQL Server. Simplest
        /// reliable approach for a dataset this size: sync the table to
        /// exactly match what's in memory (delete rows that were removed,
        /// upsert everything else) inside one transaction.
        /// </summary>
        public static void SaveProducts()
        {
            RunInTransaction((connection, transaction) =>
            {
                var ids = Products.Select(p => p.ProductId).ToList();
                DeleteMissing(connection, transaction, "Products", "ProductId", ids);

                const string upsert = @"
MERGE dbo.Products AS target
USING (SELECT @ProductId AS ProductId) AS src
ON target.ProductId = src.ProductId
WHEN MATCHED THEN
    UPDATE SET ProductName = @ProductName, Category = @Category, Price = @Price, Stock = @Stock
WHEN NOT MATCHED THEN
    INSERT (ProductId, ProductName, Category, Price, Stock)
    VALUES (@ProductId, @ProductName, @Category, @Price, @Stock);";

                foreach (var p in Products)
                {
                    using (var command = new SqlCommand(upsert, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ProductId", p.ProductId);
                        command.Parameters.AddWithValue("@ProductName", p.ProductName ?? string.Empty);
                        command.Parameters.AddWithValue("@Category", (object)p.Category ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Price", p.Price);
                        command.Parameters.AddWithValue("@Stock", p.Stock);
                        command.ExecuteNonQuery();
                    }
                }
            });
        }

        public static void SaveCustomers()
        {
            RunInTransaction((connection, transaction) =>
            {
                var ids = Customers.Select(c => c.CustomerId).ToList();
                DeleteMissing(connection, transaction, "Customers", "CustomerId", ids);

                const string upsert = @"
MERGE dbo.Customers AS target
USING (SELECT @CustomerId AS CustomerId) AS src
ON target.CustomerId = src.CustomerId
WHEN MATCHED THEN
    UPDATE SET CustomerName = @CustomerName, Gender = @Gender, Phone = @Phone, Address = @Address
WHEN NOT MATCHED THEN
    INSERT (CustomerId, CustomerName, Gender, Phone, Address)
    VALUES (@CustomerId, @CustomerName, @Gender, @Phone, @Address);";

                foreach (var c in Customers)
                {
                    using (var command = new SqlCommand(upsert, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@CustomerId", c.CustomerId);
                        command.Parameters.AddWithValue("@CustomerName", c.CustomerName ?? string.Empty);
                        command.Parameters.AddWithValue("@Gender", (object)c.Gender ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Phone", (object)c.Phone ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Address", (object)c.Address ?? DBNull.Value);
                        command.ExecuteNonQuery();
                    }
                }
            });
        }

        public static void SaveSales()
        {
            RunInTransaction((connection, transaction) =>
            {
                var ids = Sales.Select(s => s.SaleId).ToList();
                DeleteMissing(connection, transaction, "Sales", "SaleId", ids);

                const string upsert = @"
MERGE dbo.Sales AS target
USING (SELECT @SaleId AS SaleId) AS src
ON target.SaleId = src.SaleId
WHEN MATCHED THEN
    UPDATE SET SaleDate = @SaleDate, CustomerId = @CustomerId, CustomerName = @CustomerName,
               ProductId = @ProductId, ProductName = @ProductName, Quantity = @Quantity,
               UnitPrice = @UnitPrice, Total = @Total
WHEN NOT MATCHED THEN
    INSERT (SaleId, SaleDate, CustomerId, CustomerName, ProductId, ProductName, Quantity, UnitPrice, Total)
    VALUES (@SaleId, @SaleDate, @CustomerId, @CustomerName, @ProductId, @ProductName, @Quantity, @UnitPrice, @Total);";

                foreach (var s in Sales)
                {
                    using (var command = new SqlCommand(upsert, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@SaleId", s.SaleId);
                        command.Parameters.AddWithValue("@SaleDate", s.SaleDate);
                        command.Parameters.AddWithValue("@CustomerId", (object)s.CustomerId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@CustomerName", (object)s.CustomerName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ProductId", (object)s.ProductId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@ProductName", (object)s.ProductName ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Quantity", s.Quantity);
                        command.Parameters.AddWithValue("@UnitPrice", s.UnitPrice);
                        command.Parameters.AddWithValue("@Total", s.Total);
                        command.ExecuteNonQuery();
                    }
                }
            });
        }

        private static void DeleteMissing(SqlConnection connection, SqlTransaction transaction,
            string table, string idColumn, List<string> keepIds)
        {
            // Delete any row in the table whose id is no longer in the in-memory list.
            string sql = $"DELETE FROM dbo.{table} WHERE {idColumn} NOT IN (SELECT value FROM STRING_SPLIT(@KeepIds, ','))";
            string keepIdsCsv = keepIds.Count > 0 ? string.Join(",", keepIds) : string.Empty;

            using (var command = new SqlCommand(sql, connection, transaction))
            {
                // STRING_SPLIT returns nothing useful for an empty string, so guard that case.
                if (string.IsNullOrEmpty(keepIdsCsv))
                {
                    command.CommandText = $"DELETE FROM dbo.{table};";
                }
                else
                {
                    command.Parameters.AddWithValue("@KeepIds", keepIdsCsv);
                }
                command.ExecuteNonQuery();
            }
        }

        private static void RunInTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            action(connection, transaction);
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not save changes to the SQL Server database.\n\nDetails: " + ex.Message,
                    "Database Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Generates the next sequential ID for a given prefix, e.g. "P004",
        /// "C0003", "S0001", based on the highest existing numeric suffix.
        /// </summary>
        public static string GenerateNextId(string prefix, IEnumerable<string> existingIds, int digits)
        {
            int max = 0;
            foreach (string id in existingIds)
            {
                if (!string.IsNullOrEmpty(id) && id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    string suffix = id.Substring(prefix.Length);
                    if (int.TryParse(suffix, out int number))
                    {
                        if (number > max)
                        {
                            max = number;
                        }
                    }
                }
            }

            int next = max + 1;
            return prefix + next.ToString(new string('0', digits));
        }

        public static string GenerateNextProductId() =>
            GenerateNextId("P", Products.Select(p => p.ProductId), 3);

        public static string GenerateNextCustomerId() =>
            GenerateNextId("C", Customers.Select(c => c.CustomerId), 4);

        public static string GenerateNextSaleId() =>
            GenerateNextId("S", Sales.Select(s => s.SaleId), 4);
    }
}
