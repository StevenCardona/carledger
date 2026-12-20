# CarLedger — API reference (for the frontend)

The contract between `backend/` and `web/`. The frontend never calls an endpoint or reads a field that is not here. Each BC spec adds its endpoints when it is done; every route, field and error code here must exist in the code and nothing else.

**Status:** `/health` (BC-01), the profile endpoints (BC-04), the catalogs and vehicle creation (BC-05).

---

## 1. Basics

- Base path `/api`. JSON, camelCase, enums as strings.
- Dates: business dates `YYYY-MM-DD` (America/Bogota); timestamps ISO 8601 UTC. Money: number in COP without decimals.
- Auth: `Authorization: Bearer <Clerk session token>` on every call except `/health`. Any `401` → sign in again.
- In development the Next.js dev server rewrites `/api/*` and `/health` to `http://localhost:5346` (one origin, no CORS).
- Lists are paged in the server: `?page=1&pageSize=20` → `{ items, page, pageSize, total }` unless a spec says otherwise.

## 2. Errors

ProblemDetails with an extra `code`:

```json
{ "status": 404, "detail": "No encontramos ese vehículo.", "code": "vehicle.not_found" }
```

Branch by `code`; `detail` is Spanish and ready to show. `429` carries `Retry-After`. Body over the limit → `413`.

Error-code catalog (each spec adds its own):

| Code | Status | When |
| --- | --- | --- |
| `request.rate_limited` | 429 | Too many requests; wait `Retry-After` seconds |
| `profile.not_found` | 404 | The signed-in user has no profile (should not happen) |
| `profile.name_required` | 400 | Empty name |
| `profile.name_too_long` | 400 | Name over 200 characters |
| `profile.invalid_alert_lead_days` | 400 | `alertLeadDays` is not 5, 10, 15 or 20 |
| `profile.invalid_consent_version` | 400 | The accepted consent version is not the current one |
| `document.invalid_file` | 400 | Missing, empty, over 5 MB, or not a JPG / PNG / WebP / PDF of 1–2 pages (checked by content) |
| `document.number_required` | 400 | Confirming a cédula without its number |
| `document.not_found` | 404 | The document or file does not exist or is not the user's |
| `document.already_confirmed` | 409 | The cédula reading was already confirmed |
| `vehicle.type_not_supported` | 400 | The card is of a class outside v1 (tractor-trailer, machinery, quad bike…) |
| `vehicle.card_unreadable` | 400 | The AI could not read must-match fields; `fields` lists them; ask for another photo |
| `vehicle.card_mismatch` | 400 | The form differs from the card; `fields` = `[{ field, cardValue, formValue }]` |
| `vehicle.owner_mismatch` | 400 | "In my name" but the card owner is not the user (by document number) |
| `vehicle.id_card_required` | 400 | "In my name" but the user has no confirmed cédula |
| `vehicle.type_not_allowed` | 400 | The chosen type does not correspond to the card class and service |
| `vehicle.modality_not_allowed` | 400 | The modality is not allowed for the type and service |
| `vehicle.invalid_year` | 400 | The card's model year is not plausible; retake the photo |
| `vehicle.invalid_km` | 400 | Kilometres missing or out of range (0 – 3 000 000) |
| `vehicle.municipality_not_found` | 400 | Registration municipality missing or unknown |
| `vehicle.in_my_name_required` | 400 | `isInMyName` missing |
| `vehicle.plate_taken` | 409 | The user already has an active vehicle with that plate |
| `catalog.make_not_found` | 404 | Unknown make id |
| `ai.unavailable` | 503 | The AI provider did not answer (no connection, no credit, timeout): the user can retry or type the data |
| `ai.invalid_response` | 400 | The AI answered something unusable (empty or wrong shape) after retries: ask for a clearer picture |

## 3. Endpoints

| Method | Route | Spec | Notes |
| --- | --- | --- | --- |
| GET | `/health` | BC-01 | Anonymous; database check |

### Profile (BC-04)

The first authenticated call creates the user (and its fixed person "Cliente ocasional"); there is no sign-up endpoint. Onboarding is complete when `isOnboardingComplete` is `true` (name and consent).

`ProfileOutput`: `{ fullName, email, alertLeadDays, consentAcceptedAt, consentVersion, hasIdCard, isOnboardingComplete }` — `fullName`, `email`, `consentAcceptedAt` and `consentVersion` are `null` until set; `alertLeadDays` is 15 for a new user.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| GET | `/api/profile` | — | `ProfileOutput` |
| PUT | `/api/profile` | `{ fullName, alertLeadDays }` (5, 10, 15 or 20) | `ProfileOutput` |
| POST | `/api/profile/consent` | `{ version }` — the current consent version (`Profile:ConsentVersion`, today `2026-12-20`) | `ProfileOutput` |

### User's cédula (BC-04)

Upload → the AI reads it → the user checks the fields → confirm. Nothing is saved as the current cédula until it is confirmed; a new confirmed one leaves the previous as history. Files are stored encrypted and only the owner downloads them.

`IdCardOutput`: `{ documentId, uploadedAt, documentNumber, lastNames, firstNames, birthDate }` (text exactly as printed; any field can be `null`).

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/profile/id-card` | `multipart/form-data`: `front` (required), `back` (optional); a single PDF with both sides goes in `front`. Rate limit `ai` | `IdCardOutput` (the reading, not yet confirmed) |
| PUT | `/api/profile/id-card/{documentId}` | `{ documentNumber, lastNames, firstNames, birthDate }` as the user checked them; `documentNumber` required | `IdCardOutput` (confirmed; its number goes to the profile, and the name too if the profile had none) |
| GET | `/api/profile/id-card` | — | `{ current: IdCardOutput \| null, history: [{ documentId, uploadedAt, isCurrent }] }`, history = every confirmed one, newest first |
| GET | `/api/profile/id-card/{documentId}/front` | — | The picture (`Cache-Control: private, no-store`) |
| GET | `/api/profile/id-card/{documentId}/back` | — | The picture; `404` when none was uploaded |

### Catalogs (BC-05)

All need a token. Lists are short and not paged.

| Method | Route | Answer |
| --- | --- | --- |
| GET | `/api/catalog/vehicle-types` | `{ types: [{ code, name, group, classes, services }], modalities: [{ code, name, service, types, extraData }] }`. Show the modalities whose `service` is the card's and whose `types` include the chosen type; `extraData` names the optional fields to ask (`platforms`, `company`, `route`, `internalNumber`, `operationCardNumber`, `clients`) |
| GET | `/api/catalog/municipalities?query=` | up to 20 `{ id, name, departmentName }`, ignoring accents and capitals |
| GET | `/api/catalog/makes?query=` | up to 20 `{ id, name }` |
| GET | `/api/catalog/makes/{makeId}/models?query=&group=` | up to 50 `{ id, name, group }`; `group` is `Moto`, `Liviano`, `Pasajeros` or `Carga` (optional) |

### Create a vehicle (BC-05)

There are no drafts: two calls, and the vehicle exists only after the second one succeeds.

**1. Read the card** — `POST /api/vehicles/card-readings`, `multipart/form-data` with `front` (required) and `back` (optional; a PDF with both sides goes in `front`). Rate limit `ai`. Answer:

```json
{
  "readingId": "…",
  "fields": { "plate": "ABC123", "vehicleClass": "AUTOMOVIL", "service": "Private", "brand": "…", "line": "…", "year": 2019,
              "displacementCc": 1197, "fuel": "Gasoline", "color": null, "bodyType": null, "capacity": null, "engineNumber": null,
              "vin": null, "serialNumber": null, "chassisNumber": null, "transitLicenceNumber": null, "transitAuthority": null,
              "registrationDate": null },
  "typeOptions": [{ "code": "Car", "name": "Carro" }],
  "suggestedMunicipalityId": "…", "suggestedMunicipalityName": "…",
  "unreadFields": []
}
```

- A field with a value is **locked** in the form; a `null` field is editable. The owner on the card is never returned.
- `typeOptions` has one entry (lock it) or two (a truck: pick one). `suggestedMunicipalityId` is only a suggestion by name; the user confirms the city.
- `unreadFields` lists must-match fields the AI could not read (`plate`, `vehicleClass`, `service`, `brand`, `line`, `year`). If it is not empty the vehicle cannot be created: ask for another photo.
- Errors: `document.invalid_file`, `vehicle.type_not_supported`, `ai.unavailable` (503: offer to try again).

**2. Create** — `POST /api/vehicles` with JSON → `201` `{ id, plate, makeName, lineName, year, type, isInUserName }`.

| Field | Notes |
| --- | --- |
| `cardReadingId` | The `readingId` of step 1 (single use; another user's → 404) |
| `plate`, `vehicleClass`, `service`, `brand`, `line`, `year` | As in `fields`. They must equal the card (accents, capitals and spaces ignored; a plate keeps 0 and O apart) |
| `displacementCc`, `fuel` | Must equal the card when the card shows them |
| `color`, `bodyType`, `capacity`, `engineNumber`, `vin`, `serialNumber`, `chassisNumber`, `transitLicenceNumber`, `transitAuthority`, `registrationDate` | What the card shows wins; otherwise the value sent is used |
| `axles` | Optional, never on the card |
| `type` | One of `typeOptions` |
| `modality`, `modalityDetails` | From the catalog; `modality` defaults to `PersonalUse` for private service. `modalityDetails`: `{ platforms, company, internalNumber, operationCardNumber, route, clients }`, only what the modality asks for is kept |
| `registrationMunicipalityId` | Required |
| `km` | Required, today's odometer; it becomes the first reading |
| `isInMyName` | Required. `true` → the card owner's document number must equal the user's cédula; `false` → created and flagged |
| `purchaseDate`, `purchasePrice`, `taxAppraisal` | Optional |

Errors: `vehicle.card_mismatch` and `vehicle.card_unreadable` (with `fields`), `vehicle.owner_mismatch`, `vehicle.id_card_required`, `vehicle.type_not_allowed`, `vehicle.modality_not_allowed`, `vehicle.invalid_year`, `vehicle.invalid_km`, `vehicle.municipality_not_found`, `vehicle.in_my_name_required`, `vehicle.plate_taken` (409), `document.not_found` (404). Nothing is created when any of them is returned. The error body is `{ status, title, detail, code, fields? }`.
