# BC-07 — Legal rules & obligations

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-07-legal-rules-and-obligations` |
| Depends on | BC-06 |

## Goal

Each vehicle shows its legal documents ("Documentos" in the UI, D-29) — what applies by type, service, modality and city of registration — with next due date, estimated annual cost (or "Sin datos") and source; the user records a payment and the legal monthly cost updates. Rules are JSON files that change without code or migrations and never rewrite history.

## Scope

**In:**

- `rules/reference-values.json`, `rules/national.json`, `rules/departments/<DANE>.json` (Bogotá D.C., Antioquia, Valle del Cauca, Atlántico), `rules/municipalities/<DANE>.json` (Bogotá, Medellín, Cali, Barranquilla) + `rules/schema/*.json`. Only values verified in `colombia-normativa.md`; each rule with `id`, filters, effect, `validFrom`/`validTo`, `source`, `verifiedOn`, and a short plain-Spanish `help` text (what it is, how often, what happens without it) used by the ⓘ help and the help page.
- Loader + startup validation (invalid file → API does not start, clear message).
- Resolver in `Application/Legal/Rules/` (most specific jurisdiction wins; filters of KB §6.2) with fixture tests per city and per modality (normativa §2 matrix).
- `GET /api/vehicles/{id}/obligations` (type, status Vencido/Por vencer/Al día — Por vencer within the user's alert lead days, KB §11 —, next due, estimate or "Sin datos", rule id, source, help); `POST /api/vehicles/{id}/obligations/{type}/payment` (amount, date, optional valid-until) → creates the expense (concept of KB §7.2) and stores the rule id; first due dates from registration date (RTM) or user input (SOAT, tax).
- Legal monthly cost (KB §6.3) in the vehicle detail.
- `GET /api/vehicles/{id}/restrictions/today` (pico y placa, only with a rule in force).
- `GET /api/help/obligations` (every document with its plain-Spanish help text and who it applies to, for the help page; no filters, no search).
- Yearly update checklist in `bc/workflow.md` checked against the files.

**Out:** driver licences (BC-11), notifications.

## Decisions

- Missing or `[por confirmar]` value → no estimate, never a guess (normativa).

## Tasks

- [ ] 1. Schemas + reference values + national rules
- [ ] 2. Department and municipality files for the 4 launch cities
- [ ] 3. Loader + validation
- [ ] 4. Resolver + fixtures (a moto in Barranquilla, a private car in Medellín, a taxi in Bogotá, a school buseta in Cali, a dump truck in Bogotá)
- [ ] 5. Obligations, payment, monthly cost, restrictions, help endpoints
- [ ] 6. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — Fixtures of task 4 return the obligations of the normativa matrix (tests)
- [ ] AC2 — A private car registered in 2024 shows its first RTM due 5 years after registration; a moto, 2 years
- [ ] AC3 — Recording a SOAT payment of $447.300 sets next due +12 months and the monthly cost uses the paid amount
- [ ] AC4 — Adding a new rule version with `validFrom` tomorrow does not change today's estimate nor past payments (test)
- [ ] AC5 — Breaking a JSON file → API refuses to start with a message naming file and field
- [ ] AC6 — A SOAT due in 12 days is Por vencer for a user with 15 alert lead days and Al día for one with 10 (test)
- [ ] AC7 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
