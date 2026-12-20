# CarLedger — backend

ASP.NET Core (.NET 10) · PostgreSQL on Neon · EF Core. Architecture: [`docs/context/bc/architecture.md`](../docs/context/bc/architecture.md). Code rules: [`docs/context/coding-guidelines.md`](../docs/context/coding-guidelines.md).

## Run

1. Copy `.env.example` (repo root) to `.env` and fill in the Neon connection strings.
2. `dotnet run --project backend/src/CarLedger.WebApi` → <http://localhost:5346> (Swagger at `/swagger`, health at `/health`).

The first `/health` call after starting can answer `Unhealthy` while Neon wakes up; the next one answers `Healthy`.

## Commands (from the repo root)

```bash
dotnet build backend/CarLedger.slnx
dotnet test  backend/CarLedger.slnx
dotnet list  backend/CarLedger.slnx package --vulnerable --include-transitive
```

Stop the running API before `dotnet build` (it locks the output).

## Layout

| Project | Holds |
| --- | --- |
| `CarLedger.Models` | Entities and enums, one folder per context |
| `CarLedger.Database` | `AppDbContext`, one EF configuration per entity, repositories and unit of work, `DataProtector`, migrations, seeders |
| `CarLedger.Infrastructure` | AI providers and file storage (empty until BC-02 / BC-04) |
| `CarLedger.Application` | Use cases, rules, `Result` / `Error` |
| `CarLedger.WebApi` | `Program.cs`, controllers, `ApiController` |
| `tests/CarLedger.Tests` | xUnit tests, mirroring Application |

## Data access

- Read: inject `IReadOnlyRepository<T>`. `Query()` is an untracked `IQueryable`: filter, sort, project to an output and page in the use case, then materialize (`ToListAsync`). All of it runs in SQL. `GetByIdAsync` returns a tracked entity for updates.
- Write: inject `IRepository<T>` (`Add`, `Update`, `Remove`) and call `IUnitOfWork.SaveChangesAsync` once at the end. `Remove` soft-deletes an `AuditableEntity` (`DeletedAt`); soft-deleted rows are hidden from every query.
- `CreatedAt` / `UpdatedAt` are set on save.

## Database

- Sensitive columns (document numbers, owner names, read fields) are marked `IsEncrypted()` in their configuration and stored as AES-GCM text; the key is `Encryption__Key` in `.env` (generate it with the command in `.env.example` and back it up: without it that data cannot be read).
- Catalogs (departments, municipalities, vehicle makes and lines, expense concepts, maintenance types) are loaded from `Seeding/Data/*.json` at API startup; running it again changes nothing.
- Migrations run on Neon's direct endpoint. Export `ConnectionStrings__DatabaseMigrations` from `.env` in the shell first, then:
  `dotnet ef migrations add <Name> -p backend/src/CarLedger.Database -s backend/src/CarLedger.WebApi` and `dotnet ef database update -p backend/src/CarLedger.Database -s backend/src/CarLedger.WebApi`. Neon may answer "Host desconocido" the first time while it wakes up: repeat.

## Authentication and files

- Every route needs a Clerk session token unless it is `[AllowAnonymous]` (`/health`). `Clerk__Authority` (the instance's Frontend API URL) goes in `.env`; the allowed frontend origins are `Clerk:AuthorizedParties` in `appsettings.json`. The first request of a user creates the `User` and its "Cliente ocasional" person.
- Uploaded files are encrypted by `FileStorage` and kept under `data/files/` (gitignored) with random names. Accepted: JPG, PNG, WebP and 1–2 page PDFs up to 5 MB, recognised by their content.
- `node backend/scripts/check-auth.mjs` (API running) checks authentication, the profile endpoints and the cédula flow; `node backend/scripts/check-vehicles.mjs` checks the catalogs and vehicle creation with a real card (`front.jpeg` and `back.jpeg` in `docs/documents/`). Both create and delete their own test users in the Clerk development instance. The vehicles and documents they create stay in the database: clear them by hand on the `dev` branch when needed.
- `rules/vehicle-types.json` (WebApi) holds the vehicle types, their RUNT classes and the modalities; it is loaded and checked at startup.

## AI evaluation harness

`dotnet run --project backend/tools/CarLedger.AiEvaluation` runs the documents of `docs/documents/` (gitignored: personal data) through each provider of `evaluation.json` and prints accuracy per field and time as markdown. Put the pictures and an `expected.json` there (format: `tools/CarLedger.AiEvaluation/expected.example.json`). Options: `--only <Provider>`, `--show-values` (prints wrong values: personal data), `--list-models` (local models that read pictures). Cloud providers need `Ai__OpenAi__ApiKey` / `Ai__Anthropic__ApiKey` in `.env`; without one, that run is skipped. The first local run downloads the model.

## Package versions

Pinned to the net10 releases (Npgsql 10.x, EF Core 10.0.15, Serilog 10.0.0, Swashbuckle 10.3.x): the 11.x packages target net11 and pull a vulnerable `System.Text.Json`. `Microsoft.Bcl.Cryptography` is pinned to 10.0.16 because the version that JwtBearer brings (10.0.2) has a known vulnerability. Revisit when the project moves to .NET 11.
