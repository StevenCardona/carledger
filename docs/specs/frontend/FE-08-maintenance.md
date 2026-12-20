# FE-08 — Mantenimiento

| Field | Value |
| --- | --- |
| Status | Draft |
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

- [ ] 1. Plan
- [ ] 2. Record dialog
- [ ] 3. History and comparison
- [ ] 4. Tests

## Acceptance criteria

- [ ] AC1 — Recording an oil change resets that item's remaining km
- [ ] AC2 — Comparison message appears with two workshops ≥ 15 % apart
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here

## Follow-ups

## Close-out
