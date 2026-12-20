# BC-06 — Vehicles: manage & odometer

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-06-vehicles-and-odometer` |
| Depends on | BC-05 |

## Goal

The user lists and opens their vehicles, edits what is editable (KB §4.6), keeps up to 5 photos, changes what the vehicle does, keeps its card history and its odometer, and sees an informative value estimate.

## Scope

**In:**

- `GET /api/vehicles` (active by default; filter by state and type; paged in SQL). Each item: id, make + line, year, plate, city of registration, type, service, modality, current km, state, in-my-name, verified, cover photo id and photo ids. BC-08 adds the current driver; BC-12 adds the month figures (D-35).
- `GET /api/vehicles/{id}`: the same plus card data, modality data, purchase date and price, appraisal and the value estimate.
- `PATCH /api/vehicles/{id}` only for purchase date, purchase price and appraisal. Card data (KB §4.6) changes only with a new card: `POST /api/vehicles/{id}/card` → read → verify → update; old card kept as history (D-34).
- Photos (D-33): `POST /api/vehicles/{id}/photos` (JPG, PNG or WebP, up to 5 per vehicle; the first becomes the cover), `PUT /api/vehicles/{id}/photos/{photoId}/cover`, `DELETE /api/vehicles/{id}/photos/{photoId}`, `GET /api/vehicles/{id}/photos/{photoId}` (authenticated file, encrypted at rest through `FileStorage`).
- `POST /api/vehicles/{id}/modality` (new modality from a date; history kept).
- `GET /api/vehicles/{id}/documents` (card history) + authenticated file download.
- Odometer: `POST /api/vehicles/{id}/odometer` (no regression; explicit correction with reason), `GET` list.
- `rules/depreciation.json` + schema; value estimate in the detail (purchase price and date required; KB §10).
- `api-reference.md`.

**Out:** selling, inactivating and removing a vehicle (not needed yet; only `Active` is used), obligations (BC-07), current driver (BC-08), movements (BC-09+), month figures on cards and the vehicle summary (BC-12).

## Tasks

- [x] 1. List, detail, edit purchase and appraisal
- [x] 2. Photos: upload, cover, remove, download
- [x] 3. New card with verification and history; documents list and download
- [x] 4. Modality change
- [x] 5. Odometer with no-regression rule and correction
- [x] 6. Depreciation rule (unit tests) + value in detail
- [x] 7. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Another user's vehicle id → 404 on every endpoint (test)
- [x] AC2 — Odometer lower than the last → 400 `odometer.regression`; with correction → saved and flagged
- [x] AC3 — Bought at $60.000.000 three years ago → estimate $42.000.000 with the default rule (test); changing `depreciation.json` and restarting changes it, no data migrated
- [x] AC4 — A new card keeps the old one in history; `PATCH` with a plate or year → 400 `vehicle.card_field_locked`
- [x] AC5 — A sixth photo → 400 `vehicle.photo_limit`; removing the cover makes the next photo the cover; another user's photo → 404
- [x] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out

Done 2026-12-20. Evidence: `node backend/scripts/check-vehicle-management.mjs` against the running API (local model `qwen3-vl:2b`), the Clerk development instance, Neon `dev` (migration `AddOdometerCorrectionReason` applied) and the real card: 27 checks passed. `dotnet build` 0 warnings, `dotnet test` 156 passed, vulnerable-package list clean.

- **AC1** — another user's vehicle → 404 on get, patch, modality, documents, odometer (read and add) and photos; their list is empty.
- **AC2** — a lower reading → 400 `odometer.regression`; a correction without reason → 400 `odometer.reason_required`; with reason → 201, flagged. The current km follows the correction.
- **AC3** — bought at $60.000.000 three years ago → `estimatedValue` 42.000.000 (live and in unit tests); the rate lives in `rules/depreciation.json`.
- **AC4** — a new card keeps the old one in the history (2 cards, one current, both downloadable by the owner only); `PATCH` with a plate or year → 400 `vehicle.card_field_locked`.
- **AC5** — a sixth photo → 400 `vehicle.photo_limit`; removing the cover makes the next photo the cover; another user's photo → 404; the downloaded bytes equal the uploaded ones (encrypted at rest).
- **AC6** — build, tests, vulnerabilities and `api-reference.md` as above.

Decisions made here:
- **Selling, inactivating and removing a vehicle are out** (user, 2026-12-20: there will be no sales for now). Only `Active` is used; the states exist.
- **Residual value 0 %** (KB §18); rate 10 % a year, by whole months. No JSON Schema file: the loader validates at startup, as for `vehicle-types.json`.
- **Odometer correction needs a reason** (`odometer_readings.reason`, 300 characters). The current km is the last reading by date, not the highest, so a correction is respected.
- **A new card is two steps like the first one** (read, then verify); the vehicle takes what the card shows and keeps the rest. A new type or modality is asked only when the old one no longer fits.
- Shared with vehicle creation: `VehicleCatalogLookup`, `CheckCardOwner`, `VehicleModalityBuilder`; `DocumentSide` replaces `IdCardSide`; `UploadedFileReader` replaces two copies in controllers.
- The in-memory test database cannot read the modality JSON, so the successes of get, patch, modality and new card are covered by the live script, and their refusals by unit tests.
- The live script leaves test rows in Neon `dev` (vehicles of deleted Clerk test users).
