# FE-07 — Capture: fuel, expenses, incomes & fixed quotas

| Field | Value |
| --- | --- |
| Status | Done |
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

- [x] 1. Fuel, expense, income dialogs
- [x] 2. Cuotas tab and quota form
- [x] 3. Exceptions and history
- [x] 4. Global "+"
- [x] 5. Tests

## Acceptance criteria

- [ ] AC1 — A fuel log takes ≤ 3 taps after opening the dialog with defaults (timed) → timing moved to FE-10 (built for it, see close-out)
- [x] AC2 — Marking "No se pagó" on a daily quota updates the balance immediately
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here → visual check moved to FE-10

## Follow-ups

- Edit or delete a movement from Historial (the API has PUT and DELETE; no screen yet).
- Receipt photo in the fuel and expense dialogs (`/receipt` routes, BC-11): the wireframe lists "foto" among the details.
- "No cobrar el día de pico y placa" in the quota form: needs a verified restriction rule first (FE-05 follow-up).
- The person page shows deliveries and activity of their first active incoming quota; several quotas per person show as cards only.
- "Préstamo ocasional" (wireframe chip) has no income type in the API; it is recorded as "Otro".
- Desktop "Registrar algo" lives at the top of the sidebar; the Inicio hero button comes with FE-09.

## Close-out

- **Built:** capture dialogs (Registrar tanqueo: amount, quantity with the vehicle's unit, km prefilled with the current km, full tank on; gasto: concept picker by category plus quick chips Peajes / Parqueadero / Comparendo / Lavado, "Otro gasto" asks what it was; ingreso: amount and type chips, rental dates, person or "Cliente ocasional"); folded details in each; soft warnings shown in the dialog with "Guardar de todos modos"; a lower km shows the API message on the km field. "Agregar" menu in Historial and the global "+" (round button in the phone bottom bar, "Registrar algo" in the desktop sidebar) with vehicle and kind picker. Cuotas tab: suggestions from the modality (driver quota, monthly per client, rodamiento for public service), "Nueva cuota fija" (te pagan / pagas, person or counterparty and concept, amount, frequency, days, folded dates and number of quotas), cards with balance ("Te debe N cuotas"), quota N of M, last quotas as coloured squares, "Registrar pago" (abono) and one-tap novedades (No se pagó, Pagó una parte, No aplica, Abono, Perdonar, with ⓘ), ⋯ with history period by period, change amount, pause/resume, end (confirmed); ended quotas folded. Person page: four metrics (delivered this month, quotas met, owes today, delivered this year, with ⓘ), "Entregas de {mes}" week by week, "Lo que ha pasado" with Todo / Entregas / Novedades, and the quota cards.
- **Shared code:** the quota card, its dialogs, API and hooks live in `shared/` because the vehicle and the person pages both use them; the global "+" belongs to the vehicles module and the route layout hands it to the app shell.
- **AC2:** `backend/scripts/check-capture-pages.mjs` passes 19/19 against the running API through the Next.js proxy: "No se pagó" today → the quota card, the people list balance and the row badge read $90.000 at once (every quota change invalidates quotas, vehicles and people). It also covers the fuel log with defaults, warnings and "Guardar de todos modos", odometer regression, concepts and quick chips, "Otro gasto", producido and rental to "Cliente ocasional", Historial, the catalog suggestions, abono, period history, person summary, amount/pause/resume/end and a rodamiento quota.
- **AC1:** the dialog opens with the amount focused, unit, full tank, date and driver defaulted and the km prefilled with the current km: amount, quantity and "Guardar tanqueo" (three steps when the km is unchanged). Not timed in a browser in this session → FE-10.
- **Checks:** `npm run build`, `npm run lint` 0 warnings, `npm test` 94 green, `npm audit` 0. No API change.
