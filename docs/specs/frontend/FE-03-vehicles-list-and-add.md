# FE-03 — Vehicles: list & add with verified card

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/fe-03-vehicles-list-and-add` |
| Depends on | FE-02, BC-05, BC-06 |

## Goal

The user sees their vehicles and adds a new one from the photo of its registration card: the form comes prefilled, differences are shown one by one in friendly words until everything matches, and the vehicle is created. There are no drafts (D-38).

## Scope

**In:**

- `/vehicles` (wireframe 04): page header with subtitle, filter chips by type, cards with cover photo (carousel when there are several), plate with city, name + year, service, what it does, driver (from FE-06) and km; empty state that invites. The month figures and the alert tag on each card arrive with FE-09 (BC-12).
- `/vehicles/new` (wireframes 05a–05e): card capture (front + back, camera or file, PDF allowed) → reading state → form (what the AI read is locked, the rest is editable: type, service, what it does, plate, make/model with search, year, city, km, "¿está a tu nombre?", optional details folded; ⓘ help on service, city and what it does) → confirm.
- Mismatch screen: each field with "En la tarjeta dice … / tú escribiste …", buttons "Usar lo de la tarjeta", "Corregir", "Tomar otra foto"; never "save anyway".
- Owner mismatch and "not in my name" tip; cédula missing → upload inline (FE-02 component).
- AI unavailable → "No pudimos leer la tarjeta ahora. Inténtalo de nuevo en un rato" with a retry button; a field the AI could not read among the must-match ones → "Toma otra foto".
- Celebration on success ("¡Listo! Tu Spark ya está en CarLedger").

## Decisions

- A card field the AI read (with a value) is locked; an empty one is editable (D-38, user 2026-12-20). If an empty one is a must-match field (`unreadFields`), the form says from the start that the vehicle cannot be created without reading it and offers "Tomar otra foto"; the API refuses it anyway (`vehicle.card_unreadable`). No backend change.
- The differences screen (05c) stays as the answer to a `vehicle.card_mismatch` from the API, with "Usar lo de la tarjeta" and "Tomar otra foto"; with locked fields it should not happen.
- No drafts (D-38): "Guardar borrador", the "Por terminar" card and wireframe 05e are dropped.
- The cédula dialog and its flow move from `modules/profile` to `shared/`, so Perfil and the ownership step both use them.
- Left out here: driver on the card (FE-06), month figures and alerts (FE-09), photo upload (FE-04), make/model search (they always come from the card), unread optional card fields (colour, VIN…), the side preview panel and the counts on the type chips.
- A phone opens the dev server on the local network for AC1: `next dev` already listens on every interface, so instead of a `dev:lan` script `next.config.ts` allows private network origins (`allowedDevOrigins`).

## Tasks

- [x] 1. List page
- [x] 2. Capture + reading + form
- [x] 3. Mismatch and owner flows
- [x] 4. Tests for mapping and form logic

## Acceptance criteria

- [x] AC1 — With a real card on a phone the vehicle is created in under 2 minutes (timed in the close-out); on the same phone, a real cédula uploaded in Perfil shows name and number read and confirming saves it (moved from FE-02 AC3)
- [x] AC2 — A must-match field the AI could not read is editable but blocks creation and asks for another photo; a `vehicle.card_mismatch` from the API shows each difference with "Usar lo de la tarjeta" and "Tomar otra foto" (rewritten with the user, D-38)
- [x] AC3 — With the AI provider stopped the app explains it and the retry works once it is back
- [x] AC4 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here; also onboarding, Perfil (lead days saved without reload) and the app shell bottom bar at 360 px (moved from FE-02 AC2 and AC4)

## Follow-ups

- Photo upload, cover and removal belong to the detail (FE-04); the list only shows them.
- After saving, the app goes to `/vehicles?created=<id>` with the "¡Listo!" dialog (user, 2026-12-20); FE-04 changes the target to `/vehicles/<id>`.
- Driver on the card (FE-06) and month figures and alerts (FE-09), dropped from wireframe 04 here.
- The registration card back stays optional (the API allows a PDF with both sides in `front`); only the cédula back is required.
- A phone on the LAN needs the API started with `Clerk__AuthorizedParties__1=http://<PC IP>:3001` (environment, not `appsettings.json`): decide whether `workflow.md` should say so.

## Close-out

Done 2026-12-20 on `spec/fe-03-vehicles-list-and-add`.

- **AC1:** the user checked on a phone over the LAN, with a real card and a real cédula, and reported it all fine. The time to create the vehicle was not reported, so the under-2-minutes figure is not recorded.
- **AC2:** an unread must-match field is editable, the notice names it and offers "Tomar otra foto", and "Continuar" stays disabled; the API refuses it anyway (`vehicle.card_unreadable`). A `vehicle.card_mismatch` opens the differences step with "Usar lo de la tarjeta" per field and "Tomar otra foto". Mapping and error reading are covered by unit tests; no real card produced a mismatch (read fields are locked).
- **AC3:** a failed reading shows `ai.unavailable` as its own message and the API detail otherwise; "Continuar" reads again with the same photos. Reported fine by the user.
- **AC4:** reviewed by the user at 360 px and desktop (list, wizard, onboarding, Perfil lead days, bottom bar). Changes asked during review: the cédula back is required and the AI notice is gone from both capture screens (`security.md` records the decision).
- Over HTTP through the rewrite on 3001 with a new Clerk test user: catalog 11 types and 12 modalities; "medellin" finds Medellín; empty list and `?type=` filter; a text file → `document.invalid_file`; an unknown reading → `document.not_found`; the dev server answers on the LAN address.
- Checks: `npm run build`, `npm run lint` 0 warnings, `npm test` 47 green, `npm audit` 0 vulnerabilities.
- After the first merge the user reviewed it again and asked for changes, made on this branch and merged again: full-width wizard with equal capture tiles; the screens rebuilt from the wireframe markup and CSS (steps line, Vista previa panel, type tiles, details always visible, yellow/white plate, vehicle card); km and money with thousands separators; a shared `TextField` with icons (cédula review in two columns, onboarding, edit name, vehicle form); no celebration page: after saving, Mis vehículos opens with the "¡Listo!" dialog. Same checks green again.
