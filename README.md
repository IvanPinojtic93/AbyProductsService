# Products Service

Manages the product catalogue and tags. Built with ASP.NET Core Minimal APIs, PostgreSQL, and Redis (for caching).

**Service port (Docker):** `5102`  
**Gateway prefix:** `/products`

## Endpoints

| Method | Path                       | Auth  | Description             |
|--------|----------------------------|-------|-------------------------|
| GET    | `/products/`               | —     | List products (paged, filterable, sortable) |
| GET    | `/products/{id}`           | —     | Get product by ID       |
| POST   | `/products/`               | Admin | Create product          |
| PUT    | `/products/{id}`           | Admin | Update product          |
| DELETE | `/products/{id}`           | Admin | Delete product          |
| GET    | `/products/tags`           | —     | Get visible tags        |
| GET    | `/products/tags/all`       | Admin | Get all tags            |
| GET    | `/products/tags/{id}`      | Admin | Get tag by ID           |
| POST   | `/products/tags`           | Admin | Create tag              |
| PUT    | `/products/tags/{id}`      | Admin | Update tag              |
| DELETE | `/products/tags/{id}`      | Admin | Delete tag              |

Every product response includes a `stockItemId` field — the ID of the corresponding inventory stock record. Use this ID to query `GET /inventory/{id}` for availability data.

### Query parameters for `GET /products/`

| Parameter  | Description                                      |
|------------|--------------------------------------------------|
| `search`   | Filter by name substring (case-insensitive)      |
| `tags`     | Filter by tag (repeat for multiple)              |
| `sortBy`   | Sort field: `name` or `price`                    |
| `sortDesc` | `true` for descending order                      |
| `page`     | 1-based page number                              |
| `pageSize` | Items per page (default `12`)                    |

## Configuration — `.env`

Copy `.env.example` to `.env` before starting:

```
cp .env.example .env
```

Key variables:

| Variable       | Description                          |
|----------------|--------------------------------------|
| `SERVICE_PORT` | Host port (default `5102`)           |
| `POSTGRES_*`   | Database connection details          |
| `REDIS_URL`    | Redis connection string              |
| `RABBITMQ_*`   | RabbitMQ connection details          |

## Running

```powershell
docker compose up -d --build
```

To start all services together, use the script in `gateway/`:

```powershell
..\gateway\start-all.ps1
```

## Database Migrations

Migrations are applied automatically on startup. To add a new migration manually:

```powershell
cd src/ProductsService.Infrastructure
dotnet ef migrations add <MigrationName> --startup-project ../ProductsService.API
```

## Debugging locally

1. Start all other services via Docker: `..\gateway\start-all.ps1`
2. In the gateway `.env`, switch the products service URL to `host.docker.internal`:
   ```
   PRODUCTS_URL=http://host.docker.internal:5102/
   ```
3. Copy `.env.example` to `.env`, set `ASPNETCORE_ENVIRONMENT=Development` (enables the local Postgres port `5434` and Redis port `6382`).
4. Run the service from VS Code (`F5`) or:
   ```powershell
   cd src/ProductsService.API
   dotnet run
   ```
5. The Scalar API explorer is available at `http://localhost:5102/scalar/v1`.

## Testing

```powershell
dotnet test tests/ProductsService.Tests/
```

## Postman

Use the collection at `gateway/webshop.postman_collection.json`. The **Products** and **Tags** folders contain all requests.
