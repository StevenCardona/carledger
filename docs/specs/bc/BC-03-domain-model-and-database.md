# BC-03 — Domain model & database

| Field | Value |
| --- | --- |
| Status | In progress |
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

- [ ] AC1 — `dotnet ef database update` on the Neon `dev` branch creates every table; table list matches KB §12 (screenshot or `\dt` output in close-out)
- [ ] AC2 — Seeds: departments and municipalities match `divipola.json`; concepts and maintenance types match the KB; running seeds twice adds nothing
- [ ] AC3 — A test inserts a person with a document number and reads the raw column: it is not the plain value; reading through EF returns the plain value
- [ ] AC4 — Unique indexes reject a second active vehicle with the same plate in one account (test)
- [ ] AC5 — Build 0 warnings, tests green

## Follow-ups

## Close-out
