namespace MiniShopSalesManagement.Data
{
    /// <summary>
    /// Holds the SQL Server connection string used by DataStore.
    ///
    /// EDIT ConnectionString BELOW to match your SQL Server instance
    /// before running the app. A few common examples are shown.
    /// </summary>
    public static class DatabaseConfig
    {
        // --- Local SQL Server Express, Windows Authentication (most common for a school/PC setup) ---
        public const string ConnectionString =
    @"Server=DESKTOP-QGJS5GD\sqlexpress;Database=MiniShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // --- Full SQL Server on the same machine, Windows Authentication ---
        // public const string ConnectionString =
        //     @"Server=.;Database=MiniShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // --- SQL Server with a username/password (SQL Authentication) ---
        // public const string ConnectionString =
        //     @"Server=YOUR_SERVER_NAME;Database=MiniShopDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;";

        // --- Remote SQL Server (e.g. Azure SQL) ---
        // public const string ConnectionString =
        //     @"Server=tcp:yourserver.database.windows.net,1433;Database=MiniShopDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;";
    }
}
