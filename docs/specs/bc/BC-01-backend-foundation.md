# BC-01 — Backend foundation

| Field | Value |
| --- | --- |
| Status | Done |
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
- [x] 6. On the Neon branch (`dev`): list what exists, show it to the user, then drop the legacy schema `core` and the old migrations history.
- [x] 7. `backend/README.md`; root README status.

## Acceptance criteria

- [x] AC1 — `dotnet build backend/CarLedger.slnx` → 0 warnings; `dotnet test` green.
- [x] AC2 — `dotnet run` opens Swagger at `/swagger`.
- [x] AC3 — `GET /health` → `Healthy` against Neon.
- [x] AC4 — `dotnet list backend/CarLedger.slnx package --vulnerable --include-transitive` → none.
- [x] AC5 — Repository tests: `Remove` on an auditable entity sets `DeletedAt` and the query filter hides it; nothing is written until `SaveChangesAsync`.
- [x] AC6 — `/health` runs against the Neon branch (`dev`, the "rebuild" branch of D-23), which has no legacy tables; the old branch is unchanged.

## Follow-ups

- The Neon branch D-23 calls `rebuild` is named `dev` in the console (child of `production`, which keeps the legacy schema as a backup). BC-03 and BC-14 still say `rebuild`; fix the wording when each starts. BC-14: `production` already exists and holds the legacy schema, so decide then whether to reuse or recreate it.
- The first `/health` after start answers `Unhealthy` (Neon waking up, name resolution) and the next ones `Healthy`. If it bothers the deployment, tune the health check timeout there.

## Close-out

- AC1: `dotnet build` 0 warnings, `dotnet test` 12 passed. AC4: `dotnet list ... --vulnerable --include-transitive` → none in the six projects.
- AC2: Swagger answers 200 at `/swagger`. AC3: `/health` → `Healthy` against Neon (from the second call, see Follow-ups).
- AC5: `RepositoryTests` — nothing is written before `SaveChangesAsync`; `Remove` sets `DeletedAt` and the query filter hides the row; plain entities are deleted for real.
- AC6: on `dev` the schema `core` (33 tables, test data: 4 users, 4 vehicles) was dropped with the user's OK; the database is empty and `/health` is `Healthy`. `production` still has its 33 tables.
- Data access (task 5): the read repository exposes `Query()` (untracked `IQueryable`) so use cases filter, project and page in SQL; agreed with the user.
- Packages pinned to net10 versions (11.x target net11 and pull a vulnerable `System.Text.Json`).
