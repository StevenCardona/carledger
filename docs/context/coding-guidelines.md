# Coding guidelines

How code is written and where it goes, in the backend and the frontend. Every agent and every person follows this when adding a spec, a module, a component or an AI feature. It complements [`AGENTS.md`](../../AGENTS.md) (golden rule, workflow) and the architecture docs ([`bc/architecture.md`](bc/architecture.md), [`frontend/architecture.md`](frontend/architecture.md)).

The project will grow large: many modules, many components, more AI. The goal is that anyone can find any piece in seconds, read it without effort, add a module without asking where things go, and remove one without breaking others.

---

## 1. Readability first

Code is read far more often than it is written. Prefer the version that a new reader understands at once, even if it is longer.

### 1.1 No one-liners that hide steps

Each step gets its own line and, when it produces a value, a variable with a clear name.

```csharp
// Not this
[HttpPost]
public async Task<IActionResult> Create(CreateVehicleInput input, CancellationToken cancellationToken) =>
    FromResult(await createVehicleUseCase.ExecuteAsync(CurrentUserId, input, cancellationToken));

// This
[HttpPost]
public async Task<IActionResult> Create(CreateVehicleInput input, CancellationToken cancellationToken)
{
    Result<VehicleOutput> result = await createVehicleUseCase.ExecuteAsync(
        CurrentUserId,
        input,
        cancellationToken);

    return FromResult(result);
}
```

```tsx
// Not this
<Button onClick={() => mutate({ id, amount: Number(value) }, { onSuccess: () => toast.success(t('saved')) })} />

// This
function handleSave() {
  const amount = Number(value);

  saveExpense.mutate(
    { id, amount },
    { onSuccess: showSavedToast },
  );
}

<Button onClick={handleSave} />
```

Rules:

- No expression-bodied members in C# (lambdas excepted); braces always in C# and TypeScript.
- A call is not passed as the argument of another call when the inner one does real work (`Map(await Load(...))` → two lines).
- Long calls break one argument per line.
- LINQ and array chains with more than one step: one operator per line.
- No nested ternaries. No `&&` chains of more than two conditions in JSX; compute a named boolean first.
- Early returns instead of nested `if`s.
- Lines up to ~120 characters.
- A method or function does one thing; if it passes ~30 lines or needs a comment to separate parts, split it into well-named private methods or functions.

### 1.2 Abstraction that helps tests, nothing more

- Controllers bind input, call one use case, keep the result in a variable and return it. No logic.
- Use cases are concrete classes, injected straight into the controller (no `I<Name>UseCase`). They receive their dependencies in the constructor and are tested directly.
- Data access: queries through `IReadOnlyRepository<T>`; changes through `IRepository<T>` and one `IUnitOfWork.SaveChangesAsync` at the end of the use case. A use case that only reads injects only read-only repositories.
- Pure rules (calculations, verification, legal resolution) are static functions in their own files, tested without a database.
- Interfaces only where AGENTS.md allows them (`IAiProvider`, the repositories and the unit of work).

```csharp
public sealed class RecordFuelLogUseCase(
    IReadOnlyRepository<Vehicle> vehicleRepository,
    IRepository<FuelLog> fuelLogRepository,
    IUnitOfWork unitOfWork)
{
    // read the vehicle → validate → fuelLogRepository.Add(fuelLog) → await unitOfWork.SaveChangesAsync(...)
}
```

## 2. Names

All identifiers in English, taken from the domain or from the action being done. A name must say what the thing is without reading its code.

### 2.1 Banned or suspicious names

| Do not use | Why | Use instead |
| --- | --- | --- |
| `candidates`, `candidate` | Means nothing in our domain | What they are: `matchingModels`, `possibleWorkshops`, `vehiclesToNotify` |
| `data`, `info`, `item`, `obj`, `value` (alone), `stuff`, `temp` | Says nothing | `vehicle`, `fuelLog`, `readFields`, `quotaPeriod` |
| `manager`, `helper`, `util`, `handler`, `processor`, `service` (as a vague suffix) | Hides what it does | Name by the action: `RegistrationCardVerifier`, `formatCop` |
| `db`, `ct`, `x`, `e`, `res`, `req`, `cb` | Abbreviations | `dbContext`, `cancellationToken`, `vehicle`, `error`, `response` |
| `result2`, `newData`, `finalList` | Versions instead of meaning | Name the meaning: `verifiedFields`, `activeVehicles` |

Exceptions: `id`, `url`, `km`, `cop`, `ai` and framework names (`HttpContext`, `onClick`).

### 2.2 Shape of names

- Classes and types: nouns (`FuelLog`, `ObligationStatus`). Use cases: verb + noun + `UseCase` (`RecordFuelLogUseCase`). Rules: what they compute (`KmPerGallonRule`, `RegistrationCardVerification`).
- Methods and functions: verbs (`CalculateNextDueDate`, `formatDate`). Async C# methods end in `Async`.
- Booleans: `is`, `has`, `can`, `should` (`isInOwnerName`, `hasFullTank`).
- Collections: plural (`vehicles`, `entries`). Maps: `xById`.
- React components: PascalCase nouns (`VehicleCard`). Hooks: `use` + what they give (`useVehicle`, `useRecordFuelLog`). Event handlers: `handle` + event (`handleSave`); props for events: `on` + event (`onSave`).

### 2.3 Domain glossary (Spanish → code)

User-visible words follow KB §14; code uses these English names everywhere (entities, tables, routes, files, variables).

| Domain (Spanish) | Code (English) |
| --- | --- |
| Tarjeta de propiedad (licencia de tránsito) | `RegistrationCard` |
| Cédula | `IdentityCard` |
| Licencia de conducción ("pase") | `DrivingLicence` |
| Verificación de la tarjeta | `RegistrationCardVerification` |
| Lectura de tarjeta (pendiente de crear el vehículo) | `CardReading` |
| Tipo de vehículo | `VehicleType` |
| A qué se dedica (modalidad) | `Modality` / `VehicleModality` |
| Servicio (particular / público) | `ServiceType` (`Private`, `Public`) |
| Documento legal (SOAT, técnico-mecánica…; "Documentos" en pantalla) | `Obligation` |
| Documento con foto (tarjeta, cédula, licencia) | `Document` |
| Regla legal | `LegalRule` |
| Avalúo | `TaxAppraisal` |
| Pico y placa | `DrivingRestriction` |
| Lectura de kilometraje | `OdometerReading` |
| Foto del vehículo | `VehiclePhoto` |
| Tanqueo | `FuelLog` |
| Gasto | `Expense` |
| Ingreso puntual | `Income` |
| Producido | `Takings` |
| Cuota fija | `FixedQuota` (direction `Incoming` / `Outgoing`) |
| Excepción de una cuota | `FixedQuotaEntry` |
| Te deben / Debes | `AmountOwedToYou` / `AmountYouOwe` |
| Rodamiento / administración | `AffiliationFee` |
| Mantenimiento | `MaintenanceRecord` |
| Plan de mantenimiento | `MaintenancePlanItem` |
| Taller | `Workshop` |
| Conductor o ayudante | `Person` (role `Driver` / `Helper`) |
| Cliente ocasional | `Person` with `IsGenericClient` |
| Asignación | `DriverAssignment` |
| Pendientes | `Upcoming` |
| Días de aviso | `AlertLeadDays` |
| Consejo | `Tip` |
| Valor estimado (depreciación) | `EstimatedValue` |

A new domain word is added here before it is used in code.

## 3. Comments and documentation in code

- Comments explain **why**, never what the next line does.
- Backend: `/// <summary>` on every use case, rule, entity and controller action (the action summary shows in Swagger). Business rules cite their source: `// KB §7.3` or `// colombia-normativa §5`.
- Frontend: JSDoc on exported hooks, utils and on component props that are not obvious.
- A module with a non-obvious flow (vehicle registration and verification, fixed quotas, legal rules) gets a short `README.md` in its folder: what it does, main flow, where the rules live. Other modules do not.
- No commented-out code; git keeps history.

## 4. Files: one thing per file

- **One public type per file**, file name = type name (C#: `FuelLog.cs`; TS: one component per file).
- **Small files.** Guide: component or class ≤ ~200 lines, then split.
- **No catch-all files.** A file named `types.ts`, `helpers.cs`, `utils.ts` or `common.ts` with unrelated things is not allowed.

## 5. Grouping: a folder when it groups, not for one file

- **Flat until it hurts.** While a folder has up to ~6–8 files of the same kind, keep it flat.
- **Group by what belongs together**, not by file type: when a component is made of 3–4 sub-components used only by it, they go in a folder named after the main component. When several hooks serve the same screen or resource, they can share a folder.
- **No folder for a single file.**
- **Never cross into another module's private folders.** What two modules need goes to `shared/` (frontend) or `Shared/` (backend).

## 6. Backend structure

```text
backend/src/
  CarLedger.Models/
    <Context>/                      e.g. Vehicles/
      Vehicle.cs                    one entity per file
      VehicleDraft.cs
      Enums/                        only when the context has enums
        ServiceType.cs              one enum per file
        VehicleStatus.cs
    Shared/
      Entity.cs
      AuditableEntity.cs
  CarLedger.Database/
    AppDbContext.cs
    <Context>/
      VehicleConfiguration.cs       one EF configuration per entity
    Shared/
      Encryption/EncryptedStringConverter.cs
      Repositories/
        IReadOnlyRepository.cs      queries
        IRepository.cs              Add / Update / Remove (soft delete for auditable entities)
        Repository.cs               one generic implementation over AppDbContext
        IUnitOfWork.cs
        UnitOfWork.cs               SaveChangesAsync
    Migrations/
    Seeding/
      Data/                         divipola.json, vehicle-catalog.json
  CarLedger.Infrastructure/
    Ai/
      IAiProvider.cs
      LmKit/  OpenAi/  Anthropic/
    Files/FileStorage.cs
  CarLedger.Application/
    <Context>/
      README.md                     only for non-obvious flows
      UseCases/
        RegisterVehicle/            one folder per use case
          RegisterVehicleUseCase.cs
          RegisterVehicleInput.cs
          RegisterVehicleOutput.cs  only if not shared
      Outputs/
        VehicleOutput.cs            outputs shared by several use cases
      Rules/
        RegistrationCardVerification.cs   one rule per file, pure, unit-tested
      <Feature>/                    when the context grows: same layout per feature
    Shared/
      Results/Result.cs  Results/Error.cs
  CarLedger.WebApi/
    <Context>/
      VehiclesController.cs         one controller per context or feature
    Shared/
      ApiController.cs
      Auth/  Security/
    rules/                          legal rules JSON (KB §6.2)
tests/CarLedger.Tests/
  <Context>/                        mirrors Application
    UseCases/RegisterVehicleUseCaseTests.cs
    Rules/RegistrationCardVerificationTests.cs
  Shared/                           TestDb, FakeAiProvider, fixtures
```

- **Validation** lives inside the use case (private methods returning `Error`), or in a pure rule in `Rules/` when two use cases share it. No FluentValidation, no validator classes per input.
- **Mapping** entity → output is a static method on the output (`VehicleOutput.FromEntity(vehicle)`), never inline object soup in the controller.
- **Grow a context by feature:** when `Vehicles/UseCases/` passes ~15 use cases, split into `Vehicles/Registration/`, `Vehicles/Odometer/`… each with its own `UseCases/`, `Rules/`.

## 7. Frontend structure

```text
web/src/
  app/                    Next.js routes only: page.tsx and layout.tsx render a screen from a module, nothing else
  modules/                one folder per feature module
    vehicles/
      README.md           only for non-obvious flows (registration + verification)
      screens/            one file per route-level screen
        VehicleListScreen.tsx
        VehicleDetailScreen.tsx
        AddVehicleScreen.tsx
      components/
        VehicleCard.tsx                 standalone component: flat
        VehicleStatusBadge.tsx
        AddVehicleWizard/               composite component: folder
          AddVehicleWizard.tsx          main component, same name as the folder
          CardCaptureStep.tsx
          VehicleFormStep.tsx
          CardDifferencesStep.tsx
      hooks/
        vehicleQueryKeys.ts
        useVehicles.ts                  one hook per file
        useVehicle.ts
        useRegisterVehicle.ts
        addVehicle/                     hooks that serve one flow, grouped when they are several
          useVehicleDraft.ts
          useCardReading.ts
      apis/
        vehiclesApi.ts                  endpoint functions of one resource, through shared/api/httpClient
        vehicleDraftsApi.ts
      models/
        vehicle.ts                      the Vehicle type and the sub-types and string unions only it uses
        vehicleDraft.ts
      schemas/
        vehicleFormSchema.ts            zod schemas, one per form
      constants/
        modalityOptions.ts              option lists, label keys, fixed values of the module
      utils/
        mapReadFieldsToForm.ts          one purpose per file
      tests/                            mirrors the folders above
  shared/                 used by 2+ modules; never imports a module
    api/  components/  hooks/  utils/  constants/limits.ts  models/
  components/ui/          shadcn generated components (themed)
  providers/              app-wide providers: Clerk, React Query, toasts
  lib/                    setup of third-party libraries (shadcn `cn`, Clerk localization)
  store/                  only if a global client store is ever approved (not in v1)
```

What goes in each file of a module:

| Folder | Contains | Never contains |
| --- | --- | --- |
| `screens/` | Smart components: call hooks, choose state (loading, empty, error, ready), compose components | API calls, formatting logic, zod |
| `components/` | Dumb components: props in, events out | Hooks that fetch data, API calls |
| `hooks/` | One React Query hook or one piece of screen logic per file; query keys in `<module>QueryKeys.ts` | JSX |
| `apis/` | Plain functions that call endpoints through `httpClient` and return typed data | React, state |
| `models/` | TypeScript types and string-literal unions **of that model** | zod, enums with labels, functions, constants |
| `schemas/` | zod schemas for forms and their inferred types | API calls |
| `constants/` | Option lists, label keys, fixed module values | Logic |
| `utils/` | Pure functions, one purpose per file | React, API calls |
| `tests/` | Vitest tests of utils, schemas, hooks logic | — |

Rules:

- **Flow:** screen → hooks → apis → `shared/api/httpClient` → `/api/...`.
- **No barrel files** (`index.ts` re-exports): imports point to the real file.
- **Named exports** only.
- **Reuse before writing:** look in `shared/components/` first (DESIGN §6.10). A different tone, size or icon is a prop; a different content or behaviour is another component.
- **Import alias** `@/` from `src/`; imports between modules only through `shared/`.
- **Text** only from `messages/es.json`.

## 8. Adding things — where and how

| I need to add… | Backend | Frontend |
| --- | --- | --- |
| A new context / module | `<Context>/` folder in each project that needs it + controller + tests folder; register use cases in `DependencyInjection.cs` | `modules/<module>/` with only the folders it uses; route files in `app/` |
| An endpoint | Use case folder → controller action (multi-line, §1.1) → tests → `api-reference.md` | Function in `apis/` → hook in `hooks/` → use in a screen |
| A business calculation | Pure rule in `Application/<Context>/Rules/` + unit tests | Never: the frontend shows what the API returns |
| A legal value or rule | JSON in `WebApi/rules/` (bc/workflow.md) | — |
| An AI operation | Use case + output record + JSON schema + prompt in `prompts.json`, through `IAiProvider` | A hook that calls the endpoint; show reading and differences |
| A component used by one screen | — | `modules/<module>/components/` (folder if composite) |
| A component used by two modules | — | `shared/components/` |
| A user-visible text | Error `detail` in Spanish in the use case | `messages/es.json` |
| A new domain word | Glossary in §2.3 first | Same |

## 9. Before committing

- [ ] No one-liners hiding steps; no nested ternaries; names from the glossary
- [ ] One public type per file; no catch-all files; folders only where they group
- [ ] Summaries / JSDoc where §3 asks; module README if the flow is not obvious
- [ ] Tests next to what changed; build, lint and tests green
