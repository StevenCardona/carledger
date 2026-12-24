# FE-09 — Inicio, pendientes & ayuda

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/fe-09-home-upcoming-and-help` |
| Depends on | FE-08, BC-12 |

## Goal

Inicio answers at a glance how the month is going for all vehicles, who owes you, what you owe and what is pending; "Pendientes" lists what is overdue or about to be, with one-tap actions; the vehicle cards and the vehicle Resumen show their month figures; a tip appears at the right moment; Ayuda explains the app and every document in plain words.

## Scope

**In:**

- `/` (wireframe 03): greeting with the month picker, metric cards with sparklines and ⓘ help, one tip (dismissable), "¿Cuál vehículo te deja más?", trend chart, "Entregas de esta semana", top of Pendientes, "¿En qué se fue la plata?", "Vas a necesitar" — each card from its own BC-12 endpoint (D-35). The top-bar bell on mobile opens Pendientes.
- `/upcoming` "Pendientes" (wireframe 08): page header with subtitle; status toggles Vencido and Por vencer on by default, Al día off (D-32); type chips; action buttons (record payment, maintenance, quota exception); menu badge = Vencido + Por vencer.
- Vehicle figures: month figures and alert tag on the `/vehicles` cards; month metric cards and figures in the vehicle Resumen (`GET /api/vehicles/{id}/summary`, `/api/dashboard/trend?vehicleId=`).
- `/help` (wireframe 10): FAQ and "¿qué es cada documento?" (texts from `GET /api/help/obligations`); no title block, no search, no guide (D-30).

## Tasks

- [x] 1. Inicio
- [x] 2. Pendientes
- [x] 3. Vehicle figures on cards and Resumen (Resumen was wired in FE-04)
- [x] 4. Tips
- [x] 5. Ayuda
- [x] 6. Tests

## Acceptance criteria

- [x] AC1 — Seeded account shows the same totals as BC-12's fixture
- [x] AC2 — Each Pendientes action opens the right dialog prefilled; Al día items show only after turning Al día on
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here → moved to FE-10 (no browser in the build session; states are built)

## Follow-ups

- Vehicle card "km/galón": `VehicleListItem` has no fuel type, so gas and electric vehicles also read "km/galón" (the vehicle page uses the right unit). Needs the fuel in the list item.
- Rail "Pendientes" on Inicio shows the amount of a quota instead of a "Cobrar" button; the action lives in Pendientes.
- "Entregas" shows the driver's plate when nothing is owed; the wireframe's reason ("Taxi en el taller") needs the exception note in `quota-week`.
- The ranking shows a car icon instead of the vehicle's cover photo: `dashboard/summary` has no photo id.
- The Pendientes help names the 500 km of `Upcoming:SoonKm` as text; if the setting changes, change the text.

## Close-out

- **Inicio** (`modules/dashboard`): banner with the month picker and "Registrar algo" (the global quick add, injected by the route), Entró / Salió with sparkline and difference vs the previous month, Resultado and Te deben with ⓘ, one dismissable tip, ranking, trend, "Entregas de esta semana", top of Pendientes, donut and "Vas a necesitar". Loading skeletons, error with retry, and an empty state that invites to add the first vehicle.
- **Pendientes** (`modules/vehicles/screens/UpcomingScreen`, because its actions open the vehicle dialogs): status tiles (Vencido + Por vencer on, Al día off, never all off), type chips with counts, cards with Registrar pago / Ya lo hice (maintenance type preselected) / Cobrar (Abono) / Ver conductor. Menu badge on the sidebar, bottom bar and the mobile bell; every saved change refreshes Inicio and Pendientes (ApiProvider).
- **Vehicle cards**: driver, km/galón, Gasto del mes and the result, and the most urgent item as the photo tag.
- **Ayuda** (`modules/help`): 10 FAQs and "¿Qué es cada documento?" from `GET /api/help/obligations`, grouped by document with source links.
- Moved to `shared/` what two modules now use: the figure components, `PlateTag`, `useProfile`.
- Evidence: `backend/scripts/check-home-pages.mjs` 19/19 against the running API through the Next.js proxy (AC1: totals, ranking row, trend's current month and the vehicle card agree with what was recorded; AC2: each action's prefill data, Al día only when on, kind filters). The BC-12 fixture itself is covered by the backend tests; the page only draws the API. `npm run build` OK, lint 0, `npm test` 107 green, `npm audit` 0. No API change.
