# ASP.NET Core Web API with MySQL Integration Template

A clean, production-ready ASP.NET Core Web API template targeting .NET 10.0, integrated with MySQL using **Pomelo Entity Framework Core**.

## 🚀 Features

- **ASP.NET Core Web API**: Modern controllers structure with OpenAPI/Swagger documentation.
- **MySQL Integration**: Built with `Pomelo.EntityFrameworkCore.MySql` (v9.0.0).
- **Entity Framework Core**: Code-First database migrations with pre-configured migrations.
- **RESTful Endpoints**: Full CRUD endpoints for a sample `Product` domain entity with DTO validation.
- **Health Check Endpoint**: Test MySQL server connectivity at `/api/health`.

---

## 📁 Project Structure

```text
DotnetMysqlApi/
├── Controllers/
│   ├── HealthController.cs     # GET /api/health - Database connection health check
│   └── ProductsController.cs   # GET, POST, PUT, DELETE /api/products - CRUD API
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext with MySQL model configuration & seed data
├── Migrations/                 # EF Core database migrations
├── Models/
│   ├── Product.cs              # Product Entity model
│   └── DTOs/
│       └── ProductDtos.cs      # Request/Response DTOs & Validation
├── Program.cs                  # App entry point, DI, Swagger, and MySQL configuration
├── appsettings.json            # Database connection string configuration
└── README.md
```

---

## 🛠️ Prerequisites

1. **.NET 10.0 SDK** (or .NET 8.0+)
2. **MySQL Server** (Local installation, Docker container, or cloud database e.g., AWS RDS, PlanetScale, Railway)
3. **`dotnet-ef` CLI tool**:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

---

## ⚙️ Setup & Configuration

### 1. Update MySQL Connection String
Open `appsettings.json` (or `appsettings.Development.json`) and update the `DefaultConnection` string with your MySQL credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=template_dotnet_db;User=root;Password=your_password;"
  }
}
```

### 2. Apply Database Migrations
Run the following command in the project directory to create the `template_dotnet_db` database and apply tables/seed data to MySQL:

```bash
dotnet ef database update
```

---

## 🏃 Running the Application

Start the API server:

```bash
dotnet run
```

By default, the server listens on `https://localhost:7143` or `http://localhost:5087` (check terminal output).

---

## 📡 API Endpoints

### Health Check
- **`GET /api/health`**: Returns API status and MySQL connection test result.

### Products (CRUD)
- **`GET /api/products`**: Retrieve all products.
- **`GET /api/products/{id}`**: Retrieve product by ID.
- **`POST /api/products`**: Create a new product.
  - Sample Request Body:
    ```json
    {
      "name": "Gaming Headphones",
      "description": "Noise-canceling spatial audio headset",
      "price": 129.99,
      "stockQuantity": 35
    }
    ```
- **`PUT /api/products/{id}`**: Update an existing product.
- **`DELETE /api/products/{id}`**: Delete a product.

---

## 📝 EF Core Migration Commands Cheat Sheet

- **Add a new migration after changing models**:
  ```bash
  dotnet ef migrations add <MigrationName>
  ```
- **Apply migrations to MySQL database**:
  ```bash
  dotnet ef database update
  ```
- **Revert last migration**:
  ```bash
  dotnet ef migrations remove
  ```
