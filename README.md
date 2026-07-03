# Product Management API

A simplified .NET 10 RESTful API for product management built with **Clean Architecture**, **MediatR for CQRS**, **Entity Framework Core**, and comprehensive **BDD unit tests**.

## 📋 Table of Contents

- [Requirements](#requirements)
- [Architecture](#architecture)
- [Database Setup](#database-setup)
- [Running the Project](#running-the-project)
- [Testing the API](#testing-the-api)
- [Unit Tests](#unit-tests)

---

## 📦 Requirements

### .NET & IDE

| Component | Version | Download |
|-----------|---------|----------|
| **.NET** | **10.0** | [Download .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) |
| **Visual Studio** | **2026 Community** | [Download VS 2026](https://visualstudio.microsoft.com/) |
| **Visual Studio Code** | **Latest** | [Download VS Code](https://code.visualstudio.com/) |

### Database

- **SQL Server LocalDB** (included with Visual Studio)

### Verify Installation

```powershell
dotnet --version
sqllocaldb info
```

---

## 🏗️ Architecture

### Clean Architecture with MediatR & CQRS

The project is organized into **4 layers** following Clean Architecture principles:

```
ProductManagement/
├── Domain/                  # Business entities & interfaces
├── Application/             # Business logic (Commands & Queries via MediatR)
├── Infrastructure/          # Data access (EF Core, Repositories, Migrations)
├── Api/                     # REST controllers (ASP.NET Core)
└── Application.Tests/       # Unit tests (xUnit, BDD approach)
```

### CQRS Pattern with MediatR

**Commands** (Write operations):
- `CreateProductCommand` → `CreateProductCommandHandler`

**Queries** (Read operations):
- `GetProductQuery` → `GetProductQueryHandler`

All commands/queries go through **MediatR pipeline** for validation and handling:

```csharp
// Send command through MediatR
var result = await _mediator.Send(new CreateProductCommand(...));
```

---

## 🗄️ Database Setup

### Entity Framework Core & SQL Server LocalDB

**Connection String** (appsettings.json):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementDb;Trusted_Connection=true;"
}
```

### Migrations Workflow

#### Create a Migration (after model changes)

**Visual Studio:**
```powershell
# Package Manager Console
Add-Migration MigrationName -Project ProductManagement.Infrastructure
```

**Visual Studio Code / CLI:**
```powershell
cd ProductManagement.Infrastructure
dotnet ef migrations add MigrationName -s ../ProductManagement.Api/ProductManagement.Api.csproj
```

#### Apply Migrations to Database

**Visual Studio:**
```powershell
# Package Manager Console
Update-Database -Project ProductManagement.Infrastructure
```

**Visual Studio Code / CLI:**
```powershell
cd ProductManagement.Infrastructure
dotnet ef database update -s ../ProductManagement.Api/ProductManagement.Api.csproj
```

#### Remove Last Migration

**Visual Studio:**
```powershell
Remove-Migration -Project ProductManagement.Infrastructure
```

**Visual Studio Code / CLI:**
```powershell
cd ProductManagement.Infrastructure
dotnet ef migrations remove -s ../ProductManagement.Api/ProductManagement.Api.csproj
```

### Automatic Seeding

The `SeedData.cs` file:
- ✅ Runs automatically on startup (Development environment)
- ✅ Executes **after** migrations
- ✅ Is **idempotent** (safe to run multiple times)
- ✅ Populates initial product records

---

## ▶️ Running the Project

### Visual Studio

1. Open `ProductManagement.slnx`
2. Right-click `ProductManagement.Api` → **Set as Startup Project**
3. Press **F5** to run
4. API will open at `https://localhost:7001`

### Visual Studio Code / CLI

```powershell
cd ProductManagement

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run --project ProductManagement.Api/ProductManagement.Api.csproj
```

---

## 🧪 Testing the API with Swagger UI

### Access Swagger UI

Once the application is running, navigate to:

```
https://localhost:7001/swagger
```

### What is Swagger UI?

Swagger UI provides an **interactive web interface** to test API endpoints without tools like Postman:

- ✅ Browse all available endpoints
- ✅ View request/response schemas
- ✅ Execute API calls directly from browser
- ✅ See real-time responses

### Example: Create Product via Swagger

1. Open Swagger UI at `https://localhost:7001/swagger`
2. Click **POST** `/api/products` endpoint
3. Click **Try it out** button
4. Fill in the request body:
```json
{
  "name": "Product Name",
  "description": "Product Description",
  "price": 99.99,
  "stockQuantity": 100
}
```
5. Click **Execute**
6. View the response (includes auto-generated 6-digit identifier)

### API Endpoints

| Method | Endpoint | Purpose |
|--------|----------|---------|
| `POST` | `/api/products` | Create product |
| `GET` | `/api/products` | Get all products |
| `GET` | `/api/products/{id}` | Get product by ID |
| `PUT` | `/api/products/{id}` | Update product |
| `DELETE` | `/api/products/{id}` | Delete product |

---

## 🧪 Unit Tests (BDD Approach)

Tests follow the **Given-When-Then (BDD)** pattern for readability.

### Run All Tests

**Visual Studio:**
- Menu: **Test** → **Run All Tests** (Ctrl+R, Ctrl+A)

**Visual Studio Code / CLI:**
```powershell
dotnet test
```

### Run Specific Test

```powershell
dotnet test --filter "CreateProductCommandHandler"
```

### BDD Test Structure

```csharp
[Fact]
public async Task Handle_WithValidRequest_ShouldCreateProductSuccessfully()
{
	// GIVEN: Setup initial state
	var request = CreateValidRequest();

	// WHEN: Execute action
	var result = await _handler.Handle(request, CancellationToken.None);

	// THEN: Verify outcome
	result.Should().NotBeNull();
	result.ProductIdentifier.Should().Match("[0-9]{6}"); // 6 digits
}
```

### Test Projects

- **ProductManagement.Application.Tests** (xUnit framework)
  - `CreateProductCommandHandlerTests.cs` - Test command handler
  - `ProductIdentifierValidatorTests.cs` - Test identifier validation

### Key Testing Tools

| Tool | Purpose |
|------|---------|
| **xUnit** | Test framework with `[Fact]` & `[Theory]` attributes |
| **Moq** | Mock dependencies (repositories, services) |
| **FluentAssertions** | Readable assertions with `.Should()` |

---

## 🔑 Key Features

✅ **Clean Architecture** - Separation of concerns across 4 layers  
✅ **MediatR + CQRS** - Decoupled commands and queries  
✅ **Entity Framework Core** - ORM with automatic migrations  
✅ **SQL Server LocalDB** - Development database (no setup required)  
✅ **Auto Seeding** - Initial data on startup  
✅ **Swagger UI** - Interactive API documentation  
✅ **BDD Unit Tests** - Given-When-Then test pattern  
✅ **Product Identifier Validation** - Auto-generated 6-digit numeric ID  

---

**Last Updated**: July 2026 | **Version**: 1.0.0
