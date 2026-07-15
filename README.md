# TaskApi — Purchase Request Management API

An internal purchase-request management API built for the Lentera Teknologi technical assessment.
It covers purchase-request creation, a multi-step approval workflow with full history/audit logging,
product & stock master data, and a monitoring dashboard.

Built with **ASP.NET Core 8 Minimal APIs**, **Entity Framework Core + PostgreSQL**, **CQRS via MediatR**,
**FluentValidation**, and **Ardalis.Result**, following a Clean Architecture layering.

---

## 1. Tech stack

- ASP.NET Core 8 (Minimal APIs, API-only)
- Entity Framework Core 8 + PostgreSQL (Npgsql)
- MediatR (CQRS: commands / queries separated)
- FluentValidation (request validation via a MediatR pipeline behavior)
- Ardalis.Result (`Result<T>` wrapper mapped to HTTP status codes)
- Serilog (structured logging)
- Swashbuckle / Swagger (OpenAPI)
- ClosedXML (Excel export), QuestPDF (PDF export)
- xUnit + FluentAssertions + EF Core SQLite (unit tests)

## 2. Architecture

```
src/
├── TaskApi.Api/              Minimal API endpoints, middleware, DI composition root, dev-header auth
├── TaskApi.Application/      CQRS handlers, DTOs, validators, IContext/ISession abstractions
├── TaskApi.Domain/           Entities, enums, strongly-typed IDs, base classes
└── TaskApi.Infrastructure/   EF Core DbContext, entity configurations, migrations, seed data
tests/
└── TaskApi.Api.UnitTests/    Business-rule unit tests
```

Dependencies point inward: `Api → Application → Domain`, `Infrastructure → Application/Domain`.

## 3. Prerequisites

- .NET 8 SDK (the repo also builds on .NET 9 SDK).
- A running PostgreSQL 10+ on `localhost:5432`.

The default connection string is in `src/TaskApi.Api/appsettings.Development.json`:

```
Host=127.0.0.1;Port=5432;Database=taskapi;Username=postgres;Password=seanDev123;SearchPath=master
```

Adjust the username/password to match your local PostgreSQL. The `taskapi` database and the `master`
schema are **created automatically** on first run — you do not need to create them manually.

You can also start PostgreSQL via Docker:

```bash
docker compose up -d db-server
```

## 4. Database setup / migrations

The schema is managed by a single EF Core migration and is applied automatically on API startup
(a hosted `DbInitializer` runs `Migrate()`), which also seeds master data via `HasData`.

Two ways to create/seed the database:

1. **Automatic** — just run the API (section 5); it migrates and seeds on startup.
2. **Raw SQL** — apply the generated idempotent script `docs/schema.sql` to your database.

Regenerate the SQL script if the model changes:

```bash
dotnet ef migrations script --idempotent -o docs/schema.sql \
  --project src/TaskApi.Infrastructure --startup-project src/TaskApi.Api
```

## 5. Run the API

The default launch profile serves **HTTPS on port 7123** (and HTTP on 7122):

```bash
dotnet run --project src/TaskApi.Api
```

On the first run, trust the ASP.NET Core development certificate once:

```bash
dotnet dev-certs https --trust
```

- Swagger UI: <https://localhost:7123/swagger>
- Health check: <https://localhost:7123/> → `I'm alive!`
- Plain HTTP is also available at <http://localhost:7122>.

## 6. Authentication (test mode)

There is no real identity provider. The current user is resolved from a dev header:

```
X-User-Id: <userId>
```

If the header is omitted it defaults to the seeded requester `REQ01`. In Swagger, click **Authorize**
and enter a user id. Seeded users:

| User id | Department | Role      |
|---------|------------|-----------|
| `REQ01` | `0117` (IT)| Requester |
| `APP01` | `0110` (Finance) | Approver |

Approval is intentionally **"fake"**: the approval line / candidate / history structure is fully modeled,
but any authenticated user may approve or reject (the "is the caller a listed candidate" guard is relaxed).

Seeded products: `PRD-001` Laptop, `PRD-002` Mouse, `PRD-003` Keyboard, `PRD-004` Monitor — each with stock.

## 7. Endpoints

Base path: `/api`

| Method | Route | Action |
|---|---|---|
| POST | `/purchase-requests` | Create (Draft) |
| GET | `/purchase-requests` | List (filter by `status`, `departmentId`, `dateFrom`, `dateTo`; paginated `page`/`size`) |
| GET | `/purchase-requests/{id}` | Get full detail (items, lines, histories, logs) |
| PUT | `/purchase-requests/{id}` | Update header (Draft only) |
| DELETE | `/purchase-requests/{id}` | Delete (Draft only) |
| POST | `/purchase-requests/{id}/items` | Add item (Draft only) |
| PUT | `/purchase-requests/{id}/items/{itemId}` | Update item (Draft only) |
| DELETE | `/purchase-requests/{id}/items/{itemId}` | Delete item (Draft only) |
| POST | `/purchase-requests/{id}/submit` | Draft → WaitingApproval |
| POST | `/purchase-requests/{id}/approve` | Approve (fake) |
| POST | `/purchase-requests/{id}/reject` | Reject (fake) |
| GET | `/purchase-requests/dashboard` | Monitoring counts (cached, invalidated on writes) |
| GET | `/purchase-requests/export/excel` | Export list to Excel |
| GET | `/purchase-requests/{id}/export/pdf` | Export a request to PDF |
| GET | `/products` | List products with stock on hand |
| GET | `/stock` | List stock levels |

## 8. Exercising the flow

Create → add items → submit → approve (as an approver). A ready-to-run request collection is in
`docs/purchase-request-flow.http` (VS Code REST Client / JetBrains HTTP client).

```bash
# 1. Create a draft with items (as REQ01). -k skips the self-signed cert check.
curl -k -X POST https://localhost:7123/api/purchase-requests \
  -H "X-User-Id: REQ01" -H "Content-Type: application/json" \
  -d '{ "items": [ { "productId": "11111111-1111-1111-1111-111111111101", "qty": 2 } ] }'

# 2. Submit (use the id returned above)
curl -k -X POST https://localhost:7123/api/purchase-requests/<id>/submit -H "X-User-Id: REQ01"

# 3. Approve as the approver
curl -k -X POST https://localhost:7123/api/purchase-requests/<id>/approve \
  -H "X-User-Id: APP01" -H "Content-Type: application/json" \
  -d '{ "notes": "approved" }'

# 4. Dashboard
curl -k https://localhost:7123/api/purchase-requests/dashboard -H "X-User-Id: APP01"
```

Business rules enforced: grand total is auto-computed from items; only `Draft` requests are editable;
`Approved`/`Rejected` requests are immutable; approval decrements stock inside a transaction and rolls
back on insufficient stock; `RequestNo` (`PR-MMyy-000`) and `PoNumber` (`PO-MMyy-000`) are generated
sequentially per month.

## 9. Tests

```bash
dotnet test tests/TaskApi.Api.UnitTests
```

Covers grand-total calculation, submit/approve/reject transitions, stock decrement, insufficient-stock
rollback, and the "approved is immutable" rule (EF Core SQLite in-memory).

## 10. Bonus features

- **Unit tests** (above).
- **Logging** — Serilog structured logging + global exception-handling middleware (consistent JSON errors).
- **Export** — Excel (ClosedXML) and PDF (QuestPDF).
- **Caching** — dashboard counts cached in memory (30s TTL) and invalidated on every state-changing write.
- **Clean Architecture / CQRS** — four-layer split with MediatR command/query separation.
