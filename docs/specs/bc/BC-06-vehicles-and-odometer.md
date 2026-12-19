# BC-06 — Vehicles: manage & odometer

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-06-vehicles-and-odometer` |
| Depends on | BC-05 |

## Goal

The user lists and opens their vehicles, edits optional data, changes what the vehicle does, sells or removes it, keeps its card history and its odometer, and sees an informative value estimate.

## Scope

**In:**

- `GET /api/vehicles` (active by default; filter by state; paged in SQL), `GET /api/vehicles/{id}`.
- `PATCH /api/vehicles/{id}` for optional data only. Must-match fields change only with a new card: `POST /api/vehicles/{id}/card` → read → verify → update; old card kept as history.
- `POST /api/vehicles/{id}/modality` (new modality from a date; history kept).
- `POST /api/vehicles/{id}/sell`, `/inactivate`, `DELETE` (soft) — out of totals from that date.
- `GET /api/vehicles/{id}/documents` (card history) + authenticated file download.
- Odometer: `POST /api/vehicles/{id}/odometer` (no regression; explicit correction with reason), `GET` list.
- `rules/depreciation.json` + schema; value estimate in the detail (purchase price and date required; KB §10).
- `api-reference.md`.

**Out:** obligations (BC-07), movements (BC-08+).

## Tasks

- [ ] 1. List, detail, edit optional data
- [ ] 2. New card with verification and history; documents list and download
- [ ] 3. Modality change; sell, inactivate, remove
- [ ] 4. Odometer with no-regression rule and correction
- [ ] 5. Depreciation rule (unit tests) + value in detail
- [ ] 6. Tests + api-reference

## Acceptance criteria

- [ ] AC1 — Another user's vehicle id → 404 on every endpoint (test)
- [ ] AC2 — Odometer lower than the last → 400 `odometer.regression`; with correction → saved and flagged
- [ ] AC3 — Bought at $60.000.000 three years ago → estimate $42.000.000 with the default rule (test); changing `depreciation.json` and restarting changes it, no data migrated
- [ ] AC4 — A new card keeps the old one in history
- [ ] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
