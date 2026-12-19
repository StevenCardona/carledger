# FE-03 — Vehicles: list & add with verified card

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-03-vehicles-list-and-add` |
| Depends on | FE-02, BC-05, BC-06 |

## Goal

The user sees their vehicles and adds a new one from the photo of its registration card: the form comes prefilled, differences are shown one by one in friendly words until everything matches, and the vehicle is created — or left as a draft to finish later.

## Scope

**In:**

- `/vehicles`: cards with name + plate, type, what it does; drafts shown as "Por terminar"; empty state that invites.
- `/vehicles/new`: card capture (front + back, camera or file, PDF allowed) → reading state → form (type, service, what it does, plate, make/model with search, year, city, km, "¿está a tu nombre?", optional details folded) → confirm.
- Mismatch screen: each field with "En la tarjeta dice … / tú escribiste …", buttons "Usar lo de la tarjeta", "Corregir", "Tomar otra foto"; never "save anyway".
- Owner mismatch and "not in my name" tip; cédula missing → upload inline (FE-02 component).
- AI unavailable → "Guardamos tu borrador, te avisamos cuando podamos leerla".
- Celebration on success ("¡Listo! Tu Spark ya está en CarLedger").

## Tasks

- [ ] 1. List page
- [ ] 2. Capture + reading + form
- [ ] 3. Mismatch and owner flows
- [ ] 4. Drafts
- [ ] 5. Tests for mapping and form logic

## Acceptance criteria

- [ ] AC1 — With a real card on a phone the vehicle is created in under 2 minutes (timed in the close-out)
- [ ] AC2 — Changing the year shows the difference and blocks creation until fixed
- [ ] AC3 — Draft flow works with the AI provider stopped
- [ ] AC4 — Checked at 360 px and desktop; FE-00 states respected

## Follow-ups

## Close-out
