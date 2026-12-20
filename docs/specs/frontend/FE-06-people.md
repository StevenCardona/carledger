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

- `/people` (wireframe 07a): page header with subtitle (same as Pendientes and Mis vehículos), list with role, status, current vehicle and licence status; "Cliente ocasional" shown, locked, with ⓘ help.
- Add/edit person dialog: name, role, phone; optional cédula or licence photo with reading and differences (not blocking); details folded.
- `/people/[id]` (wireframe 07b): data, documents and their history, licence due dates, vehicles now and before; "⋯" with edit, upload document, inactivate/activate. The quota metrics and deliveries of the page arrive with FE-07 (BC-10).
- In the vehicle detail: "Quién lo maneja" card with assign (dialog with role and from), end assignment, current people with role; category and "already driving another vehicle" warnings.

## Tasks

- [ ] 1. List and person form
- [ ] 2. Document photo flow
- [ ] 3. Person page
- [ ] 4. Assignments in the vehicle detail
- [ ] 5. Tests

## Acceptance criteria

- [ ] AC1 — Moving a driver from one taxi to another keeps the history on both vehicles
- [ ] AC2 — Licence photo fills categories and due dates
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here

## Follow-ups

## Close-out
