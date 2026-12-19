# BC-01 — Backend foundation

| Field | Value |
| --- | --- |
| Status | Ready |
| Branch | `spec/bc-01-backend-foundation` |
| Depends on | — |

## Goal

`backend/` exists with the PrepWise layout and rules, builds with 0 warnings, runs against Neon, logs with Serilog and shows Scalar and `/health`. The legacy `web-services/` is gone, and the data worth keeping is in the new solution.

## Scope

**In:**

- Solution `backend/CarLedger.slnx` with `CarLedger.Models`, `.Database`, `.Infrastructure`, `.Application`, `.WebApi` and `tests/CarLedger.Tests`; `Directory.Build.props` (.NET 10, nullable, warnings as errors); `.editorconfig`.
- `Result` / `Error` / `ApiController`; Serilog; OpenAPI + Scalar; health check; `.env` loading (DotNetEnv); `AppDbContext` without entities; Neon connection with retry; launch profile on port 5346; `.env.example`; `backend/README.md`.
- Rescue from `web-services/` into `backend/src/CarLedger.Database/Seed/Data/`, as data only (no code):
  - `divipola.json` (departments and municipalities)
  - the vehicle catalog in `ColombiaVehicleCatalogData.cs`, turned into a JSON file
- Delete `web-services/`.

**Out:**

- Entities, migrations and seeders → BC-03.
- Auth → BC-04.
- AI → BC-02.
- Security middleware → BC-13.

## Decisions

- Copy PrepWise's shape, with the stricter readability rules of `coding-guidelines.md` (multi-line controllers, glossary names, one type per file).
- Same Neon project, **new branch `rebuild`** (decision D-23). The user creates it in the Neon console and puts its connection strings in `.env` (pooled for the app, direct for migrations). On `rebuild` only, the legacy schema `core` and its `__EFMigrationsHistory` are dropped, so BC-03 starts from an empty database. The old branch stays untouched as a backup and is no longer used.
- The legacy period calculations (`VehiclePeriodSummaryCalculator.cs`) are read as reference when writing KB §10 rules in BC-08/12, not copied.

## Tasks

- [ ] 1. Solution, projects, references, `Directory.Build.props`, `.editorconfig`.
- [ ] 2. Packages: Npgsql EF, EFCore.NamingConventions, EF Design, Serilog.AspNetCore, DotNetEnv, OpenApi, Scalar, HealthChecks.NpgSql, xunit, EF InMemory.
- [ ] 3. `Program.cs` (env, Serilog, DbContext, ProblemDetails, OpenAPI/Scalar, health), `appsettings.json`, `launchSettings.json`, `.env.example`.
- [ ] 4. `Shared/Models` (`Result`, `Error`) + `ApiController`; one smoke test.
- [ ] 5. Rescue `divipola.json` and the vehicle catalog as JSON; delete `web-services/`.
- [ ] 6. On the `rebuild` branch: list what exists, show it to the user, then drop the legacy schema `core` and the old migrations history.
- [ ] 7. `backend/README.md`; root README status.

## Acceptance criteria

- [ ] AC1 — `dotnet build backend/CarLedger.slnx` → 0 warnings; `dotnet test` green.
- [ ] AC2 — `dotnet run` opens Scalar at `/scalar/v1`.
- [ ] AC3 — `GET /health` → `Healthy` against Neon.
- [ ] AC4 — `dotnet list backend/CarLedger.slnx package --vulnerable --include-transitive` → none.
- [ ] AC5 — `web-services/` no longer exists; the two JSON data files are in `backend/` and parse.
- [ ] AC6 — `/health` runs against the `rebuild` branch, which has no legacy tables; the old branch is unchanged.

## Follow-ups

## Close-out
