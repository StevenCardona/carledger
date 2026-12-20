# BC-05 — Vehicle registration with verified card

| Field | Value |
| --- | --- |
| Status | Done |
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
  - 400 for what the card does not decide: `vehicle.type_not_allowed`, `vehicle.modality_not_allowed`, `vehicle.invalid_year`, `vehicle.invalid_km`, `vehicle.municipality_not_found`, `vehicle.in_my_name_required`;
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

- [x] 1. `vehicle-types.json` + loader + catalog endpoints; remove the `Draft` vehicle status
- [x] 2. Card reading upload (`POST /api/vehicles/card-readings`)
- [x] 3. `VerifyRegistrationCard` rule with unit tests (accents, spaces, case, `0`/`O` in plates not merged)
- [x] 4. Create vehicle use case and endpoint
- [x] 5. Tests + api-reference

## Acceptance criteria

- [x] AC1 — With a real card and correct form data → vehicle created (script)
- [x] AC2 — Changing the year in the form → 400 `vehicle.card_mismatch` listing `year` with both values; nothing created
- [x] AC3 — "In my name" with a card of another owner → 400 `vehicle.owner_mismatch`; same card with "not in my name" → created and flagged
- [x] AC4 — With the AI provider unavailable → 503 `ai.unavailable` and nothing stored; the same upload works once it is back
- [x] AC5 — A card of a class outside v1 (tractor-trailer) → 400 `vehicle.type_not_supported` (rule test; no real card available)
- [x] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- A card read but never used stays stored as a card without a vehicle (encrypted files in `data/files`); a cleanup of old ones is not needed yet.
- Rule tests cover a tractor-trailer; verify with a real card of a class outside v1 and of a truck when one is available.
- The municipality suggestion matches the card's transit-office text by name; check it with more cards (it matched Caloto on the one card we have).
- Make and line are matched to the catalog only when the card text equals the catalog name ignoring capitals; otherwise the vehicle keeps the card text and no catalog link.

## Close-out

Done 2026-12-20. Evidence: `node backend/scripts/check-vehicles.mjs` against the running API (local model `qwen3-vl:2b`), the Clerk development instance and the real card (a motorcycle): 20 checks passed; with an unavailable AI provider the 503 check passed too.

- **AC1** — the card read returned plate, brand, line, year, service and class with no must-match field unread; the correct form → 201. In Neon: one `Active` vehicle, one `Initial` odometer reading (45 000 km), one `PersonalUse` modality, the card linked to the vehicle (current, confirmed), registration municipality Caloto (suggested from the card).
- **AC2** — year changed → 400 `vehicle.card_mismatch` with `{ field: "year", cardValue, formValue }`; a plate with a 0 changed to O is also a difference; nothing was created.
- **AC3** — "in my name" without a cédula → `vehicle.id_card_required`; with a cédula whose number differs from the card owner's → 400 `vehicle.owner_mismatch`; "not in my name" → 201 flagged `isInUserName: false`. The owner's name and document number are stored encrypted (the number is 52 characters of cipher text).
- **AC4** — with OpenAI selected and no credit → 503 `ai.unavailable`, nothing stored; with the local model the same upload works.
- **AC5** — rule tests: tractor-trailer, trailer, machinery and quad bike classes → `vehicle.type_not_supported` (the reading use case returns it before storing anything). Not verified with a real card.
- **AC6** — `dotnet build` 0 warnings, `dotnet test` 106 passed, vulnerable-package list clean, api-reference updated.

Also checked: the same reading cannot be used twice (404), the same plate again → 409 `vehicle.plate_taken`, another user's reading → 404, an `.exe` renamed `.jpg` → 400, a type that does not fit the card class → 400.

Decisions made here:
- **No drafts** (D-38): a card reading is stored as an unconfirmed `Document`; the create call links it to the vehicle. The `Draft` vehicle status was removed.
- **Locked fields are enforced by the server**: must-match fields must equal the card; every other field the card shows is taken from the card; only fields the AI did not read come from the form.
- `Error` can carry a list of fields; `ApiController` returns it as `fields` in the problem.
- `Municipality.NormalizedName` (migration `AddMunicipalityNormalizedName`) so a search for "bogota" finds "Bogotá".
- Rules validated by the loader (every enum value has a rule, modalities only list types that can have their service); no JSON Schema file or extra package.
- `check-auth.mjs` and `check-vehicles.mjs` share `backend/scripts/lib.mjs`.
