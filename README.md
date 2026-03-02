# 🛒 ECommerce API

A full-stack e-commerce application built with **ASP.NET Core 10**, following **Clean Architecture** principles, with a modern dark-themed vanilla JS frontend.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-ready-2496ED?logo=docker)](https://www.docker.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## ✨ Features

- 🔐 **JWT Authentication** — Register, login, role-based access (Admin / Customer)
- 🛍️ **Product Management** — Full CRUD with category support
- 📦 **Order System** — Place orders, track order items
- ⚡ **Redis Caching** — In-memory & distributed caching via MemoryCacheService
- 🐳 **Docker Ready** — Single `docker-compose up` to run everything
- 🌐 **Frontend** — Dark-themed single-page app (HTML/CSS/JS)
- 🧪 **Unit Tests** — xUnit-based test project included

---

## 🏗️ Architecture

```
ECommerceAPI/
├── ECommerce.API/            # ASP.NET Core Web API (Controllers, Dockerfile)
├── ECommerce.Application/    # Business logic, DTOs, Services, Interfaces
├── ECommerce.Domain/         # Entities, Enums, Domain Interfaces
├── ECommerce.Infrastructure/ # EF Core DbContext, Repositories, Redis, Migrations
├── ECommerce.Frontend/       # Vanilla JS + CSS frontend (index.html, app.js, styles.css)
├── ECommerce.UnitTests/      # Unit tests
└── docker-compose.yml        # Orchestrates API + SQL Server + Redis
```

**Clean Architecture layers:** Domain → Application → Infrastructure → API

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(for Docker setup)*
- [SQL Server](https://www.microsoft.com/en-us/sql-server/) *(for local setup)*

---

### Option 1: Run with Docker (Recommended)

```bash
git clone https://github.com/abhigyansaini/ECommerceAPI.git
cd ECommerceAPI
docker-compose up --build
```

The API will be available at **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger**

---

### Option 2: Run Locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/abhigyansaini/ECommerceAPI.git
   cd ECommerceAPI
   ```

2. **Configure `appsettings.json`** in `ECommerce.API/`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;",
       "Redis": "localhost:6379"
     },
     "Jwt": {
       "Key": "YOUR_SECRET_KEY_MIN_32_CHARS",
       "Issuer": "ECommerceAPI",
       "Audience": "ECommerceClient",
       "DurationInMinutes": "60"
     }
   }
   ```

3. **Apply database migrations**
   ```bash
   cd ECommerce.API
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet run --project ECommerce.API
   ```

5. **Open the Frontend**  
   Open `ECommerce.Frontend/index.html` in your browser, or serve it with any static file server.

---

## 📡 API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register a new user | ❌ |
| POST | `/api/auth/login` | Login & get JWT token | ❌ |
| GET | `/api/products` | List all products | ❌ |
| GET | `/api/products/{id}` | Get product by ID | ❌ |
| POST | `/api/products` | Create a product | Admin |
| PUT | `/api/products/{id}` | Update a product | Admin |
| DELETE | `/api/products/{id}` | Delete a product | Admin |
| GET | `/api/categories` | List all categories | ❌ |
| POST | `/api/orders` | Place an order | Customer |
| GET | `/api/orders` | Get user's orders | Customer |

Full interactive docs available at `/swagger` when running.

---

## 🧪 Running Tests

```bash
dotnet test ECommerce.UnitTests
```

---

## 🐳 Docker Services

| Service | Image | Port |
|---------|-------|------|
| API | Custom (Dockerfile) | 5000 |
| SQL Server | `mssql/server:2022` | 1433 |
| Redis | `redis:alpine` | 6379 |

---

## 🛡️ Environment Variables (Docker)

| Variable | Description |
|----------|-------------|
| `ASPNETCORE_ENVIRONMENT` | `Development` / `Production` |
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `ConnectionStrings__Redis` | Redis connection string |

---

## 📁 Frontend

The frontend (`ECommerce.Frontend/`) is a plain HTML/CSS/JS single-page app featuring:
- 🌙 Dark theme with modern glassmorphism design
- Product browsing & search
- User registration & login
- Shopping cart
- Order placement

---

## 👤 Author

**Abhigyan Saini**  
GitHub: [@abhigyansaini](https://github.com/abhigyansaini)

---

## 📄 License

This project is licensed under the MIT License.
