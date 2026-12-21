# Supermarket Management System

A C# **Windows Forms (.NET Framework 4.7.2)** desktop application built with **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlDataAdapter`, `DataSet`) and **SQL Server LocalDB**.

## Features

- **Login (`Form1`):** Authenticates users against `LoginTable` with a Show/Hide password toggle.
- **Main Menu (`MainForm`):** Central dashboard linking to every module and clean logout/exit handling.
- **Account Management (`AccountForm`):** Add accounts (auto-generated `UserID`), search by ID or username, update passwords, and delete accounts in `LoginTable`.
- **Manage Items (`ManageForm`):** Two-tab interface to record new items and search/update/delete existing items in `RecordTable`.
- **View Records (`ViewForm`):** Browse and filter inventory in a `DataGridView` by keyword or category using `SqlDataAdapter` + `DataSet`.
- **Sell / POS (`SellOrederForm`):** Look up items from `RecordTable`, validate stock, manage a cart, deduct sold quantities, and save orders to `OrdersTable`.
- **Sales & Inventory Reports (`ReportForm`):** View **Daily Sales**, **Sales by Date Range**, and **Low Stock Items** (`Quantity <= 10`) with live summary totals.

## Screenshots

### Login (`Form1`)
![Login Screen](docs/screenshots/01-login.png)

### Main Menu (`MainForm`)
![Main Menu](docs/screenshots/02-main-menu.png)

### Account Management (`AccountForm`)
![Account Management](docs/screenshots/03-account-management.png)

### Manage Items — Record Item (`ManageForm`)
![Manage Items - Record Item](docs/screenshots/04-manage-items-add.png)

### Manage Items — Update / Delete Item (`ManageForm`)
![Manage Items - Update / Delete Item](docs/screenshots/05-manage-items-update.png)

### View Inventory Records (`ViewForm`)
![View Inventory Records](docs/screenshots/06-view-records.png)

### Point of Sale / Sell Order (`SellOrederForm`)
![Sell Order / POS](docs/screenshots/07-sell-order.png)

### Sales & Inventory Reports (`ReportForm`)
![Sales and Inventory Reports](docs/screenshots/08-reports.png)

## Database Tables

Defined in `SupermarketManagementSystem/DatabaseSetup.sql`:

| Table | Purpose |
| :--- | :--- |
| `LoginTable` | `UserID` (auto IDENTITY), `Username`, `Password` |
| `RecordTable` | `ItemCode` (PK), `ItemName`, `ItemCategory`, `ItemBrand`, `ItemMeasurement`, `Quantity`, `UnitPrice` |
| `OrdersTable` | `OrderID` (auto IDENTITY), `OrderDate`, `ItemCode`, `ItemName`, `UnitPrice`, `Quantity`, `TotalAmount` |

## Setup on a New PC

1. Open `SupermarketManagementSystem.slnx` in Visual Studio (or `SupermarketManagementSystem/SupermarketManagementSystem.csproj` directly on older versions).
2. Because `.mdf` and `.ldf` files are ignored by `.gitignore`, create the local database once:
   - In **Solution Explorer**, right-click the `SupermarketManagementSystem` project → **Add → New Folder** → name it `Databases`.
   - Right-click `Databases` → **Add → New Item... → Data → Service-based Database** → name it `SupermarketDB.mdf`.
   - In **Server Explorer**, right-click `SupermarketDB.mdf` → **New Query**, paste the contents of `SupermarketManagementSystem/DatabaseSetup.sql`, and click **Execute**.
3. Verify the connection string in `SupermarketManagementSystem/App.config` matches your LocalDB instance (`(LocalDB)\MSSQLLocalDB` by default, or `(LocalDB)\v11.0` on older lab PCs).
4. Press **F5** to build and run.

## Default Login

- **Username:** `admin`
- **Password:** `admin`
