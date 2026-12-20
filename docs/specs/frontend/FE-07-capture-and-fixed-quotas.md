# FE-07 — Capture: fuel, expenses, incomes & fixed quotas

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-07-capture-and-fixed-quotas` |
| Depends on | FE-06, BC-09, BC-10 |

## Goal

Recording money is fast: fuel, expense and income in ≤ 3 required fields from the vehicle and from a global "+"; fixed quotas are configured once and their exceptions recorded in one tap; the user sees who owes them and what they owe.

## Scope

**In:**

- Dialogs: tanqueo, gasto (concept picker by category), ingreso (type, alquiler with from–to, person or "Cliente ocasional"); soft warnings with "Guardar de todos modos".
- Cuotas tab: list of fixed quotas in and out with balance ("Carlos te debe $180.000 (2 días)"), quota N of M; create/edit/pause/end; suggested quota from what the vehicle does.
- One-tap exceptions: "No se pagó", "Pagó una parte", "No aplica", "Abono", "Perdonar" (with ⓘ help); period-by-period history.
- Person page (wireframe 07b): metrics from `GET /api/people/{id}/summary` (delivered this month, days met, owes today, delivered this year, with ⓘ help), deliveries week by week, history of what happened, quota card; quota and balance in the people list.
- Global "+" on mobile and desktop.

## Tasks

- [ ] 1. Fuel, expense, income dialogs
- [ ] 2. Cuotas tab and quota form
- [ ] 3. Exceptions and history
- [ ] 4. Global "+"
- [ ] 5. Tests

## Acceptance criteria

- [ ] AC1 — A fuel log takes ≤ 3 taps after opening the dialog with defaults (timed)
- [ ] AC2 — Marking "No se pagó" on a daily quota updates the balance immediately
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here

## Follow-ups

## Close-out
