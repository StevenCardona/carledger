# CarLedger Web Services

ASP.NET Core (.NET 8) domain API for vehicle ownership, expenses, fuel, incomes, reminders, and catalog data. Identity and session tokens come from **Clerk**; this service only validates JWTs (JWKS) and never issues or renews tokens.

Product docs (Spanish): [`docs/context/`](../docs/context/). Data model and HTTP contract: [`docs/context/dominio/`](../docs/context/dominio/).

## Solution layout

Six Clean Architecture projects under `src/`:

| Project | Role |
| --- | --- |
| `CarLedger.WebServices.Common` | `Result<T>`, messages shared across layers |
| `CarLedger.WebServices.Domain` | Entities, constants, ports (`IRepository`, `IUnitOfWork`) |
| `CarLedger.WebServices.Application` | Use cases (feature folders) |
| `CarLedger.WebServices.Persistence` | EF Core `CoreDbContext`, configurations, migrations, seed |
| `CarLedger.WebServices.Infrastructure` | Clerk JWT validation, Redis (later), S3 (later) |
| `CarLedger.WebServices.WebApi` | HTTP host, `/api/v1`, Swagger, DI composition |

### Domain & persistence folders (by context)

Entities live in `Domain/Entities/{Context}/` and EF mappings in `Persistence/Configurations/{Context}/`:

`Common`, `Identity`, `Geography`, `Catalog`, `Vehicles`, `Expenses`, `Incomes`, `Operations`, `Reference`.

Demo seed: `Persistence/Seed/`.

## Requirements

- .NET 8 SDK
- Local tool `dotnet-ef` (see `.config/dotnet-tools.json`)
- PostgreSQL (Neon). Schema name: `core`

## Configuration

Copy `src/CarLedger.WebServices.WebApi/appsettings.Development.local.json.example` to `appsettings.Development.local.json` (gitignored).

| Key | Purpose |
| --- | --- |
| `ConnectionStrings:CoreDb` | Runtime DB (Neon **pooler** host) |
| `ConnectionStrings:CoreDbMigrations` | EF migrations / DDL (Neon **direct** host, no pooler) |
| `Jwt:Authority` | Clerk issuer (JWKS) |
| `Jwt:AuthorizedParties` | Allowed front-end origins |
| `Seed:DemoData` | When `true` in Development, runs idempotent demo seed on startup |

Environment variable equivalents: `ConnectionStrings__CoreDb`, `ConnectionStrings__CoreDbMigrations`, `Jwt__Authority`.

## Commands

```bash
# Restore / build
dotnet restore CarLedger.WebServices.sln
dotnet build CarLedger.WebServices.sln

# Apply migrations (uses CoreDbMigrations via design-time factory + local appsettings)
dotnet ef database update \
  --project src/CarLedger.WebServices.Persistence \
  --startup-project src/CarLedger.WebServices.WebApi

# Run API (Development loads local appsettings + optional seed)
dotnet run --project src/CarLedger.WebServices.WebApi
```

Migrations applied so far:

1. `InitialCreate` — schema `core`
2. `CoreDomainSchema` — domain tables
3. `CoreDomainIndexes` — strategic indexes
4. `MakeModelOnVehicles` — `make_id` / `model_id` on `vehicles` (+ backfill from trim)

### Demo seed

On Development startup, if `Seed:DemoData` is true, the host migrates then runs `DemoDataSeeder` and `CatalogReferenceSeeder`. Demo seed skips when a user with Clerk id `user_3Kn0y1h1c5abRPU0auq6xCKOYYW` already exists. Demo includes catalog rows, Steven Cardona’s profile, a Suzuki Swift Dzire and a Honda CB 160 with ownership history, expenses, fuel logs, and related rows. `CatalogReferenceSeeder` always ensures DIVIPOLA (all DANE departments/municipalities) and the four service types (particular, public, official, diplomatic).

## HTTP contract

- Prefix: `/api/v1`
- Envelope: `{ "data": ..., "messages": [], "statusCode": 200 }`
- Swagger UI: `/swagger` in Development (Bearer = Clerk session JWT)
- Health: `GET /api/v1/health` (anonymous)
- JWT stub: `GET /api/v1/secure` (authorized)
- Catalog (authorized): `GET /api/v1/catalog/makes|models|trims|vehicle-classes|service-types|cities`

## Standards & libraries

- [`docs/context/web-services/code-standards.md`](../docs/context/web-services/code-standards.md)
- [`docs/context/web-services/library-docs.md`](../docs/context/web-services/library-docs.md)
- Architecture overview: [`docs/context/architecture.md`](../docs/context/architecture.md)

## Security notes

- Never commit `appsettings.*.local.json` or connection secrets.
- Do not log JWTs.
- Soft delete on auditable entities; append-only audit in `vehicle_field_changes`.
