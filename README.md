# ShoeStore E-Commerce MVC Application

## Overview

ShoeStore is a role-based E-Commerce web application developed using ASP.NET Core MVC and Entity Framework Core.

The application supports secure authentication, product management, searching, sorting, pagination, validations, and soft delete functionality.

---

# Features

## Authentication
- User Registration
- User Login
- User Logout
- Role-based Authentication using ASP.NET Identity

---

# Admin Features
- Add Products
- Edit Products
- Soft Delete Products
- Product Listing
- Duplicate Product Validation
- Stock Management

---

# User Features
- View Products
- Search Products
- Sort Products
- Pagination

---

# Technical Features
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Identity
- Soft Delete
- Data Validations
- Bootstrap UI
- MVC Architecture

---

# Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap
- C#

---

# Validations Implemented

- Required Field Validation
- Duplicate Product Validation
- Price Validation
- Stock Validation
- String Length Validation

---

# Pagination, Searching & Sorting

## Pagination
Products are displayed page-wise.

## Searching
Products can be searched using product names.

## Sorting
Products can be sorted:
- A to Z
- Z to A

---

# Soft Delete

Products are not permanently removed from the database.

Instead:

```csharp
IsDeleted = true
```

Deleted products are hidden from the UI.

---

# Admin Credentials

Email:
admin@gmail.com

Password:
Admin@123

---

# How to Run the Project

## 1. Clone Repository

```bash
git clone <repository-link>
```

---

## 2. Open Project

Open the solution in Visual Studio.

---

## 3. Configure Database

Update the connection string in:

```text
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ShoeStoreDB;Trusted_Connection=True;TrustServerCertificate=True"
}


## 4. Apply Migrations


Add-Migration InitialCreate
Update-Database


## 5. Run Application
dotnet run


# Project Structure

```text
Controllers/
Models/
Views/
Data/
Migrations/
wwwroot/
```

---

# Author

Developed as an ASP.NET Core MVC academic project.
