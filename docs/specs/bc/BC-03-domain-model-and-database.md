# BC-03 — Domain model & database

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-03-domain-model-and-database` |
| Depends on | BC-01 |

## Goal

Every entity of KB §12 exists in code and in the Neon `dev` branch with its EF configuration, the first migration is applied, sensitive columns are encrypted and the catalogs are seeded.

## Scope

**In:**

- Entities and enums in `CarLedger.Models` (KB §12): User (with `AlertLeadDays`), Department, Municipality, VehicleMake, VehicleModel, Vehicle, VehiclePhoto, VehicleModality, OdometerReading, Obligation, Document, FuelLog, Expense, Income, FixedQuota, FixedQuotaEntry, MaintenanceRecord (+ performed types), MaintenancePlanItem, Workshop, Person, DriverAssignment, Attachment.
- EF configurations in `CarLedger.Database/<Context>/`: snake_case, `numeric(14,2)` money, `date` for business dates, `timestamptz` UTC, jsonb only for values without identity (card fields read, modality data, licence categories), soft-delete query filters, unique indexes for concurrency rules (active plate per account, document number per account, one current document per owner and type).
- `DataProtector` (AES-GCM, key from `Encryption:Key`) + EF value converter for sensitive columns (document numbers, owner names, birth dates, read fields of identity documents).
- First migration on the Neon `dev` branch.
- Seeders (idempotent): DIVIPOLA, makes and models (from `Database/Seeding/Data/`, rescued in `chore/legacy-cleanup`; the catalog lacks bus, truck and many motorbike makes, complete it here), expense concepts and categories (KB §7.2), maintenance types (KB §8.1).

**Out:** endpoints (BC-04 on), legal rule JSON files (BC-07; rules are not tables), file storage (BC-04).

## Decisions

- Expected fixed quotas are computed on read: no table of daily quotas (architecture.md).
- Odometer readings and quota entries are append-only (no update, no soft delete).
- `User.AlertLeadDays` is one of 5, 10, 15, 20, default 15 (D-31); `VehiclePhoto` allows at most 5 per vehicle and one cover (D-33), checked in the use case.

## Tasks

- [ ] 1. Entities and enums
- [ ] 2. EF configurations, indexes and query filters
- [ ] 3. `DataProtector` + value converter + tests (round trip; column holds ciphertext)
- [ ] 4. Migration `InitialSchema`; apply to `dev`
- [ ] 5. Seeders + tests
- [ ] 6. Update architecture.md if anything differs

## Acceptance criteria

- [x] AC1 — `dotnet ef database update` on the Neon `dev` branch creates every table; table list matches KB §12 (screenshot or `\dt` output in close-out)
- [x] AC2 — Seeds: departments and municipalities match `divipola.json`; concepts and maintenance types match the KB; running seeds twice adds nothing
- [x] AC3 — A test inserts a person with a document number and reads the raw column: it is not the plain value; reading through EF returns the plain value
- [x] AC4 — Unique indexes reject a second active vehicle with the same plate in one account (test)
- [x] AC5 — Build 0 warnings, tests green

## Follow-ups

- Key rotation (the version byte of each stored value is ready for it) — D-37.
- Catalog lines of older vehicles, vans, trucks and buses come from market knowledge, not a published list: review them with real users. Makes without lines (Bera, Vento, Ceronte, Fratelli, SYM, Kymco, Voge, CFMOTO, Vaisand, Kameyo, Forland, FAW) stay as free text until their lines are known.
- A real-Postgres test project (Testcontainers) would turn AC3 and AC4 into repeatable tests; there is no Docker on the dev machine today.

## Close-out

Done 2026-12-20.

- **AC1** — `InitialSchema` applied to Neon `dev` (direct endpoint): 26 tables. Every KB §12 entity is there, plus the catalogs of expense categories/concepts and maintenance types, and the items of a maintenance record. Six partial unique indexes exist (active plate, person document, one current document, workshop name, plan item, generic client).
- **AC2** — After the API started on `dev`: 33 departments, 1122 municipalities, 69 makes, 404 lines, 8 expense categories, 23 concepts, 20 maintenance types. A second start changed nothing; a test runs the seed twice on an in-memory database.
- **AC3** — Checked against Neon `dev` with a throw-away script (not versioned, deleted rows afterwards): the raw `document_number` column was 52 characters and did not contain the number; reading through EF returned it in clear. `DataProtectorTests` and `ModelTests` cover the encryption and that all seven sensitive columns use it.
- **AC4** — Same script: a second `Active` vehicle with the same plate in one account was rejected by `ix_vehicles_user_id_plate` (23505); a `Draft` with that plate was accepted. This is not a repeatable test because there is no Postgres in the test project.
- **AC5** — `dotnet build` 0 warnings, `dotnet test` 37 passed, `dotnet list package --vulnerable` clean.

Decisions made here:
- **Encrypted columns:** User.IdentityDocumentNumber, Vehicle.OwnerName and OwnerDocumentNumber, Person.DocumentNumber and LicenceNumber, Document.ReadFieldsJson and DifferencesJson. A person's document is unique per account through a keyed hash (D-37).
- **Active plate:** unique only while `status = 'Active'` (KB §4.4), so a draft or a sold vehicle never blocks a plate.
- **Catalogs** are not auditable (no soft delete); KB §12 now says so. The `group` of each vehicle line (moto, liviano, pasajeros, carga) was added to the catalog to filter the autocomplete.
- **Odometer readings and fixed-quota entries** derive from `AppendOnlyEntity` (`CreatedAt` only).
- `dotnet ef` needs `ConnectionStrings__DatabaseMigrations` exported in the shell; `DesignTimeDbContextFactory` reads it (see `backend/README.md`).
