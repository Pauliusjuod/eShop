# eShop

A small online shop demo built with ASP.NET Core and Blazor framework. It covers a full shopping flow: browsing products, a cart, checkout, user accounts and an admin panel for managing the catalog.

This is a learning/portfolio project. Payments are not implemented.


## Features

- **Product catalog** with live search and category filtering (sidebar)
- **Product details** page with "add to cart"
- **Shopping cart**
  - guests: the cart lives in memory and is cleared when the session ends
  - logged-in users: the cart is saved in the database and is kept until items are removed or purchased
- **Checkout** that saves orders (and their items) to the database
- **Authentication** with ASP.NET Core Identity (cookie based login and logout)
- **Admin panel** (`/admin`, login required) to add, edit and delete products, with form validation
- **Responsive layout**: top navigation bar, category sidebar that collapses on small screens, footer
- - **User registration and login** with roles (Admin / Customer)
- **Order history** for each logged-in user
- **Admin statistics page**: revenue, items sold, top products, recent orders
- **Quantity selection** on product pages and in the cart; "add to cart" button directly on product cards
<img width="1905" height="1031" alt="image" src="https://github.com/user-attachments/assets/c34d02d7-4292-485e-9041-00a989d0a1e0" />

## Tech stack

- C# and .NET 10
- Blazor Web App (interactive server rendering)
- ASP.NET Core Identity
- Entity Framework Core with SQLite (migrations applied automatically on startup)
- HTML, CSS and Bootstrap

## Getting started

Requirements: [.NET 10 SDK]

```bash
git clone https://github.com/<your-username>/eShop.git
cd eShop/eShop
dotnet run
```

Open the address printed in the console (for example `https://localhost:7232`).

On first start the app creates the SQLite database (`eshop.db`), applies migrations, and adds sample products and a demo admin account.

### Demo admin account

| Email          | Password  |
|----------------|-----------|
| admin@eshop.lt | Admin123! |

These credentials are for local demo use only.

## Project structure

```
eShop/
  Components/
    Layout/      MainLayout, NavMenu, CategorySidebar
    Pages/       Home, Products, ProductDetails, Cart, Checkout, Admin, Login ...
  Models/        Product, Order, OrderItem, CartItem + services
  Migrations/    EF Core migrations
  wwwroot/       CSS and images
  Program.cs     Service registration, authentication, database seeding
```

## What I learned

- Building interactive UIs with Blazor components, forms and data binding
- Sharing state between components through services and events
- Working with a database using Entity Framework Core and migrations
- Adding authentication and protecting pages with ASP.NET Core Identity

## Possible improvements

- Merge a guest cart into the saved cart after login
- Product images upload in the admin panel
- Order history page for customers
- Payment integration
