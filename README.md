# Mini Shop Sales Management System

A Windows Forms (C#, .NET 8) desktop application with three forms:

1. **Product Management** — Add / Update / Delete / Clear / Search products, shown in a `DataGridView`.
2. **Customer Management** — Add / Update / Delete / Clear / Search customers, shown in a `DataGridView`.
3. **Sales Management** — Select a customer and product, enter quantity, calculate subtotal/total,
   save the sale (this also reduces the product's stock automatically), and view sales history.

Data is stored in a **SQL Server** database (`MiniShopDB`) instead of local files, so records persist
between runs and can be shared across a network if needed.

## Requirements

- Windows 10/11
- Visual Studio 2022 (Community edition is fine) **or** the .NET 8 SDK
  - Download: https://dotnet.microsoft.com/download/dotnet/8.0
  - Make sure the ".NET desktop development" workload is installed if using Visual Studio.
- SQL Server (any edition works, including the free **SQL Server Express**:
  https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- SQL Server Management Studio (SSMS) is the easiest way to run the setup script:
  https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms

## Database setup (do this first, once)

1. Install SQL Server (Express is fine) if you don't already have it running.
2. Open `MiniShopSalesManagement/SQL/CreateDatabase.sql` in SQL Server Management Studio, connect
   to your SQL Server instance, and click **Execute**. This creates the `MiniShopDB` database with
   `Products`, `Customers`, and `Sales` tables, plus a couple of starter rows.
3. Open `MiniShopSalesManagement/Data/DatabaseConfig.cs` and check the `ConnectionString` matches
   your SQL Server instance name. The default assumes a local **SQL Server Express** install
   (`.\SQLEXPRESS`) with Windows Authentication — a few other common examples are commented out
   right below it (SQL login with username/password, remote server, Azure SQL, etc.).

## How to open and run it

### Option A — Visual Studio
1. Unzip this project anywhere on your computer.
2. Double-click `MiniShopSalesManagement.sln` to open it in Visual Studio.
3. Visual Studio will restore the `Microsoft.Data.SqlClient` NuGet package automatically on build
   (requires internet access the first time).
4. Press **F5** (or click **Start**) to build and run.

### Option B — Command line (with the .NET 8 SDK installed)
```
cd MiniShopSalesManagement
dotnet run --project MiniShopSalesManagement
```

## Project structure

```
MiniShopSalesManagement.sln
MiniShopSalesManagement/
  MiniShopSalesManagement.csproj
  Program.cs              -> application entry point
  MainForm.cs              -> main menu (opens the 3 forms below)
  Models/
    Product.cs
    Customer.cs
    Sale.cs
  Data/
    DataStore.cs            -> shared in-memory lists + SQL Server load/save + ID generation
    DatabaseConfig.cs       -> SQL Server connection string (edit this for your setup)
  SQL/
    CreateDatabase.sql      -> run this once in SSMS to create MiniShopDB + tables
  Forms/
    ProductForm.cs          -> Form 1: Product Management
    CustomerForm.cs         -> Form 2: Customer Management
    SalesForm.cs            -> Form 3: Sales Management
```

## Notes on behaviour

- IDs are generated automatically (e.g. `P001`, `C0001`, `S0001`) — you don't type them yourself.
- "Clear" resets the input fields and shows the full list again (cancels any active search).
- "Search Product" / "Search Customer" filters by ID or name (case-insensitive, partial match).
- In Sales Management, choosing a product automatically fills in the Unit Price and shows current
  stock; typing a Quantity automatically recalculates Subtotal/Total (the "Calculate Total" button
  also does this on demand). Saving a sale checks that enough stock is available and then reduces
  the product's stock by the quantity sold.
- Sample data (a few products and customers) is inserted by `SQL/CreateDatabase.sql` so the grids
  aren't empty on first run. To reset to a blank state, just re-run that script (it drops and
  recreates the tables).
- Every Add / Update / Delete in the app immediately writes through to the `MiniShopDB` database —
  there's no separate "save to database" step to remember.

## If something doesn't build or connect

This project was written carefully by hand and could not be compiled or run against a live SQL
Server in the sandbox it was created in (no Windows/.NET/SQL Server environment available there),
so please open it in Visual Studio and let me know immediately if you hit any build error or
database connection error — paste the exact error message (the app also shows a message box with
details if it can't reach the database) and it can be fixed right away.
