# ECommerce API

A full-featured E-Commerce REST API built with **ASP.NET Core 9**, following **N-Tier Architecture** with **JWT Authentication** and **Policy-Based Authorization**.

---

## Architecture

```
ECommerceAPI.Common   → Shared result wrapper (GeneralResult)
ECommerceAPI.DAL      → Models, DbContext, Repositories, Unit of Work
ECommerceAPI.BLL      → Managers, DTOs, Validators, JWT logic
ECommerceAPI.APIs     → Controllers, Program.cs, Middleware
```

---

## Features

- ✅ JWT Authentication (register / login)
- ✅ Policy-Based Authorization (AdminOnly / UserOnly)
- ✅ ASP.NET Core Identity
- ✅ Product browsing with **filtering, search, and pagination**
- ✅ Cart management (add, update quantity, remove)
- ✅ Order placement with stock validation
- ✅ Image upload for products and categories
- ✅ Repository Pattern + Unit of Work
- ✅ FluentValidation
- ✅ CORS enabled
- ✅ Result Pattern (GeneralResult wrapper)

---

## Getting Started

### 1. Prerequisites
- .NET 9 SDK
- SQL Server (local or remote)
- Visual Studio 2022

### 2. Configure Database
Update the connection string in `ECommerceAPI.APIs/appsettings.json`:
```json
"ConnectionStrings": {
  "ECommerceAPI": "Server=.;Database=ECommerceAPIDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Run Migrations
In Visual Studio → Package Manager Console:
- Set **Default Project** to `ECommerceAPI.DAL`
- Set **Startup Project** to `ECommerceAPI.APIs`

```
Add-Migration InitialCreate
Update-Database
```

### 4. Seed Roles
After running, call:
```
POST /api/roles
Body: { "roleName": "Admin" }

POST /api/roles
Body: { "roleName": "User" }
```
> Note: First registered user is auto-assigned the "User" role. Manually assign "Admin" via the database or a seeding script.

### 5. Run the API
Press **F5** in Visual Studio or:
```
cd ECommerceAPI.APIs
dotnet run
```

API docs available at: `https://localhost:7215/scalar/v1`

---

## API Endpoints

### Auth
| Method | Endpoint | Auth |
|--------|----------|------|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |

### Categories
| Method | Endpoint | Auth |
|--------|----------|------|
| GET | `/api/categories` | Any user |
| GET | `/api/categories/{id}` | Any user |
| POST | `/api/categories` | Admin |
| PUT | `/api/categories/{id}` | Admin |
| DELETE | `/api/categories/{id}` | Admin |
| POST | `/api/categories/{id}/image` | Admin |

### Products
| Method | Endpoint | Auth |
|--------|----------|------|
| GET | `/api/products?categoryId=&name=&pageNumber=&pageSize=` | Any user |
| GET | `/api/products/{id}` | Any user |
| POST | `/api/products` | Admin |
| PUT | `/api/products/{id}` | Admin |
| DELETE | `/api/products/{id}` | Admin |
| POST | `/api/products/{id}/image` | Admin |

### Cart
| Method | Endpoint | Auth |
|--------|----------|------|
| GET | `/api/cart` | Authenticated |
| POST | `/api/cart` | Authenticated |
| PUT | `/api/cart` | Authenticated |
| DELETE | `/api/cart/{productId}` | Authenticated |

### Orders
| Method | Endpoint | Auth |
|--------|----------|------|
| POST | `/api/orders` | Authenticated |
| GET | `/api/orders` | Authenticated |
| GET | `/api/orders/{id}` | Authenticated |

### Image
| Method | Endpoint | Auth |
|--------|----------|------|
| POST | `/api/image/upload` | Admin |

---

## Postman Testing Video
> https://drive.google.com/file/d/1lwvbCPoXLYba1A0F6McqFIevpPAdsZT-/view?usp=sharing
