# BC-06 — Vehicles: manage & odometer

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-06-vehicles-and-odometer` |
| Depends on | BC-05 |

## Goal

The user lists and opens their vehicles, edits what is editable (KB §4.6), keeps up to 5 photos, changes what the vehicle does, sells or removes it, keeps its card history and its odometer, and sees an informative value estimate.

## Scope

**In:**

- `GET /api/vehicles` (active by default; filter by state and type; paged in SQL). Each item: id, make + line, year, plate, city of registration, type, service, modality, current km, state, in-my-name, verified, cover photo id and photo ids. BC-08 adds the current driver; BC-12 adds the month figures (D-35).
- `GET /api/vehicles/{id}`: the same plus card data, modality data, purchase date and price, appraisal and the value estimate.
- `PATCH /api/vehicles/{id}` only for purchase date, purchase price and appraisal. Card data (KB §4.6) changes only with a new card: `POST /api/vehicles/{id}/card` → read → verify → update; old card kept as history (D-34).
- Photos (D-33): `POST /api/vehicles/{id}/photos` (JPG, PNG or WebP, up to 5 per vehicle; the first becomes the cover), `PUT /api/vehicles/{id}/photos/{photoId}/cover`, `DELETE /api/vehicles/{id}/photos/{photoId}`, `GET /api/vehicles/{id}/photos/{photoId}` (authenticated file, encrypted at rest through `FileStorage`).
- `POST /api/vehicles/{id}/modality` (new modality from a date; history kept).
- `POST /api/vehicles/{id}/sell`, `/inactivate`, `DELETE` (soft) — out of totals from that date.
- `GET /api/vehicles/{id}/documents` (card history) + authenticated file download.
- Odometer: `POST /api/vehicles/{id}/odometer` (no regression; explicit correction with reason), `GET` list.
- `rules/depreciation.json` + schema; value estimate in the detail (purchase price and date required; KB §10).
- `api-reference.md`.

**Out:** obligations (BC-07), current driver (BC-08), movements (BC-09+), month figures on cards and the vehicle summary (BC-12).

## Tasks

- [ ] 1. List, detail, edit purchase and appraisal
- [ ] 2. Photos: upload, cover, remove, download
- [ ] 3. New card with verification and history; documents list and download
- [ ] 4. Modality change; sell, inactivate, remove
- [ ] 5. Odometer with no-regression rule and correction
- [ ] 6. Depreciation rule (unit tests) + value in detail
- [ ] 7. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — Another user's vehicle id → 404 on every endpoint (test)
- [ ] AC2 — Odometer lower than the last → 400 `odometer.regression`; with correction → saved and flagged
- [ ] AC3 — Bought at $60.000.000 three years ago → estimate $42.000.000 with the default rule (test); changing `depreciation.json` and restarting changes it, no data migrated
- [ ] AC4 — A new card keeps the old one in history; `PATCH` with a plate or year → 400 `vehicle.card_field_locked`
- [ ] AC5 — A sixth photo → 400 `vehicle.photo_limit`; removing the cover makes the next photo the cover; another user's photo → 404
- [ ] AC6 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
