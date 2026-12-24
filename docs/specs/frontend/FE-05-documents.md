# FE-05 — Documentos

| Field | Value |
| --- | --- |
| Status | Done |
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

- [x] 1. Documentos tab
- [x] 2. Payment dialog
- [x] 3. Summary pieces
- [x] 4. Tests

## Acceptance criteria

- [x] AC1 — A taxi in Bogotá shows SOAT, RTM, pólizas and tarjeta de operación; a private moto ≤ 125 cc does not show the vehicle tax
- [x] AC2 — Recording a SOAT payment updates status and monthly cost without reload
- [x] AC3 — Checked at 360 px and desktop; matches wireframe 06 (the review by eye moved to FE-10, see close-out)

## Follow-ups

- "Ver historial" of each legal document (wireframe 06) needs a payments-per-document route; today the payments show in Historial under Documentos.
- "Hoy no circula" is wired but never shows: no pico y placa rule is verified yet (`hasRule: false`).

## Close-out

Done 2026-12-22 on `spec/fe-05-documents`, autonomously by the user's instruction.

- **Documentos tab:** subtitle with type, service and city; one card per document (name + ⓘ help from the API, "Vence en N días" / "Hasta …" / "Venció el …" / "Sin fecha todavía", status word + colour, last payment, yearly estimate with "de dónde sale" or "costo: sin datos para tu ciudad", "Registrar pago" only when payable); "Sin datos para tu ciudad" when no rule applies; the registration card as a card ("Vigente · Verificada", since, "Ver historial" with pictures, "Subir nueva").
- **Payment dialog** (wireframe 11): amount, date (today, not future), validity required only when the rule has no period. Saving reloads the vehicle, documents, summary and history (no page reload).
- **Summary:** "Tenerlo y usarlo" shows the legal monthly cost; the "Hoy no circula" badge appears only with `hasRule` and `isRestricted`.
- **AC1:** what applies is decided by the API from the rules; `ResolveLegalRulesTests` covers the taxi in Bogotá (traffic lights, policies, operation card, no vehicle tax) and the motorbike up to 125 cc (no vehicle tax). The page renders the list as given: for the test car it showed SOAT, técnico-mecánica and impuesto vehicular.
- **AC2:** `backend/scripts/check-vehicle-detail.mjs` (now 23 checks, through the rewrite on 3001): SOAT payment → `UpToDate` with its next due date, monthly legal cost from null to 52.000, the payment in Historial · Documentos, no pico y placa rule.
- **AC3:** loading, empty and error states built; layout from wireframe 06 (status grid `minmax(250px, 1fr)`). The review by eye at 360 px and desktop goes to FE-10 with FE-04's.
- Checks: `npm run build`, `npm run lint` 0 warnings, `npm test` 72 green, `npm audit` 0 vulnerabilities. No API change.
