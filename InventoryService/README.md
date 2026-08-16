# Inventory Item Management Microservice

A .NET 8 / ASP.NET Core Web API microservice for managing inventory items, built with
Clean Architecture and EF Core (Npgsql / PostgreSQL).

## Solution layout

```
InventoryService.sln
src/
  InventoryService.Domain          entity + domain exceptions, no external dependencies
  InventoryService.Application     DTOs, service interfaces/implementation, repository port
  InventoryService.Infrastructure  EF Core DbContext, entity configuration, repository adapter
  InventoryService.Api             controllers, DI wiring, middleware, appsettings
tests/
  InventoryService.Application.Tests  xUnit + Moq unit tests for the service layer
database/
  init.sql                         the provided DDL script
```

Dependency direction: `Api → Infrastructure → Application → Domain`, with `Infrastructure`
implementing `IInventoryItemRepository` (defined in `Application`) — the Application layer
never references EF Core directly.

## Prerequisites

- .NET 8 SDK
- PostgreSQL 13+ (uses `gen_random_uuid()`, built in since PG13 — see the note at the
  bottom of `database/init.sql` for older versions)

## Setup

1. Create the database:
   ```bash
   psql -U postgres -f database/init.sql
   ```
2. Update the `ConnectionStrings:InventoryDb` value in
   `src/InventoryService.Api/appsettings.json` (or override it with an environment
   variable / user secret) to match your PostgreSQL credentials.
3. Restore and run:
   ```bash
   dotnet restore
   dotnet run --project src/InventoryService.Api
   ```
4. Browse to `http://localhost:5080/swagger` for interactive API docs.

## Run the tests

```bash
dotnet test
```

## API

| Method | Route                        | Description                                   |
|--------|-------------------------------|------------------------------------------------|
| POST   | /api/inventory-items          | Create an item                                 |
| GET    | /api/inventory-items/{id}     | Get an item by id                              |
| GET    | /api/inventory-items          | List items (optional `pageNumber`, `pageSize`, `category`, `isActive` query params) |
| PUT    | /api/inventory-items/{id}     | Update an item                                 |
| DELETE | /api/inventory-items/{id}     | Soft delete (sets `is_active = false`, row is retained) |

Sample create request:

```json
{
  "itemName": "Wireless Mouse",
  "category": "Electronics",
  "quantity": 25
}
```

## Design notes

- **Soft delete** is modeled as `InventoryItem.Deactivate()` on the entity — `DELETE`
  never removes the row, it flips `is_active` and stamps `updated_at`.
- **Pagination is optional**, per the spec: call `GET /api/inventory-items` with no
  query params to get the full list back; add `pageNumber`/`pageSize` to page it.
  `pageSize` is capped at 100.
- **Validation** happens both at the DTO level (`DataAnnotations`, enforced by
  `[ApiController]`'s automatic 400 responses) and inside the `InventoryItem` entity
  itself (name required/length, quantity ≥ 0), so invariants hold even if the entity is
  used outside the API layer.
- A global `ExceptionHandlingMiddleware` maps `NotFoundException` → 404,
  `ValidationAppException` / `ArgumentException` → 400, everything else → 500, all as a
  consistent `{ status, title, detail }` JSON body.
- No NuGet/network access was available in the environment this was built in, so the
  code hasn't been compiled here — please run `dotnet restore && dotnet build` as a
  first check; the package versions in the `.csproj` files may need a bump depending on
  what's current when you restore.
