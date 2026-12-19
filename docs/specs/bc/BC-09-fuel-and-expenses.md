# BC-09 — Fuel logs & expenses

| Field | Value |
| --- | --- |
| Status | Draft |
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

## Tasks

- [ ] 1. Fuel log use cases + rules
- [ ] 2. Expense use cases + concepts catalog
- [ ] 3. Receipts
- [ ] 4. History endpoint
- [ ] 5. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — Two full tanks 400 km apart with 10 gal on the second → 40 km/gal (test)
- [ ] AC2 — A fuel log with km lower than the last → 400 `odometer.regression`
- [ ] AC3 — History of a vehicle with 60 movements returns pages of 20 ordered by date (SQL paging verified in the query log)
- [ ] AC4 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
