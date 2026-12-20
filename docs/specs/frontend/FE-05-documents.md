# FE-05 — Documentos

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-05-documents` |
| Depends on | FE-04, BC-07 |

## Goal

The Documentos tab (formerly "Papeles", D-29) shows every legal document of the vehicle with its status, next due date, estimated cost and source, explains each one with an ⓘ help, and lets the user record a payment in one tap; it also holds the registration card and its history. The summary shows the legal monthly cost and today's pico y placa.

## Scope

**In:**

- Documentos tab (wireframe 06): one status card per document with status word + colour, due date, paid amount or "Estimado" with a "de dónde sale" link, ⓘ help text from the API; the registration card with "Ver historial" and "Subir nueva".
- Record payment dialog (wireframe 11: amount, date; valid-until when needed).
- "Sin datos para tu ciudad" state.
- Legal monthly cost in Resumen ("Tenerlo y usarlo"); "Hoy no circula" badge only when the API says so.

## Tasks

- [ ] 1. Documentos tab
- [ ] 2. Payment dialog
- [ ] 3. Summary pieces
- [ ] 4. Tests

## Acceptance criteria

- [ ] AC1 — A taxi in Bogotá shows SOAT, RTM, pólizas and tarjeta de operación; a private moto ≤ 125 cc does not show the vehicle tax
- [ ] AC2 — Recording a SOAT payment updates status and monthly cost without reload
- [ ] AC3 — Checked at 360 px and desktop; matches wireframe 06

## Follow-ups

## Close-out
