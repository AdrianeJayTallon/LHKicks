
# L&HKicks

**Inventory, Sales, and Point-of-Sale (POS) Management System**

L&HKicks is a Windows desktop application designed to simplify inventory management, sales transactions, and daily store operations for a footwear and apparel business. It is built using **C# (.NET Windows Forms)** with **MySQL (XAMPP)** as its database.

The system provides staff and administrators with a centralized platform for managing products, categories, size-based inventory, POS transactions, suppliers, expenses, attendance, and cash-on-hand records.

---

## Features

### 1. Sales and Point-of-Sale (POS)

- Category-based product browsing with search by product name or SKU.
- Shopping cart with quantity adjustment.
- Percentage-based discounts.
- Multiple payment methods:
  - Cash
  - E-wallet
  - Other
- Exact amount payment option.
- Real-time change and balance-due calculations.
- 80 mm thermal receipt generation.
- Receipt printing and exporting:
  - PDF
  - PNG
- Cash drawer management with:
  - Opening cash count (bills and coins).
  - Add cash functionality.
  - Manual cash reset.
  - Filterable Cash on Hand transaction log.

### 2. Products and Inventory Management

- Product catalog with product photos.
- Automatically generated SKU.
- Product cost and selling price management.
- Category management with product counts.
- Size-based inventory tracking.
- Stock IN and Stock OUT transactions.
- Damaged item tracking.
- Inventory returns (Inventory In / Inventory Out).
- Required receipt photo attachment for inventory returns.
- Built-in receipt photo viewer.
- Configurable stock status thresholds:
  - Good
  - Low
  - Critical
  - Out of Stock
- Configurable maximum product limit (Owner and Admin only).
- Product management options:
  - Archive
  - Restore
  - Soft Delete
  - Permanent Delete

### 3. Suppliers and Expenses

**Supplier Management**

- Supplier records and information.
- Track supplied products.
- Record delivered quantities.
- Track delivery dates and times.

**Expense Management**

- Expense tracking by category.
- Payment method recording.
- Receipt number tracking.
- Monthly expense totals.
- Yearly expense totals.

### 4. Users, Security, and Attendance

**User Management**

- Three user roles:
  - Admin
  - Owner
  - Staff
- Assignable tasks and permissions per user.
- Module-based access permissions:
  - View
  - Add
  - Update

**Security Features**

- Forced password change on first login.
- Password strength policy.
- Automatic account lockout after repeated failed login attempts.
- Idle session protection:
  - Warning after 30 seconds of inactivity.
  - Automatic logout after 60 seconds of inactivity.

**Attendance Management**

- Staff Time In and Time Out.
- System modules require the user to be timed in.
- Cash count confirmation before Time Out.

### 5. Dashboard and Reports

**Dashboard**

- Sales trend chart with:
  - Weekly view
  - Monthly view
  - Yearly view
- Previous-period sales comparison.
- Best-selling products.
- Lowest-selling products.
- Low-stock alerts.

**Available Reports**

- Sales Reports
- Expense Reports
- Inventory Reports
- Attendance Reports
- Supplier Reports
- User Creation Reports
- Audit Logs

**Additional Features**

- CSV report export (permission-controlled).
- Audit logs for tracking user activities.
- One-click database backup to a `.sql` file (Admin only).

---

## Tech Stack

| Layer | Technology |
|---|---|
| Programming Language | C# |
| User Interface | Windows Forms (.NET) |
| Database | MySQL / MariaDB |
| Database Environment | XAMPP |
| Data Access | MySql.Data (MySQL Connector/NET) |
| Charts | System.Windows.Forms.DataVisualization |

---

## Requirements

Before running the application, make sure you have the following installed:

- **Operating System:** Windows
- **IDE:** Visual Studio
- **Visual Studio Workload:** .NET desktop development
- **Database Environment:** [XAMPP](https://www.apachefriends.org/)
- **MySQL Server:** Running on the default port `3306`
- **NuGet Package:** `MySql.Data`

---

## Getting Started

Follow these steps to set up and run L&HKicks on your computer.

### 1. Clone the Repository

Open a terminal or command prompt and execute:

```bash
git clone https://github.com/<your-username>/<your-repo>.git
```

Replace `<your-username>` and `<your-repo>` with your actual GitHub username and repository name.

### 2. Start MySQL

1. Open the XAMPP Control Panel.
2. Find MySQL.
3. Click **Start**.
4. Make sure MySQL is running on port `3306`.

### 3. Create and Import the Database

1. Open phpMyAdmin in your browser.
2. Create a new database named:

```sql
CREATE DATABASE lh_apparel;
```

3. Import the project's SQL schema or database backup file.

**Important:** The application expects the database to already exist and does not automatically create it.

Some tables and columns, including user activities, attendance, stock thresholds, cash logs, and return receipts, are created or upgraded automatically when the application starts.

However, the core database tables must be provided by the imported SQL schema. These include:

- `users`
- `products`
- `categories`
- `sales`
- `sale_items`
- `stock_movements`
- `suppliers`
- `expenses`
- `settings`

Other required tables and relationships should also be included in the database schema.

### 4. Configure the Database Connection

Locate the following file:

```text
Classes/DatabaseHelper.cs
```

Find the database connection string and check its configuration:

```ini
server=localhost; port=3306; user=root; database=lh_apparel; password=;
```

Update the connection settings if your MySQL configuration uses a different username, password, or port.

### 5. Open the Project in Visual Studio

1. Open Visual Studio.
2. Select **Open a project or solution**.
3. Locate the L&HKicks solution file (`.sln`).
4. Open the solution.
5. Restore the required NuGet packages.
6. Build the solution.
7. Run the application.

### 6. Log In

Log in using an account available in your imported database.

New users created through the Users screen must change their temporary password upon their first login.

---

## Project Structure

```text
L&HKicks/
│
├── Classes/
│   ├── DatabaseHelper.cs
│   ├── PasswordPolicy.cs
│   ├── ReceiptRenderer.cs
│   ├── IdleSessionGuard.cs
│   └── UIHelpers.cs
│
├── Forms/
│   ├── Login
│   ├── Main (Sidebar)
│   ├── Dashboard
│   ├── Products
│   ├── Categories
│   ├── Inventory
│   ├── Sales (POS)
│   ├── Suppliers
│   ├── Expenses
│   ├── Reports
│   ├── Settings
│   └── Users
│
├── ProductImages/
│
├── ReturnReceipts/
│
└── README.md
```

*Note: The structure above shows the main project folders and components. Additional files may exist in the actual solution.*

---

## Where Files Are Saved

| File Type | Storage Location |
|---|---|
| Product Photos | `ProductImages/` next to the application |
| Return Receipt Photos | `ReturnReceipts/` next to the application |
| Saved Sales Receipts (PDF) | `Documents/L&H Apparel/Receipts/` |
| Database Backups | User-selected location when saving a backup |

---

## User Roles and Permissions

L&HKicks has three user roles, each with different responsibilities and access levels.

| Role | Access and Responsibilities |
|---|---|
| **Admin** | Full system access, user management, database backup, and stock threshold configuration. |
| **Owner** | Follows assigned tasks, manages the maximum product limit, and can create Owner or Staff accounts. |
| **Staff** | Accesses system modules and performs tasks based on assigned permissions. |

Permissions can be assigned per user and per module, allowing administrators to control which functions each user can access.

---

## Important Notes

- Cash on Hand resets only during a manual Time Out performed outside store operating hours (10:00 PM to 7:00 AM).
- Logging out of the application does not reset Cash on Hand.
- Permanently deleting a product does not remove its previous sales records.
- The database must be imported before running the application for the first time.
- Some database tables and columns are automatically created or upgraded during application startup.
- Staff members must be timed in before accessing modules that require attendance verification.

---

## Project Information

| Detail | Information |
|---|---|
| Project Name | L&HKicks |
| Application Type | Windows Desktop Application |
| Programming Language | C# |
| Framework | .NET Windows Forms |
| Database | MySQL / MariaDB |
| Database Environment | XAMPP |
