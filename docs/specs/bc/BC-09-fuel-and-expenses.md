# BC-09 — Fuel logs & expenses

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-09-fuel-and-expenses` |
| Depends on | BC-08 |

## Goal

The user records fuel logs and one-off expenses in a few fields, sees km per gallon and cost per km, and the vehicle history lists them, paged in SQL.

## Scope

**In:**

- `POST/PUT/DELETE /api/vehicles/{id}/fuel-logs` (amount, quantity + unit, km; full tank, date, station, driver, receipt).
- `POST/PUT/DELETE /api/vehicles/{id}/expenses` (concept, amount; date, km, provider, note, driver, receipt); `GET /api/catalog/expense-concepts`.
- Optional receipt attachment through `FileStorage`.
- Fuel and expense km create odometer readings (no regression).
- Rules with unit tests: km per gallon between full tanks, range warning by group, cost per km, soft warnings of KB §14 (price per gallon, outlier expense).
- `GET /api/vehicles/{id}/history?page=&type=` (fuel + expenses now; incomes, quotas and maintenance join in BC-10 and BC-11), newest first.
- `api-reference.md`.

**Out:** maintenance (BC-11), fixed quotas (BC-10).

## Decisions (2026-12-21)

1. Soft warnings = "Guardar de todos modos": with warnings the API saves nothing and answers `409 movement.needs_confirmation` with them; the same request with `acceptWarnings: true` saves it.
2. The km is not edited after saving (it is an odometer reading); with a km the date stays too. A wrong km is fixed by deleting and recording again, or with an odometer correction.
3. History filters as wireframe 06: All, Fuel, Documents, Maintenance, Income (the last two empty until BC-11 and BC-10).
4. Each history page carries the totals of the months it shows ("Entró · Salió").

## Tasks

- [x] 1. Fuel log use cases + rules
- [x] 2. Expense use cases + concepts catalog
- [x] 3. Receipts
- [x] 4. History endpoint
- [x] 5. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Two full tanks 400 km apart with 10 gal on the second → 40 km/gal (test)
- [x] AC2 — A fuel log with km lower than the last → 400 `odometer.regression`
- [x] AC3 — History of a vehicle with 60 movements returns pages of 20 ordered by date (SQL paging verified in the query log)
- [x] AC4 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- Cost per km is a tested rule (`CalculateCostPerKm`) but no endpoint shows it yet: it needs the km of a period, which comes with the dashboard (BC-12). Km per gallon is on every fuel log.
- km per m³ and per kWh have no normal ranges in the KB: no warning for them until they are defined.
- The outlier warning needs at least 3 earlier expenses (`minPreviousExpenses` in `movement-warnings.json`): the KB gives only "10 times the average". Confirm or change the number.
- Incomes (BC-10) and maintenance (BC-11) join the history: `Income` and `Maintenance` filters and `months.received`.

## Close-out

Done on 2026-12-21.

- **Code:** `Application/Movements/` (9 use cases, `FuelLogReader`, `ExpenseReader`, `ReceiptOwner`, `MovementOdometer`, `MovementPeople`), rules `CalculateKmPerUnit`, `CalculateCostPerKm`, `BuildFuelLogWarnings`, `BuildExpenseWarnings` with their limits in `rules/movement-warnings.json` (loaded and checked at startup), `Catalog/ListExpenseConcepts`, 4 controllers. No migration: the tables (`fuel_logs`, `expenses`, `attachments`) were in the initial schema.
- **AC1:** unit test and the running API: full tanks at 45 100 and 45 500 km with 10 gal on the second → `kmPerUnit` 40. Partial fills count until the next full tank; units are not mixed.
- **AC2:** unit test and API: a fuel log at 44 000 km on a vehicle at 45 000 → `400 odometer.regression` ("…menor a 45.000 km…"). A movement dated in the past is checked against the km of its date.
- **AC3:** unit test (60 movements, pages of 20, newest first, filter, month totals) and API: 63 movements → total 63, 20 per page, 3 on page 4, `type=Fuel` → 33. The API log (EF command logging) shows one `SELECT … FROM (… fuel_logs … UNION ALL … expenses …) ORDER BY date DESC, created_at DESC LIMIT @p OFFSET @p` and the month totals as `GROUP BY` in SQL.
- **AC4:** `dotnet build -c Release` 0 warnings; `dotnet test` 240/240; `node backend/scripts/check-movements.mjs` 16/16, with `check-legal.mjs` and `check-people.mjs` passing again (Release build on port 5347; the user's API locks `bin/Debug`); `api-reference.md` updated.
- Also checked against the API: soft warning → 409 with the warning and nothing saved, then 201 with `acceptWarnings`; edit keeps the km; receipt upload, download and a text file → `receipt.invalid_file`; delete → 204; another user → 404 on every route. The card used is a motorbike, so 40 km/gal is below its range and gets the efficiency warning, as the rule says.

