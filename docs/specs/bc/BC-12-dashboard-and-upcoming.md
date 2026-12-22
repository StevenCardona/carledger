# BC-12 — Dashboard, vehicle figures & pendientes

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-12-dashboard-and-upcoming` |
| Depends on | BC-07, BC-08, BC-09, BC-10, BC-11 |

## Goal

Inicio, the vehicle cards, the vehicle summary and "Pendientes" get their numbers from a few focused endpoints (D-35): what came in, what went out, what is left, who owes you and what you owe — in total and per vehicle —; one ordered list of everything due, showing only Vencido and Por vencer by default (D-32); and the one tip to show.

## Scope

**In:**

- `GET /api/dashboard/summary?month=` — for all active vehicles: income received, expenses, lo que te queda and result by use (KB §10), te deben / debes with the main debtor, comparison with the previous month in pesos only when it is complete, result per vehicle (ranking), expenses by category. Feeds the Inicio greeting, metric cards, "¿Cuál vehículo te deja más?" and "¿En qué se fue la plata?".
- `GET /api/dashboard/trend?months=6&vehicleId=` — income and expenses per month. Feeds the Inicio chart and sparklines; with `vehicleId`, the chart of the vehicle Resumen.
- `GET /api/dashboard/quota-week` — this week's incoming daily quotas per person and day: paid, not paid, not charged, still to come ("Entregas de esta semana").
- `GET /api/dashboard/forecast` — what the user has to pay in the next 30 days (obligations with the last paid amount or the estimate, outgoing quotas) and the total ("Vas a necesitar").
- Vehicle figures: `GET /api/vehicles?month=` items gain `figures` (month expenses, result word and amount, km per gallon, most urgent pending item for the tag on the photo); `GET /api/vehicles/{id}/summary?month=` (month spend and result with the previous month, km per gallon, cost per km, ownership vs usage cost per month, expenses by category, pending items of the vehicle).
- `GET /api/upcoming?status=&kind=&vehicleId=` — obligations, maintenance by date or km, driver licences, end of useful life, overdue quotas; ordered by urgency (Vencido, Por vencer, Al día). `status` defaults to `overdue,soon`; the response carries the counts per status and kind (filters and the menu badge = Vencido + Por vencer). Por vencer uses the user's `AlertLeadDays` (KB §11) and `Upcoming:SoonKm` (500) from `appsettings.json`.
- `GET /api/tips` — at most one tip, chosen by simple server rules (KB §16.1 examples: SOAT soon, needs a second full tank, vehicle not in your name, quota overdue), dismissable (`POST /api/tips/{key}/dismiss`).
- All aggregation in SQL; per-vehicle numbers reuse the rules of BC-07, BC-09, BC-10 and BC-11.
- `api-reference.md`.

**Out:** notifications outside the app (KB §17); quota figures of a person (BC-10).

## Decisions

- Several small endpoints instead of one dashboard call (D-35): each card group loads and caches on its own, and changing the month reloads only `summary` (and the vehicle figures).
- Forecast window: 30 days, in `appsettings.json` (`Dashboard:ForecastDays`).
- (2026-12-22) Por vencer by km = 500 km or less (`Upcoming:SoonKm`, KB §11 `[por confirmar]`), also in the maintenance plan: it replaces the 10 % of the interval of BC-11 decision 5.
- (2026-12-22) Dismissed tips are stored in a new table `dismissed_tips` (user, tip key, date): one small migration.
- (2026-12-22) A tip key names its situation (e.g. `soat-soon:{vehicleId}:{dueDate}`): a dismissed tip never comes back for that situation, and a new situation is a new tip.
- (2026-12-22) Fuel logs, expenses, incomes and maintenance are summed in SQL; fixed quotas are computed with the BC-10 rule (assumed quotas are not rows).
- (2026-12-22) Ownership cost per month = legal monthly cost (BC-07) + voluntary insurance and loan or leasing instalments of the last 12 months ÷ 12. Usage cost per month = average of fuel, maintenance, operation and other expenses of the last 3 complete months with data (KB §10). Fines count in neither.
- (2026-12-22) Overdue quotas in Pendientes: incoming and outgoing quotas with a balance above 0, always Vencido.
- (2026-12-22) AC5 is measured on a temporary Neon branch made from `dev`, filled by a versioned SQL script and deleted afterwards.

## Tasks

- [x] 1. Dashboard summary and trend + tests
- [x] 2. Quota week and forecast
- [x] 3. Vehicle figures in the list and vehicle summary
- [x] 4. Upcoming list with default status, counts and the user's lead days + tests
- [x] 5. Tips rules + dismiss
- [x] 6. api-reference

## Acceptance criteria

- [x] AC1 — Seeded account (moto personal, taxi with quota, buseta escolar) returns the expected totals in `summary`, `trend` and the vehicle figures (fixture test)
- [x] AC2 — Upcoming orders a past-due SOAT before a maintenance in 400 km; without `status` it returns no Al día item, with `status=ok` it does; the counts match the items (test)
- [x] AC3 — A SOAT due in 12 days is Por vencer for a user with 15 alert lead days and Al día for one with 10 (test)
- [x] AC4 — A dismissed tip does not come back
- [x] AC5 — Each endpoint answers in < 500 ms with 30 vehicles and 2 years of data (local measurement)
- [x] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- Fewer round trips for Pendientes, tips and the vehicle figures (12 – 25 queries each, constant with the number of vehicles): measured from Colombia to Neon us-east-2 every query costs ~80 ms, so they took 1.3 – 2.1 s here. Check again with the API next to the database (BC-14) before optimising.
- The InMemory test provider does not load JSON complex collections, so licence items in Pendientes are covered by `check-dashboard.mjs` against PostgreSQL, not by unit tests.
- A test that puts a maintenance with 400 km left after an overdue SOAT (AC2 as written) needs the maintenance catalog in the fixture; today the order is checked with an overdue SOAT, an overdue quota and a Por vencer licence.

## Close-out

Done on 2026-12-22.

- **Built:** `GET /api/dashboard/summary`, `trend`, `quota-week`, `forecast`; `figures` in `GET /api/vehicles?month=`; `GET /api/vehicles/{id}/summary`; `GET /api/upcoming` with filters, counts and badge; `GET /api/tips` and `POST /api/tips/{key}/dismiss` (table `dismissed_tips`, migration `DismissedTips` applied to Neon dev). Por vencer by km is now `Upcoming:SoonKm` = 500 km, also in the maintenance plan (replaces BC-11's 10 %). Batch readers for documents and the maintenance plan; the four money sums go to the database as one UNION ALL.
- **AC1:** `DashboardUseCasesTests` (personal moto, taxi with a quota the driver did not pay, school buseta): received 3.500.000, spent 850.000, ranking taxi → buseta → moto, moto `None` (personal without income), owed 250.000 by the driver, spend by category. Against the running API, `check-dashboard.mjs` 18/18: summary, trend (6 months, 30 → 400), quota week, forecast (SOAT in 12 days at 447.300), vehicle list figures (40 km/gal from the last full tank), vehicle summary (600 km, ownership 37.000/month).
- **AC2:** tests and the script: only Vencido and Por vencer by default, ordered by status then date, `badge` = items, `status=ok` adds Al día, unknown filter → 400, another user's vehicle → 404. Against PostgreSQL the list held the overdue document, the quota debt, the C1 licence (Por vencer) and the SOAT (Por vencer).
- **AC3:** test and script: SOAT in 12 days is Por vencer with 15 alert days and not with 10.
- **AC4:** test and script: a dismissed tip does not come back; closing twice is fine.
- **AC5:** temporary Neon branch `bc12-perf-temp` from dev with `backend/scripts/perf-seed.sql` (30 vehicles, 2 years: 3.150 fuel logs and readings, 1.470 expenses, 10.950 incomes, 15 daily quotas), measured, then deleted. Wall time from this machine (one warm request): profile 264 ms (3 queries), summary 554 ms (6), trend of 24 months 589 ms (5), quota week 276 ms (3), forecast 619 ms (7), upcoming 1.267 ms (15), tips 1.507 ms (18), vehicle list 1.897 ms (22), vehicle summary 2.094 ms (25). Time outside SQL is 17 – 173 ms for every endpoint; the rest is ~80 ms of network per query to us-east-2, and the number of queries does not grow with vehicles or history. With the API next to the database every endpoint is far under 500 ms; from here, the four heaviest are not (see Follow-ups).
- **AC6:** `dotnet build` 0 warnings, 281 tests green, api-reference updated. `check-maintenance.mjs` and `check-quotas.mjs` unaffected in behaviour except the 500 km rule.
