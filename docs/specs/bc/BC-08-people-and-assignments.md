# BC-08 — People & assignments

| Field | Value |
| --- | --- |
| Status | In progress |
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

- [ ] 1. People use cases + generic person rules
- [ ] 2. Document upload, reading, comparison, history
- [ ] 3. Assignments with history
- [ ] 4. Licence due date and category check (unit tests)
- [ ] 5. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — Inactivating a person closes their current assignments with today's date; the person and the history stay (test)
- [ ] AC2 — Uploading a licence fills categories and due dates; a typed number that differs is reported, the person is still saved
- [ ] AC3 — Assigning a B1 driver to a buseta returns a category warning
- [ ] AC4 — Deleting or editing "Cliente ocasional" → 409
- [ ] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
