# Custom ADO.NET Data Service with Caching and Web API Endpoints

A starter implementation for **ASP.NET Web API 2 on .NET Framework 4.8**, using SQL Server and ADO.NET.

## Included requirements

- CRUD repository built with `SqlConnection` and `SqlCommand`.
- Parameterized SQL commands throughout.
- Connected retrieval with `SqlDataReader`.
- Disconnected retrieval with `SqlDataAdapter` + `DataSet` (`GET /api/products/disconnected`).
- Multi-table transaction for order creation and stock decrement (`POST /api/orders`).
- In-process `MemoryCache` with configurable expiration.
- REST endpoints returning JSON.

## Prerequisites

- Visual Studio 2019 or 2022 with **ASP.NET and web development** workload.
- .NET Framework 4.8 Developer Pack.
- SQL Server LocalDB (installed with many Visual Studio workloads) or SQL Server.
- NuGet package restore enabled.

## Setup

1. Extract the ZIP.
2. Open `AdoNetDataService.sln` in Visual Studio.
3. In Visual Studio, right-click the solution and choose **Restore NuGet Packages**. If prompted, allow restore.
4. Open `Database/CreateDatabase.sql` in SQL Server Management Studio (SSMS), connect to `(localdb)\MSSQLLocalDB` or your SQL Server instance, and execute the complete script.
5. If using a SQL Server instance other than LocalDB, edit `DefaultConnection` in `Web.config`. Example:
   `Data Source=.\SQLEXPRESS;Initial Catalog=AdoNetDataServiceDb;Integrated Security=True;`
6. Check that the project targets **.NET Framework 4.8**.
7. Set `AdoNetDataService` as the startup project and press **F5**.
8. Test endpoints using Postman or another REST client.

> The SQL script drops and recreates the sample `Orders` and `Products` tables. Run it only in a test database; do not run it against tables containing data you need.

## API endpoints

Base URL is the local IIS Express URL shown by Visual Studio, followed by the route.

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/products` | Get all products (cached) |
| GET | `/api/products/1` | Get one product |
| GET | `/api/products/disconnected` | Read through `DataSet` / `SqlDataAdapter` |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/1` | Update a product |
| DELETE | `/api/products/1` | Delete a product |
| POST | `/api/orders` | Create order and decrement stock in a transaction |

### Example request bodies

**POST `/api/products`**
```json
{
  "name": "Bluetooth Speaker",
  "price": 1499.00,
  "stock": 10
}
```

**PUT `/api/products/1`**
```json
{
  "name": "Wireless Mouse Pro",
  "price": 799.00,
  "stock": 20
}
```

**POST `/api/orders`**
```json
{
  "productId": 1,
  "quantity": 2
}
```

## Caching behavior

`GET /api/products` caches its result in `MemoryCache`. Expiration is controlled by `CacheExpirationSeconds` in `Web.config` (default: 60 seconds). Create, update, delete, and order operations invalidate the product-list cache so stale product stock/details are not served after writes.

## Notes

- This is a learning/demo project, not a production-ready service. Add authentication/authorization, logging, centralized exception handling, pagination, and stronger validation before production use.
- The `DataSet` endpoint returns the `Products` table as JSON.
- `MemoryCache` is process-local; a multi-server deployment should use a distributed cache.
