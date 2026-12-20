# BC-01 — Backend foundation

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/bc-01-backend-foundation` |
| Depends on | — |

## Goal

`backend/` exists with the PrepWise layout and rules, builds with 0 warnings, runs against Neon, logs with Serilog and shows Swagger and `/health`. Use cases have the data-access base they will use: read-only and writable repositories plus a unit of work.

## Scope

**In:**

- Solution `backend/CarLedger.slnx` with `CarLedger.Models`, `.Database`, `.Infrastructure`, `.Application`, `.WebApi` and `tests/CarLedger.Tests`; `Directory.Build.props` (.NET 10, nullable, warnings as errors); `.editorconfig`.
- `Result` / `Error` / `ApiController`; Serilog; Swagger UI (Swashbuckle, Development only, D-27); health check; `.env` loading (DotNetEnv); `AppDbContext` without domain entities; Neon connection with retry; launch profile on port 5346; `.env.example`; `backend/README.md`.
- Data access (D-26): `Models/Shared/Entity.cs` and `AuditableEntity.cs` (base classes only); `Database/Shared/Repositories/` with `IReadOnlyRepository<T>`, `IRepository<T>`, `Repository<T>`, `IUnitOfWork`, `UnitOfWork`, registered in DI. Ported from the legacy (below) to `coding-guidelines.md` (no expression-bodied members, glossary names).
- The seed data already in `backend/src/CarLedger.Database/Seeding/Data/` (`divipola.json`, `vehicle-catalog.json`, rescued in `chore/legacy-cleanup`, D-25) stays as is; BC-03 seeds it.

**Out:**

- Domain entities, migrations and seeders → BC-03.
- Auth → BC-04.
- AI → BC-02.
- Security middleware → BC-13.

## Decisions

- Copy PrepWise's shape, with the stricter readability rules of `coding-guidelines.md` (multi-line controllers, glossary names, one type per file).
- Same Neon project, **new branch `rebuild`** (decision D-23). The user creates it in the Neon console and puts its connection strings in `.env` (pooled for the app, direct for migrations). On `rebuild` only, the legacy schema `core` and its `__EFMigrationsHistory` are dropped, so BC-03 starts from an empty database. The old branch stays untouched as a backup and is no longer used.
- Legacy sources to port, from git history (`git show 6d64548:<path>`):
  - `web-services/src/CarLedger.WebServices.Domain/Ports/IReadOnlyRepository.cs`, `IRepository.cs`, `IUnitOfWork.cs`
  - `web-services/src/CarLedger.WebServices.Persistence/Repositories/Repository.cs`, `UnitOfWork/UnitOfWork.cs`
  - `web-services/src/CarLedger.WebServices.Domain/Entities/Common/Entity.cs`, `AuditableEntity.cs`
- The legacy `ListAsync` loads whole entities in memory. Before task 5, propose to the user how the read repository supports projection and paging in SQL (architecture.md, *Use case shape*).
- Reference only, not copied, for later specs: `web-services/src/CarLedger.WebServices.Application/Vehicles/Summary/VehiclePeriodSummaryCalculator.cs` (KB §10 rules) and `.../Vehicles/ColombiaCalendar.cs` (Bogotá time zone on Windows and Linux).

## Tasks

- [x] 1. Solution, projects, references, `Directory.Build.props`, `.editorconfig`.
- [x] 2. Packages: Npgsql EF, EFCore.NamingConventions, EF Design, Serilog.AspNetCore, DotNetEnv, Swashbuckle.AspNetCore, HealthChecks.NpgSql, xunit, EF InMemory.
- [x] 3. `Program.cs` (env, Serilog, DbContext, ProblemDetails, Swagger, health), `appsettings.json`, `launchSettings.json`, `.env.example`.
- [x] 4. `Shared/Results` (`Result`, `Error`) + `ApiController`; one smoke test.
- [x] 5. Base entities, repositories and unit of work ported from the legacy; tests with a test-only entity (add, update, soft delete on `Remove`, one save).
- [ ] 6. On the `rebuild` branch: list what exists, show it to the user, then drop the legacy schema `core` and the old migrations history.
- [ ] 7. `backend/README.md`; root README status.

## Acceptance criteria

- [ ] AC1 — `dotnet build backend/CarLedger.slnx` → 0 warnings; `dotnet test` green.
- [ ] AC2 — `dotnet run` opens Swagger at `/swagger`.
- [ ] AC3 — `GET /health` → `Healthy` against Neon.
- [ ] AC4 — `dotnet list backend/CarLedger.slnx package --vulnerable --include-transitive` → none.
- [ ] AC5 — Repository tests: `Remove` on an auditable entity sets `DeletedAt` and the query filter hides it; nothing is written until `SaveChangesAsync`.
- [ ] AC6 — `/health` runs against the `rebuild` branch, which has no legacy tables; the old branch is unchanged.

## Follow-ups

## Close-out
