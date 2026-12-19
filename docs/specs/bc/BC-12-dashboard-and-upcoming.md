# BC-12 — Dashboard, "lo que viene" & tips

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-12-dashboard-and-upcoming` |
| Depends on | BC-07, BC-08, BC-09, BC-10, BC-11 |

## Goal

One call gives the home screen: the month for all vehicles and per vehicle (what came in, what went out, what is left, who owes you, what you owe), and one ordered list of everything that is due; the server also decides which single tip to show.

## Scope

**In:**

- `GET /api/dashboard?month=` — totals and per vehicle: income received, expenses, lo que te queda, result by use, ownership cost vs usage cost (KB §10), te deben / debes; comparison with the previous month in pesos only when complete.
- `GET /api/upcoming` — obligations, maintenance by date or km, driver licences, end of useful life, overdue quotas; ordered by urgency (Vencido, Por vencer, Al día; thresholds 30 days / 500 km in `appsettings.json`).
- `GET /api/tips` — at most one tip, chosen by simple server rules (KB §16.1 examples: SOAT soon, needs a second full tank, vehicle not in your name, quota overdue), dismissable (`POST /api/tips/{key}/dismiss`).
- All aggregation in SQL; per-vehicle numbers reuse the rules of BC-09/10/11.
- `api-reference.md`.

**Out:** notifications outside the app.

## Tasks

- [ ] 1. Dashboard query + tests
- [ ] 2. Upcoming list + tests
- [ ] 3. Tips rules + dismiss
- [ ] 4. api-reference

## Acceptance criteria

- [ ] AC1 — Seeded account (moto personal, taxi with quota, buseta escolar) returns the expected totals (fixture test)
- [ ] AC2 — Upcoming orders a past-due SOAT before a maintenance in 400 km
- [ ] AC3 — A dismissed tip does not come back
- [ ] AC4 — Response time < 500 ms with 30 vehicles and 2 years of data (local measurement)
- [ ] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
