# BC — Architecture

How the backend is built. Same layers, patterns and conventions as PrepWise (and rag-portal). Domain rules: [`../knowledge-base/carledger.md`](../knowledge-base/carledger.md). Decisions: [`../decisions.md`](../decisions.md).

---

## Stack

| Concern | Choice |
| --- | --- |
| API | ASP.NET Core Web API (.NET 10), controllers |
| Database | PostgreSQL on Neon · EF Core (Npgsql) · snake_case (`EFCore.NamingConventions`) · jsonb where a value has no identity |
| Auth | Clerk: the frontend signs in with Clerk and sends the session JWT; the API validates it (`JwtBearer` against Clerk's JWKS) — no Identity, no own passwords |
| Data access | `IReadOnlyRepository<T>` (queries) and `IRepository<T>` + `IUnitOfWork` (changes), generic, over `AppDbContext` (decision D-26) |
| Validation | Inside use cases, returning `Result` / `Error` with a stable `code` — no FluentValidation |
| Mapping | By hand in the use case — no mapper library |
| Logging | Serilog (console + daily file in `logs/`) |
| API docs | Swagger UI (Swashbuckle) at `/swagger`, Development only (decision D-27) |
| Health | `AspNetCore.HealthChecks.NpgSql` at `/health` |
| Local secrets | `DotNetEnv` loads the repo-root `.env` |
| AI | `IAiProvider` → `LmKitAiProvider` (LM-Kit.NET, vision model, CUDA) · `OpenAiAiProvider` · `AnthropicAiProvider` — final model after BC-02 |
| Files | Documents and receipts behind one concrete class `FileStorage`: local disk under `data/`; private cloud storage when deployment needs it |
| Tests | xUnit + EF Core InMemory + `FakeAiProvider`; rule tables tested with fixtures |

## Solution

```text
backend/
  CarLedger.slnx  Directory.Build.props  .editorconfig  README.md
  src/
    CarLedger.Models          Entities + enums
    CarLedger.Database        AppDbContext, EF configurations, repositories + unit of work, migrations, seeders (DIVIPOLA, vehicle catalog, expense concepts, maintenance types), `DataProtector` (column encryption)
    CarLedger.Infrastructure  AI providers, file storage
    CarLedger.Application     Use cases + pure domain rules (legal resolution, calculations, projections)
    CarLedger.WebApi          Controllers, Shared/Security, Program.cs, appsettings.json, prompts.json, rules/*.json
  tests/
    CarLedger.Tests
```

### References

```text
WebApi ──► Application ──► Database ──────► Models
                      └──► Infrastructure ─► Database (only for DataProtector) ─► Models
```

Each layer only uses the layers below it. WebApi references Database and Infrastructure only to register them in `Program.cs`. Application reaches the database only through the repositories and the unit of work of `CarLedger.Database` (see *Use case shape*).

### Folders — same pattern in every project

`<Context>/…` + `Shared/…`. Contexts:

| Context | Owns |
| --- | --- |
| `Profile` | Current user (created on first request from the Clerk token), onboarding, alert lead days, consent |
| `Catalog` | Departments/municipalities (DIVIPOLA), vehicle classes, makes and models, expense concepts, maintenance types |
| `Vehicles` | Vehicles, photos, odometer readings, registration-card reading |
| `Legal` | Legal rules (loaded from JSON), obligations per vehicle, legal monthly cost, pico y placa |
| `Movements` | Fuel logs, expenses, incomes, fixed quotas |
| `Maintenance` | Records, workshops, plan items, projections, workshop comparison |
| `People` | Drivers and helpers, assignments, licences |
| `Dashboard` | Read-only figures that need several contexts: dashboard, vehicle figures and summary, upcoming ("Pendientes"), tips |

```text
CarLedger.Application/
  Vehicles/
    UseCases/
      CreateVehicle/
        CreateVehicleUseCase.cs    # class = folder name + UseCase
        CreateVehicleInput.cs      # Input / Output only when needed
    VehicleOutput.cs               # outputs shared by several use cases of the context
    Rules/                         # pure rules used by 2+ use cases, unit-tested
  Shared/
    Results/                       # Result, Error (coding-guidelines §6)
```

### Use case shape

- Receives the acting user's id (`actorId`, resolved from the Clerk `sub`) and filters every query by it; a foreign id → `Error.NotFound` (404).
- Returns `Result` / `Result<T>`; expected failures are `Error.Validation|NotFound|Conflict|Busy(...)` with a stable `code` (`context.reason`) and a Spanish `detail` ready to show (Spanish-only UI, like rag-portal).
- Queries through `IReadOnlyRepository<T>`; inserts, updates and deletes through `IRepository<T>`, committed once at the end with `IUnitOfWork.SaveChangesAsync`. A use case that only reads never injects `IRepository<T>` or `IUnitOfWork`. `Remove` soft-deletes auditable entities.
- Use cases are concrete classes (no `I<Name>UseCase`), registered in `Application/DependencyInjection.cs` and injected straight into controllers.
- Controllers: bind → call use case with `CurrentUserId` → `FromResult(...)`. No rules in controllers.
- Reads: `AsNoTracking`; filter, sort and page **in SQL**, never in memory. How the read repository exposes projection and paging is settled in BC-01.

## Legal rules engine

- `WebApi/rules/` holds the JSON files of KB §6.2 (reference values, vehicle types and modalities, national, per department, per municipality, depreciation, maintenance intervals, soft-warning limits of movements in `movement-warnings.json`) plus `rules/schema/*.json` (JSON Schema for editors; the API checks the same in code). Only files with verified content exist (BC-07: `national.json` and `municipalities/11001.json`, `05001.json`; BC-09: `movement-warnings.json`; BC-11: `maintenance.json`, reference intervals that are not official; no `reference-values.json` or department files yet). Loaded and validated at startup; an invalid file stops the API with a message naming file and field. Changing a rule = edit JSON + tests + restart; no code, no migration.
- `Application/Legal/Rules/` resolves, for one vehicle and one date, the applicable rule per obligation type: filter by jurisdiction (municipality → department → national, most specific wins), type/group, service, modality, fuel, displacement, age or model year, appraisal range and validity dates.
- Outputs per obligation: next due date, estimated annual amount (or none), rule `id`, source and validity. Amounts in COP, SMDLV/SMMLV/UVT multiples or % of a base are converted with the yearly reference values.
- What the user paid always wins over the estimate. A payment stores its real amount and the rule `id`; nothing already recorded is recomputed when rules change (KB §6.4). Tests use rule fixtures per city.

## Fixed quotas (recurring payments)

Incomes and expenses that repeat (`FixedQuota`, direction in/out). Expected quotas are **computed on read** from amount, frequency, days and from/to — no row per day. Only exceptions and changes are stored (`FixedQuotaEntry`: not paid, partial, not applicable, payment of debt, write-off, and amount change, pause and resume from a date). Balances and monthly paid amounts are pure functions in `Application/Movements/Rules/` with unit tests.

## Documents

Registration cards, ID cards (cédulas) and driving licences (front + back, image or PDF) are stored through `FileStorage` (local `data/` in development, private object storage in production `[decide at deploy]`), encrypted at rest, served only through an authenticated endpoint. PDFs are rendered to images before the AI call. Older documents are kept as history. Sensitive columns use an EF Core value converter that encrypts with the app key (search by plate is fine; document numbers are never searched).

## Vehicle verification

Creating a vehicle = upload card → AI reading → form → `VerifyRegistrationCard` rule (pure function, unit-tested): normalised comparison of the must-match fields from `rules/vehicle-types.json`, plus owner vs the user's cédula when "in my name". Any mismatch → `Error.Validation` with `code` `vehicle.card_mismatch` and the list of fields; no override. There are no drafts: the reading is a stored, unconfirmed card (`Document` without `ConfirmedAt`) that the create call references; if the AI is unavailable the user retries the upload.

## Calculations

All formulas of KB §10 live as pure functions in `Application/<Context>/Rules/` (period km, km per gallon, cost per km, monthly costs, result by use, depreciation, km-per-day projection) with unit tests. No calculation in the frontend.

## Configuration

| Section | File | Holds |
| --- | --- | --- |
| `ConnectionStrings:Database` | `.env` | Neon connection string |
| `Encryption:Key` | `.env` | Key for document files and sensitive columns (AES-GCM) |
| `Clerk` | `appsettings.json` (+ `.env`) | `Authority` (issuer), `AuthorizedParties` (allowed frontend origins) |
| `Ai` | `appsettings.json` (+ `.env` for `Ai__ApiKey`) | `Provider`, `Model`, `GpuLayers` (LM-Kit only), `RequestTimeoutSeconds`, `JsonRetries`, `MaxOutputTokens`. The evaluation harness reads one key per provider (`Ai__OpenAi__ApiKey`, `Ai__Anthropic__ApiKey`) |
| `Security`, `RateLimits`, `Cors`, `Uploads` | `appsettings.json` | Same meaning as in PrepWise; `Uploads` = image size and count limits |
| Prompts | `prompts.json` | `Version` + one prompt per AI operation, hot reload |
| Legal rules | `rules/*.json` | See above |

Domain limits (field lengths, amount range) are constants next to the rule that uses them, not configuration.

## Startup (`Program.cs`)

Load `.env` → config → Serilog → `AddDatabase` / `AddInfrastructure` / `AddApplication` → load and validate legal rules → `AddApiSecurity` (Clerk JWT, fallback policy, headers, rate limits) → controllers (enums as strings) → ProblemDetails, Swagger, health → seed catalog → pipeline.

## Ports

API `http://localhost:5346`. Web `http://localhost:3001` (rag-portal 5146/5173, PrepWise 5246/3000).
