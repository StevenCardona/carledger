# BC-08 — People & assignments

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-08-people-and-assignments` |
| Depends on | BC-06 |

## Goal

The user registers drivers and helpers (optionally from a photo of their cédula or licence), assigns them to vehicles, moves them, ends assignments and inactivates people — never deleting anyone, so the history of who drove what and when stays.

## Scope

**In:**

- `POST/PUT /api/people` (full name required; document, phone, usual role, licence number, categories and due dates, note), `GET /api/people?query=&status=` (paged; each item with usual role, status, current vehicles and licence status), `GET /api/people/{id}` (with assignment history: vehicle, role, from, to).
- `POST /api/people/{id}/document` (ID card **or** licence, front + back) → `ReadIdentityCard` / `ReadDrivingLicence` → read fields + differences with the typed data (no blocking); history kept; authenticated download.
- `POST /api/people/{id}/inactivate` and `/activate` (inactivating ends assignments; from BC-10 it also ends the person's fixed quotas, keeping their debt visible).
- "Cliente ocasional": listed, cannot be edited, inactivated or deleted (409 `person.generic_locked`).
- Assignments: `POST /api/vehicles/{id}/assignments` (person, role, from), `POST /api/assignments/{id}/end` (to), `GET /api/vehicles/{id}/assignments` (current + history). Warning (not blocking) if a person is current driver of two vehicles.
- Current driver(s) with role added to `GET /api/vehicles` items and `GET /api/vehicles/{id}`.
- Licence obligations: due date alert data (Por vencer within the user's alert lead days, KB §11) and category check against the vehicle's type and service (`vehicle-types.json`).
- `api-reference.md`.

## Decisions

Agreed with the user (2026-12-21):

- A person's document (ID card or licence) is applied when uploaded, in one step: it fills what the person lacks (categories and due dates always), reports differences with what was typed and never blocks (AC2). No review-and-confirm step as for the user's own cédula.
- Licence categories per vehicle type and service come from normativa §15 and live in `vehicle-types.json`. An A2 licence also counts for motos up to 125 cc (common practice, marked `[por confirmar]` in the normativa).
- "Por vencer" for licences uses the user's alert lead days (KB §11), not the 30 days mentioned in normativa §15.
- `IdentityCardReader` moves from `Profile/` to `Shared/Documents/` because `People/` uses it too; `DrivingLicenceReader` stays in `People/`.
- No migration: `people`, `driver_assignments` and `documents` already exist.

## Tasks

- [x] 1. People use cases + generic person rules
- [x] 2. Document upload, reading, comparison, history
- [x] 3. Assignments with history
- [x] 4. Licence due date and category check (unit tests)
- [x] 5. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Inactivating a person closes their current assignments with today's date; the person and the history stay (test)
- [x] AC2 — Uploading a licence fills categories and due dates; a typed number that differs is reported, the person is still saved
- [x] AC3 — Assigning a B1 driver to a buseta returns a category warning
- [x] AC4 — Deleting or editing "Cliente ocasional" → 409
- [x] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- A real driving licence picture was not available: the licence path is covered by unit tests on the parser and comparison; check it end to end with a real licence when one is at hand (`backend/scripts/check-people.mjs` can take it like the cédula).
- Higher categories covering lower ones (B2 for B1, C2 for C1…) are not in the normativa: today they get the category warning. Confirm and load in `vehicle-types.json`.
- Inactivating will also end the person's fixed quotas (BC-10).
- There is no delete route at all (nobody is deleted, KB §9), so AC4 "deleting" is covered by the absence of the route; editing, inactivating and activating "Cliente ocasional" give 409.
- FE-06 builds the people screens with these endpoints.

## Close-out

Done on 2026-12-21.

- **Code:** `Application/People/` (11 use cases, `PersonDetailReader`, rules `CalculateLicenceState`, `CheckLicenceCategory`, `ComparePersonDocument`, `BuildAssignmentWarnings`), 3 controllers, licence categories per type and service in `vehicle-types.json` (normativa §15), `assignedPeople` in the vehicle list and detail. `IdentityCardReader` moved to `Shared/Documents/`; the due status (`ObligationStatus`) moved to `Shared/Alerts/` because legal documents and licences share it. No migration.
- **AC1:** unit test and the running API: inactivating ends the current assignment with today's date; the person, the assignment and the history stay; an inactive person cannot be assigned (`person.inactive`).
- **AC2:** `tests/CarLedger.Tests/People/PersonDocumentTests.cs` — a licence fills categories and due dates (`"C 1"`, `"b1"`, `15/03/2028` parsed; unknown categories dropped), a typed number that differs is reported and kept, an empty licence number is filled. Against the API with a real cédula (PDF): read, saved as current, the name difference reported, the person saved and its empty document filled, front downloadable.
- **AC3:** unit tests — B1 in a public buseta → `assignment.licence_category` (needs C2), helpers get no warning; per-type table checked for motos by displacement, taxi, car, dump truck. Against the API: a C1 licence assigned to a private moto → the same warning, assignment saved.
- **AC4:** unit test and API: editing, inactivating and activating "Cliente ocasional" → 409 `person.generic_locked`.
- **AC5:** `dotnet build -c Release` 0 warnings; `dotnet test` 216/216; `node backend/scripts/check-people.mjs` 19/19 and `check-legal.mjs` 13/13 on a Release build at port 5347 (the user's API locks `bin/Debug`); `api-reference.md` updated. The check found that sorting assignments by role in PostgreSQL is alphabetical (the enum is text): now sorted in memory.

