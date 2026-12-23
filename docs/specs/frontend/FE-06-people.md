# FE-06 — Conductores

| Field | Value |
| --- | --- |
| Status | Done |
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

- [x] 1. List and person form
- [x] 2. Document photo flow
- [x] 3. Person page
- [x] 4. Assignments in the vehicle detail
- [x] 5. Tests

## Acceptance criteria

- [x] AC1 — Moving a driver from one taxi to another keeps the history on both vehicles
- [ ] AC2 — Licence photo fills categories and due dates → moved to FE-10 (no licence image to test with)
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here → visual check moved to FE-10

## Follow-ups

- "+ Asignar" from the person page (07b rail): today assignments are made from the vehicle page only, as task 4 says.
- Assignment warnings are shown after saving (the API returns them with the new assignment); showing them before saving would need a preview endpoint.
- Quota metrics, deliveries and the "Cuota fija" card of 07b come with FE-07.

## Close-out

- **Built:** `/people` (Activos/Inactivos chips, rows with role, status, quota, plate and one badge: inactive, "Te debe", licence expired or due in N days; "Cliente ocasional" first, locked, with ⓘ); add/edit dialog (optional cédula or licence photo read after saving, differences shown without blocking, folded details with document, licence number and categories with due dates); `/people/[id]` (header with ⋯ edit / upload / inactivate-activate, Cédula and Licencia cards with masked number, status and photos, earlier photos, Vehículos now and before); "Quién lo maneja" on the vehicle Resumen rail (current people, Quitar, "+ Asignar" dialog with person, role chips and date, warnings after saving, "Antes: …").
- **Shared code:** the people list (API, model, hook, query keys) lives in `shared/` because the vehicle page assigns people; licence categories are the v1 ones of colombia-normativa §15 (A1, A2, B1, B2, C1, C2).
- **AC1:** `backend/scripts/check-people-pages.mjs` passes 18/18 against the running API through the Next.js proxy: assign, Quitar, assign someone else; the vehicle keeps the ended assignment in its history and the person page shows it under "Antes" with dates; also list fields, licence "Por vencer", edit, cédula upload with differences and photo download, inactivate/activate, "Cliente ocasional" locked and another user's person → 404. One registration card means one vehicle per test user (plates are unique), so moving between two taxis is covered by the BC-08 tests and the end-then-assign flow here.
- **AC2:** not verified end to end: `docs/documents` has no driving licence. The licence goes through the same upload and reading as the cédula (verified above); moved to FE-10 with a real licence.
- **Checks:** `npm run build`, `npm run lint` 0 warnings, `npm test` 81 green, `npm audit` 0, `/people/[id]` without session → 307 to sign-in. No API change.
