# BC-07 — Legal rules & obligations

| Field | Value |
| --- | --- |
| Status | Done |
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
- Agreed with the user (2026-12-21): only what `colombia-normativa.md` verifies is loaded. Today that is mostly which documents apply and their periods (SOAT 12 months; RTM first at 5 years for private non-motos registered from 2023-05-19, 2 years for motos and public service, then yearly; taxi operation card 2 years; collective useful life 20 years); amounts are "Sin datos" and the monthly cost comes from what the user pays. Private non-motos registered before 2023-05-19 have no first RTM date until the transition is confirmed.
- No `reference-values.json` until a minimum wage value is verified; rule amounts are plain COP for now (no SMDLV, UVT or % of a base).
- No pico y placa rule is verified: `restrictions/today` answers "no restriction" until one is loaded.
- `rules/schema/legal-rules.schema.json` helps editors (`$schema`); the API checks the files in code like the other rule loaders, so no JSON Schema package is added.
- Fire extinguisher recharge is a recommendation, not a legal duty (normativa §16): not loaded as a document here.

## Tasks

- [x] 1. Schemas + reference values + national rules (no reference values: none verified)
- [x] 2. Department and municipality files for the 4 launch cities (only Bogotá and Medellín have verified content)
- [x] 3. Loader + validation
- [x] 4. Resolver + fixtures (a moto in Barranquilla, a private car in Medellín, a taxi in Bogotá, a school buseta in Cali, a dump truck in Bogotá)
- [x] 5. Obligations, payment, monthly cost, restrictions, help endpoints
- [x] 6. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Fixtures of task 4 return the obligations of the normativa matrix (tests)
- [x] AC2 — A private car registered in 2024 shows its first RTM due 5 years after registration; a moto, 2 years
- [x] AC3 — Recording a SOAT payment of $447.300 sets next due +12 months and the monthly cost uses the paid amount
- [x] AC4 — Adding a new rule version with `validFrom` tomorrow does not change today's estimate nor past payments (test)
- [x] AC5 — Breaking a JSON file → API refuses to start with a message naming file and field
- [x] AC6 — A SOAT due in 12 days is Por vencer for a user with 15 alert lead days and Al día for one with 10 (test)
- [x] AC7 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- Load each value of the yearly checklist (`bc/workflow.md`) as soon as `colombia-normativa.md` verifies it: SOAT and RTM amounts, tax tariffs and calendars (department files), Bogotá semaforización and Medellín circulation tax values, operation card periods, the RTM transition for private vehicles registered before 2023-05-19.
- Pico y placa: define the rule format with the first official decree that is loaded; until then `restrictions/today` answers `hasRule: false`.
- Preventive review payments are not recorded here (`obligation.not_payable`); they belong with maintenance (BC-10).
- FE-04 / FE-05 show the documents, the payment dialog and `monthlyLegalCost`.

## Close-out

Done on 2026-12-21. Built only with what `colombia-normativa.md` verifies, as agreed: which documents apply and their periods, no amounts.

- **Rules:** `national.json` (12 rules: SOAT; RTM private, moto and public; vehicle tax for private vehicles and motos over 125 cc; policies; taxi operation card 2 years and other modalities without period; collective useful life 20 years, 24 with Ley 2198; preventive review), `municipalities/11001.json` (Bogotá semaforización) and `05001.json` (Medellín circulation tax for public taxis, buses and busetas), plus `schema/legal-rules.schema.json`. No department files and no `reference-values.json`: nothing verified to put in them.
- **Code:** `Application/Legal/` (loader, resolver, due date, status and monthly cost rules, reader, 4 use cases), 3 controllers, `monthlyLegalCost` in the vehicle detail. No migration (`obligations` and `expenses` already existed).
- **AC1, AC2, AC4, AC6:** `tests/CarLedger.Tests/Legal/` — fixtures for a moto in Barranquilla (and one of 125 cc without tax), a private car in Medellín, taxis in Bogotá and Medellín, a school buseta in Cali, private and public dump trucks in Bogotá, collectives before and after 2021; first RTM 5 years (car 2024) and 2 years (moto, taxi), none for a private car registered before 2023-05-19; a rule valid from tomorrow does not change today; 12 days to due → DueSoon with 15, UpToDate with 10.
- **AC3, AC6 against the running API** (`node backend/scripts/check-legal.mjs`, a Release build on port 5347 with a real card, 13/13 PASS): SOAT payment of $447.300 → 201, due +12 months, `monthlyLegalCost` 37.000 in the detail; DueSoon/UpToDate by changing the profile's lead days; `obligation.not_applicable`, `obligation.invalid_paid_on`; restrictions `hasRule: false`; help with 14 rules and 401 without a session; another user's vehicle → 404 on every legal route.
- **AC5:** the Release build started with `national.json` changed to `"obligation": "Soatt"` refused to start: `…rules\national.json is not valid at $.rules[0].obligation: The JSON value could not be converted to CarLedger.Models.Legal.ObligationType`. Loader tests cover unknown fields, missing `verifiedOn` and file names that are not DANE codes.
- **AC7:** `dotnet build -c Release` 0 warnings; `dotnet test` 190/190 (Release: the user's running API locked `bin/Debug`); `api-reference.md`, `architecture.md`, the yearly checklist in `bc/workflow.md` and `Application/Legal/README.md` updated.

