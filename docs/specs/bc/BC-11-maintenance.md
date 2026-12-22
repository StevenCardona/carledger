# BC-11 — Maintenance

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-11-maintenance` |
| Depends on | BC-09 |

## Goal

The user records what was done to the vehicle, where, how much it cost and how long it took; each vehicle has a plan that says "te quedan 300 km (más o menos el 12 de marzo)", and the app compares workshops.

## Scope

**In:**

- `rules/maintenance.json` + schema: reference intervals (km and/or months) per group `[values to verify; note "Revisa el manual"]`, plus suggested items for public service (preventive review).
- `POST/PUT/DELETE /api/vehicles/{id}/maintenance` (types, total, km; date, workshop, parts, labour, duration, corrective, note, receipt).
- Workshops: private per account, normalised name, autocomplete `GET /api/workshops?query=`.
- Plan: created from the group's intervals on first read; `PUT /api/vehicles/{id}/maintenance-plan/{type}` (interval, active), "when was the last?" input.
- Rules (pure, unit-tested): next due by km and date, km per day over the last 90 days (min 2 readings 14 days apart), estimated date, whichever comes first.
- `GET /api/vehicles/{id}/maintenance-plan` (items with remaining km, estimated date, status).
- Workshop comparison for the same type (≥ 15 % difference; message in pesos).
- History includes maintenance.
- `api-reference.md`.

## Decisions (agreed 2026-12-21)

1. `rules/maintenance.json` carries common reference intervals per group, marked as a reference ("Revisa el manual de tu vehículo"), with no official source; they are not legal facts. Public service adds the preventive review (`general_check`) with no interval (normativa §8.5 `[por confirmar]`).
2. The plan is computed from the JSON on read and nothing is written on a GET; a `maintenance_plan_items` row is stored only when the user changes an interval, removes an item or says when the last one was.
3. "¿Cuándo fue el último?" is stored in two optional plan columns (`last_done_date`, `last_done_km`): one small migration. No fake $0 maintenance.
4. The workshop comparison uses only records with a single type (a total cannot be split per type), the latest price per workshop on the same vehicle; threshold 15 % in the JSON.
5. Item status: Overdue (0 km or less left, or the date passed); DueSoon (the due or estimated date within the user's alert days, or 10 % of the interval or less left); UpToDate; NoData (no record and no last date: counted from today, or no interval).

## Tasks

- [x] 1. Maintenance intervals file + loader
- [x] 2. Records + workshops
- [x] 3. Plan + projection rules + tests
- [x] 4. Comparison
- [x] 5. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Oil change every 5.000 km, last at 20.000, now 24.700, driving 25 km/day → "300 km, about 12 days" (test)
- [x] AC2 — Fewer than 2 readings 14 days apart → only km remaining, no date
- [x] AC3 — Oil change at Taller A $180.000 and at Taller B $140.000 → comparison message with $40.000
- [x] AC4 — "Taller Pérez" and "taller perez" are the same workshop
- [x] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- The reference intervals in `rules/maintenance.json` are common values, not official; replace them when a verified source exists (KB §8.1 `[por confirmar]`), together with the interval of the public service preventive review (normativa §8.5).
- Workshop city (KB §8.3, optional): the column exists but no route sets it yet.
- Maintenance has no soft warnings (KB §14 lists them for fuel and expenses only).

## Close-out

Done on 2026-12-22 on `spec/bc-11-maintenance`.

- **Built:** `rules/maintenance.json` + schema + loader (reference intervals per group, public service preventive review, comparison threshold); maintenance records (create, edit, delete; several types, "Otro" with text; km → odometer reading or the last known; receipt); workshops found or created by normalized name, with autocomplete; `GET /api/catalog/maintenance-types`; the plan computed on read with the user's changes on top and "¿Cuándo fue el último?" (migration `MaintenancePlanLastDone`: two nullable columns, applied to the `dev` database); km per day, next due and status rules; workshop comparison; history with maintenance (filter and month totals).
- **AC1:** `MaintenanceRulesTests.OilEvery5000_LastAt20000_Now24700_Driving25KmADay_Leaves300KmAbout12Days` and `MaintenanceUseCasesTests.Plan_OilLastAt20000_Now24700_Driving25KmADay_Leaves300Km_About12Days` (readings → 25 km/day → 300 km, today + 12 days).
- **AC2:** `KmPerDay_NeedsTwoReadings14DaysApartInTheLast90Days` and `WithoutUsage_OnlyTheKmLeftAreShown`.
- **AC3:** `OilChangeAtWorkshopA180000AndB140000_ShowsA40000Difference`, `Comparison_UsesOnlySingleTypeRecords_AndShowsTheDifference` and, against the API, the latest oil change at two workshops 140.000 / 100.000 → `difference` 40.000.
- **AC4:** `TallerPerez_AndTallerPerezWithoutAccents_AreTheSameWorkshop` and, against the API, "Taller Pérez" and "  taller   perez " → the same `workshopId`.
- **AC5:** Release build with 0 warnings; 274 tests green; no vulnerable packages; `api-reference.md` updated.
- **End-to-end:** `backend/scripts/check-maintenance.mjs` 20/20 against the API (port 5347) with the real registration card. `check-movements.mjs` was run again: its first 12 checks passed (fuel logs, expenses, receipts, warnings), and the paging block could not finish because this machine's network kept failing to resolve `api.clerk.com` when the script asked Clerk for a new token; the paged history with maintenance in the `UNION ALL` was checked by `check-maintenance.mjs` on PostgreSQL and by the unit tests.

