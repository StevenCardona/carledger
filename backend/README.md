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
| `CarLedger.Models` | Entities and enums (`Entity`, `AuditableEntity` so far) |
| `CarLedger.Database` | `AppDbContext`, repositories and unit of work, migrations, seed data |
| `CarLedger.Infrastructure` | AI providers and file storage (empty until BC-02 / BC-04) |
| `CarLedger.Application` | Use cases, rules, `Result` / `Error` |
| `CarLedger.WebApi` | `Program.cs`, controllers, `ApiController` |
| `tests/CarLedger.Tests` | xUnit tests, mirroring Application |

## Data access

- Read: inject `IReadOnlyRepository<T>`. `Query()` is an untracked `IQueryable`: filter, sort, project to an output and page in the use case, then materialize (`ToListAsync`). All of it runs in SQL. `GetByIdAsync` returns a tracked entity for updates.
- Write: inject `IRepository<T>` (`Add`, `Update`, `Remove`) and call `IUnitOfWork.SaveChangesAsync` once at the end. `Remove` soft-deletes an `AuditableEntity` (`DeletedAt`); soft-deleted rows are hidden from every query.
- `CreatedAt` / `UpdatedAt` are set on save.

## AI evaluation harness

`dotnet run --project backend/tools/CarLedger.AiEvaluation` runs the documents of `docs/documents/` (gitignored: personal data) through each provider of `evaluation.json` and prints accuracy per field and time as markdown. Put the pictures and an `expected.json` there (format: `tools/CarLedger.AiEvaluation/expected.example.json`). Options: `--only <Provider>`, `--show-values` (prints wrong values: personal data), `--list-models` (local models that read pictures). Cloud providers need `Ai__OpenAi__ApiKey` / `Ai__Anthropic__ApiKey` in `.env`; without one, that run is skipped. The first local run downloads the model.

## Package versions

Pinned to the net10 releases (Npgsql 10.x, EF Core 10.0.15, Serilog 10.0.0, Swashbuckle 10.3.x): the 11.x packages target net11 and pull a vulnerable `System.Text.Json`. Revisit when the project moves to .NET 11.
