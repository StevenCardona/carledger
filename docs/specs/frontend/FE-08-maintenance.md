# FE-08 — Mantenimiento

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/fe-08-maintenance` |
| Depends on | FE-07, BC-11 |

## Goal

The Mantenimiento tab shows the plan ("Cambio de aceite: te quedan 300 km, más o menos el 12 de marzo"), lets the user record a maintenance with workshop, cost and duration, adjust intervals, and shows the workshop comparison.

## Scope

**In:**

- Plan list with remaining km, estimated date and status; "¿Cuándo fue el último?" input; edit interval.
- Record maintenance dialog (types, total, km; folded details: workshop with autocomplete, parts, labour, duration, corrective, receipt).
- Maintenance history and comparison message.

## Tasks

- [x] 1. Plan
- [x] 2. Record dialog
- [x] 3. History and comparison
- [x] 4. Tests

## Acceptance criteria

- [x] AC1 — Recording an oil change resets that item's remaining km
- [x] AC2 — Comparison message appears with two workshops ≥ 15 % apart
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here → visual check moved to FE-10

## Follow-ups

- The record dialog shows every maintenance type of the catalog (20) as chips; if it feels long at 360 px, show the usual ones first (FE-10 review).
- Edit or delete a maintenance record (the API has PUT and DELETE; no screen yet).
- "Datos clave" adds the maintenance history of the first 50 movements of the year; enough for v1 use, exact once the API gives the yearly total.

## Close-out

- **Built:** Mantenimiento tab: plan with a bar of the interval used, km left, "más o menos el …", status, "Agregar dato" when nothing is known and "Ajustar" (last date and km when they are not from a record, interval in km and months, "Quitar del plan"); items out of the plan folded; reference-interval note from the API. "Registrar mantenimiento" (types as chips, "Otro" asks what, total, km prefilled, preventive or corrective; folded date, workshop with autocomplete of the account's workshops, parts, labour, hours, note and receipt photo uploaded after the record), also from Historial "Agregar" and the global "+". "Últimos arreglos" with the year's total, "Datos clave" (spent this year, trusted workshop) and "Comparando talleres".
- **AC1 and AC2:** `backend/scripts/check-maintenance-pages.mjs` passes 11/11 against the running API through the Next.js proxy: recording an oil change makes the record the last one and the km left the whole interval; two oil changes at "Taller Prueba Uno" ($200.000) and "taller prueba dos" ($150.000) give the comparison with both names and $50.000. Also types, plan fields, receipt upload, workshop autocomplete, history, "Agregar dato" and "Quitar del plan".
- **Checks:** `npm run build`, `npm run lint` 0 warnings, `npm test` 99 green, `npm audit` 0. No API change.
