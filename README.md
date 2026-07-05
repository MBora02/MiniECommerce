# 🛒 MiniECommerce

[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/en-us/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-purple.svg)](https://learn.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-red.svg)](https://www.microsoft.com/en-us/sql-server)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](https://opensource.org/licenses/MIT)
[![Architecture: N-Tier / MVC](https://img.shields.io/badge/Architecture-N--Tier%20%2F%20MVC-brightgreen.svg)](#architecture--folder-structure)

A lightweight yet powerful, fully-featured e-commerce management solution and customer shopping portal built on **ASP.NET Core 10.0 MVC**. MiniECommerce provides a modular backend for administrators to manage products, categories, stock, announcements, and contact messages, alongside an interactive portal for customers to browse, favorite, and purchase items.

---

## 🚀 Project Title & Overview

**MiniECommerce** is a robust and responsive web application designed for small to medium-sized retail operations looking for a seamless, customizable, and high-performance digital store. The system supports two primary user profiles:

- **Administrators**: Empowered with a sleek backend management panel for analytics, inventory control, categorization, and downloading reports.
- **Registered Customers / Users**: Provided with a customer-facing marketplace to browse dynamic collections, save favorites, submit contact messages, and execute purchase transactions with real-time stock updating.

---

## 🛠️ Technology Stack

The project is built using modern technologies and libraries to achieve clean code separation, high performance, and advanced reporting capabilities:

| Component | Technology / Library | Version | Description |
| :--- | :--- | :--- | :--- |
| **Core Framework** | ASP.NET Core MVC | 10.0 | High-performance framework for building modern web apps |
| **Database Provider** | Microsoft SQL Server | - | Relational database to persist users, catalogs, and orders |
| **ORM** | Entity Framework Core | 10.0.9 | Modern object-database mapper for .NET |
| **Security & Auth** | ASP.NET Core Identity | 10.0.9 | Secure user membership system supporting roles and profiles |
| **Logging** | Serilog (Sinks: Console, File, Map) | 10.0.0 | Structured logging configured to segregate logs by context |
| **PDF Generation** | QuestPDF | 2026.6.1 | Modern layout-driven PDF document builder |
| **Excel Generation** | EPPlus & ClosedXML | 8.6.1 / 0.105.0 | High-performance spreadsheet manipulation libraries |
| **Styling & UI** | Bootstrap | 5.x | Responsive frontend utility toolkit |
| **Client Scripts** | jQuery, Validation & Unobtrusive | - | Client-side scripting and form validations |

---

## ✨ Key Features

### 👤 Identity & Profile Management
- **Role-Based Authorization**: Separate roles for **Admin** and **User** with custom layout wrappers (`_AdminLayout` and `_UserLayout`).
- **Profile Customization**: Users and administrators can edit full name, phone number, address, and profile pictures.

### 🛍️ E-Commerce Portal (Customer Side)
- **Product Discovery**: Browse active products categorized with responsive UI cards.
- **Dynamic Ordering**: Select quantity, execute checkout, and immediately update live inventory stocks.
- **Wishlist & Favorites**: Save desired products to a personal favorites list for quick access.
- **Support Inbox**: Direct messaging channel to submit feedback, bugs, or business inquiries.

### 📊 Administrative Panel (Admin Side)
- **Analytics Dashboard**: Central page displaying total metrics (products, categories, orders, contacts) alongside tables of latest actions.
- **Category & Product Management**: Full CRUD interfaces including robust image uploads and file system handling.
- **Advanced Export Pipelines**: Generates styled PDF reports (QuestPDF) and Excel sheets (EPPlus) for categories and messages in one click.

---

### 📸 Interface Previews

#### 📊 Administrator Dashboard
![Dashboard (Live)](https://github-production-user-asset-6210df.s3.amazonaws.com/placeholder-dashboard.png)
*Instruction: Upload a screenshot of the main admin dashboard showing metrics here*

#### 📦 Product Catalog Management
![Product List](https://github-production-user-asset-6210df.s3.amazonaws.com/placeholder-products.png)
*Instruction: Upload a screenshot of the administrative product management interface here*

#### 🛒 Customer Storefront Portal
![Storefront](https://github-production-user-asset-6210df.s3.amazonaws.com/placeholder-store.png)
*Instruction: Upload a screenshot of the user storefront portal showing products here*

---

## 🏗️ Architecture & Folder Structure

MiniECommerce follows a clean **N-Tier Architecture** pattern separating the domain entities, data context and repositories, and the web presentation layer.

```
MiniECommerce/
│
├── MiniECommerce.slnx          # Visual Studio solution file
│
├── Models/                     # Core Domain Entities (Class Library)
│   ├── Announcement.cs         # System announcements
│   ├── ApplicationUser.cs      # Custom Identity User extending IdentityUser
│   ├── Category.cs             # Product taxonomy definitions
│   ├── Contact.cs              # Contact message inquiries
│   ├── Favorite.cs             # User-selected favorite mapping
│   ├── Order.cs                # Customer order transactions
│   ├── Product.cs              # Store items, price, stock, and descriptions
│   ├── Profile.cs              # Personal metadata linked to ApplicationUser
│   └── MiniECommerce.Models.csproj
│
├── Data/                       # Data Access Layer (Class Library)
│   ├── Context/                # EF Core AppDbContext setting up tables & relationships
│   ├── Interfaces/             # Generic IRepository<T> and IUnitOfWork patterns
│   ├── Migrations/             # Database migrations generated by EF Core
│   ├── Repositories/           # Concrete implementations of repositories and Unit of Work
│   ├── Seed/                   # IdentitySeeder to seed default roles and admin credentials
│   └── MiniECommerce.Data.csproj
│
└── MiniECommerce/              # Web Presentation Layer (ASP.NET Core MVC App)
    ├── Areas/
    │   ├── Admin/              # Admin Area containing administration dashboards & CRUDs
    │   └── User/               # User Area containing storefront, cart, wishlist, and contact actions
    ├── Controllers/            # Root Controllers for system authentication and landing pages
    ├── ViewModels/             # Strongly typed data models for view communication
    ├── Views/                  # Shared layouts, layouts for user/admin areas, and pages
    ├── wwwroot/                # Static files (CSS, JS, uploads, frontend libraries)
    ├── appsettings.json        # Database connections and framework configs
    ├── Program.cs              # DI configuration, Serilog loggers, and HTTP middleware pipeline
    └── MiniECommerce.csproj
```

---

## ⚙️ Setup & Installation Guide

### Prerequisites
Before running MiniECommerce, ensure you have the following installed:
* [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) or higher
* [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or LocalDB)
* An IDE such as [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/MiniECommerce.git
cd MiniECommerce
```

### 2. Configure Database Connection String
Open [appsettings.json](file:///c:/Users/Bora/Desktop/MiniECommerce/MiniECommerce/appsettings.json) in the `MiniECommerce` project and update the `DefaultConnection` string to point to your local SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MiniECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> [!NOTE]
> If you are using SQL LocalDB, you can set the Server to `(localdb)\\MSSQLLocalDB`.

### 3. Run Database Migrations
Create the database schema and structures by running the EF Core migrations.

Using the **dotnet CLI**:
```bash
dotnet ef database update --project Data --startup-project MiniECommerce
```

Or using **Package Manager Console** in Visual Studio:
```powershell
Update-Database -Project Data -StartupProject MiniECommerce
```

### 4. Build and Launch the Project
Using the **dotnet CLI**:
```bash
dotnet build
dotnet run --project MiniECommerce
```

The web server will spin up. Access the site via the local URLs (normally `https://localhost:7198` or similar port displayed in the console output).

---

## 🔑 Test Credentials & Admin Logins

The application automatically seeds default roles and an administrative account on the first startup. You can test the application using these seeded accounts:

### 👑 Administrator Account
* **Email / Username**: `admin@gmail.com`
* **Password**: `Admin123!`

### 👤 Customer Account
You can register a new account on the registration page (`/Account/Register`), and it will default to the **User** role.

---

## 📄 License & Attribution

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

* **EPPlus** is used under the Non-Commercial license terms.
* **QuestPDF** is used under the Community license terms.
