# BC-05 — Vehicle registration with verified card

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/bc-05-vehicle-registration` |
| Depends on | BC-04 |

## Goal

A user creates a vehicle only from its registration card, in two calls and with no drafts (D-38): the card is uploaded and read by the AI, which fixes the fields it read and leaves the rest editable; then the vehicle is created only if the form agrees with the card (and, if "in my name", the card owner equals the user's cédula). If anything differs, nothing is created.

## Scope

**In:**

- `rules/vehicle-types.json`: types (KB §4.1) with group and RUNT classes, modalities per type and service (KB §4.2) with their optional extra data, the must-match fields (from BC-02). Loaded and checked at startup; an inconsistent file stops the API with a clear message.
- Catalog endpoints: `GET /api/catalog/vehicle-types`, `/municipalities?query=`, `/makes?query=`, `/makes/{id}/models?query=` (optional `group`).
- `POST /api/vehicles/card-readings` (card front + back, multipart): checks the files, reads them (`ReadRegistrationCard`), stores them encrypted as a card waiting for its vehicle, and returns the reading id with the form prefill: the fields the AI read (to show locked), the type options, the service, a suggested municipality, and the must-match fields it could not read. A class outside v1 → 400 `vehicle.type_not_supported` right here. AI unavailable → 503 `ai.unavailable` (the user uploads again).
- `POST /api/vehicles` (the form + the reading id) → `VerifyRegistrationCard` (pure rule, normalised comparison) → creates the vehicle (`Active`), its first odometer reading, its modality and links the card to it. Otherwise:
  - 400 `vehicle.card_mismatch` with each field, the card value and the form value;
  - 400 `vehicle.card_unreadable` with the must-match fields the AI could not read (retake the photo);
  - 400 `vehicle.owner_mismatch`, or `vehicle.id_card_required` when "in my name" and the user has no confirmed cédula;
  - 400 `vehicle.invalid` for what the card does not decide (type not allowed for that class and service, modality not allowed for the type, year or km out of range, municipality unknown);
  - 404 `document.not_found` for a reading that is not the user's; 409 `vehicle.plate_taken`.
- Out-of-name vehicles allowed and flagged.
- `api-reference.md`.

**Out:** edit, list, detail, odometer (BC-06); legal obligations (BC-07); a JSON Schema file for the rules (the loader checks the file instead, no extra package).

## Decisions

- **No drafts, no override** (D-38, D-17). The server never trusts the form for what the card says: the fields the AI read must equal the card; the fields it did not read are taken from the form.
- **Must-match fields:** plate, vehicle class, service, brand, line and model year must be read and must equal the form; cylinder capacity and fuel must equal it when the card shows them. Every other field the card shows (colour, body, capacity, numbers, dates) is taken from the card; the form value is ignored.
- **Municipality** is chosen by the user from the catalog (the card only has the transit office text, matched by name as a suggestion): it decides the legal rules, so it is never inferred silently.
- A reading that is never used stays as a card without a vehicle; cleaning those up is not needed yet.

## Tasks

- [ ] 1. `vehicle-types.json` + loader + catalog endpoints; remove the `Draft` vehicle status
- [ ] 2. Card reading upload (`POST /api/vehicles/card-readings`)
- [ ] 3. `VerifyRegistrationCard` rule with unit tests (accents, spaces, case, `0`/`O` in plates not merged)
- [ ] 4. Create vehicle use case and endpoint
- [ ] 5. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — With a real card and correct form data → vehicle created (script)
- [ ] AC2 — Changing the year in the form → 400 `vehicle.card_mismatch` listing `year` with both values; nothing created
- [ ] AC3 — "In my name" with a card of another owner → 400 `vehicle.owner_mismatch`; same card with "not in my name" → created and flagged
- [ ] AC4 — With the AI provider unavailable → 503 `ai.unavailable` and nothing stored; the same upload works once it is back
- [ ] AC5 — A card of a class outside v1 (tractor-trailer) → 400 `vehicle.type_not_supported` (rule test; no real card available)
- [ ] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
