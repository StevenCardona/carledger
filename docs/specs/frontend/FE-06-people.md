# FE-06 — Conductores

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-06-people` |
| Depends on | FE-04, BC-08 |

## Goal

The user manages drivers and helpers: adds them (optionally from a photo of their cédula or licence), assigns them to vehicles, moves them, ends assignments and inactivates them, and sees who drove what and when.

## Scope

**In:**

- `/people`: list with status and current vehicles; "Cliente ocasional" shown, locked.
- Add/edit person: few fields, optional document photo with reading and differences (not blocking).
- `/people/[id]`: data, document and its history, licence due dates, assignment history; inactivate/activate.
- In the vehicle detail: assign, end assignment, current people with role; category warning.

## Tasks

- [ ] 1. List and person form
- [ ] 2. Document photo flow
- [ ] 3. Person page
- [ ] 4. Assignments in the vehicle detail
- [ ] 5. Tests

## Acceptance criteria

- [ ] AC1 — Moving a driver from one taxi to another keeps the history on both vehicles
- [ ] AC2 — Licence photo fills categories and due dates
- [ ] AC3 — Checked at 360 px and desktop; FE-00 states respected

## Follow-ups

## Close-out
