# BC-05 — Vehicle registration with verified card

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-05-vehicle-registration` |
| Depends on | BC-04 |

## Goal

A user creates a vehicle only from its registration card: the AI reads it, the form is prefilled, and the vehicle is created only when every must-match field equals the card (and, if "in my name", the card owner equals the user's cédula). Otherwise it stays a draft.

## Scope

**In:**

- `rules/vehicle-types.json` + schema: types (KB §4.1), RUNT classes, groups, modalities per type and service (KB §4.2), extra data per modality, required licence, must-match fields (from BC-02). Loaded at startup.
- Catalog endpoints: `GET /api/catalog/vehicle-types`, `/municipalities?query=`, `/makes?query=`, `/makes/{id}/models?query=`.
- `POST /api/vehicles/drafts` (card front + back) → stores the card (encrypted), reads it (`ReadRegistrationCard`), returns draft id + prefilled fields + confidence. Reading unavailable → draft without fields, retry endpoint.
- `PUT /api/vehicles/drafts/{id}` (form fields: type, service, modality, plate, make/model, year, municipality, km, in-my-name, optional data); `POST /api/vehicles/drafts/{id}/card` (retake photo).
- `POST /api/vehicles/drafts/{id}/confirm` → `VerifyRegistrationCard` (pure rule, normalised comparison) → creates the vehicle (`active`), its first odometer reading and its modality; or 400 `vehicle.card_mismatch` with the list of fields (card value vs form value); or 400 `vehicle.owner_mismatch`; 409 `vehicle.plate_taken`. Vehicles of classes outside v1 → 400 `vehicle.type_not_supported`.
- Out-of-name vehicles allowed and flagged.
- `api-reference.md`.

**Out:** edit, list, detail, odometer (BC-06); legal obligations (BC-07).

## Decisions

- No override of a mismatch (KB §5.2, D-17). Drafts older than 30 days are discarded `[to agree]`.

## Tasks

- [ ] 1. `vehicle-types.json` + schema + loader + catalog endpoints
- [ ] 2. Draft upload + reading + retry + retake
- [ ] 3. `VerifyRegistrationCard` rule with unit tests (accents, spaces, case, `0`/`O` in plates not merged)
- [ ] 4. Confirm use case
- [ ] 5. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — With a real card and correct form data → vehicle created (script)
- [ ] AC2 — Changing the year in the form → 400 `vehicle.card_mismatch` listing `year` with both values; nothing created
- [ ] AC3 — "In my name" with a card of another owner → 400 `vehicle.owner_mismatch`; same card with "not in my name" → created and flagged
- [ ] AC4 — With the AI provider stopped → draft saved; after restarting, retry reads it
- [ ] AC5 — A tractor-trailer card → 400 `vehicle.type_not_supported`
- [ ] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
