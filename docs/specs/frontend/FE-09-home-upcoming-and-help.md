# FE-09 — Inicio, pendientes & ayuda

| Field | Value |
| --- | --- |
| Status | Draft |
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

- [ ] 1. Inicio
- [ ] 2. Pendientes
- [ ] 3. Vehicle figures on cards and Resumen
- [ ] 4. Tips
- [ ] 5. Ayuda
- [ ] 6. Tests

## Acceptance criteria

- [ ] AC1 — Seeded account shows the same totals as BC-12's fixture
- [ ] AC2 — Each Pendientes action opens the right dialog prefilled; Al día items show only after turning Al día on
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here

## Follow-ups

## Close-out
