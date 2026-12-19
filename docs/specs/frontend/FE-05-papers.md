# FE-05 — Papeles

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-05-papers` |
| Depends on | FE-04, BC-07 |

## Goal

The Papeles tab shows every legal paper of the vehicle with its status, next due date, estimated cost and source, explains each one in plain words, and lets the user record a payment in one tap; the summary shows the legal monthly cost and today's pico y placa.

## Scope

**In:**

- Papeles tab: list with status word + colour, due date, "Estimado" or paid amount, source link, ⓘ help text from the API.
- Record payment dialog (amount, date; valid-until when needed).
- "Sin datos para tu ciudad" state.
- Legal monthly cost in Resumen; "Hoy no circulas" chip only when the API says so.

## Tasks

- [ ] 1. Papeles tab
- [ ] 2. Payment dialog
- [ ] 3. Summary pieces
- [ ] 4. Tests

## Acceptance criteria

- [ ] AC1 — A taxi in Bogotá shows SOAT, RTM, pólizas and tarjeta de operación; a private moto ≤ 125 cc does not show the vehicle tax
- [ ] AC2 — Recording a SOAT payment updates status and monthly cost without reload
- [ ] AC3 — Checked at 360 px and desktop; FE-00 states respected

## Follow-ups

## Close-out
