# CarLedger — API reference (for the frontend)

The contract between `backend/` and `web/`. The frontend never calls an endpoint or reads a field that is not here. Each BC spec adds its endpoints when it is done; every route, field and error code here must exist in the code and nothing else.

**Status:** `/health` (BC-01), the profile endpoints (BC-04), the catalogs and vehicle creation (BC-05), managing vehicles, photos, cards, modality and odometer (BC-06), legal documents, payments, restrictions and help (BC-07), people, their documents and assignments (BC-08), fuel logs, expenses, receipts and the vehicle history (BC-09).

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
| `vehicle.not_found` | 404 | The vehicle does not exist or is not the user's (every vehicle route) |
| `vehicle.photo_not_found` | 404 | The photo does not exist in that vehicle |
| `vehicle.photo_limit` | 400 | The vehicle already has 5 photos |
| `vehicle.invalid_photo` | 400 | Not a JPG / PNG / WebP of up to 5 MB (checked by content) |
| `vehicle.card_field_locked` | 400 | `PATCH` carried a card field (plate, year…); those change only with a new card |
| `vehicle.invalid_purchase_date` | 400 | Purchase date in the future |
| `vehicle.invalid_amount` | 400 | Purchase price or appraisal negative or too large |
| `vehicle.invalid_modality_date` | 400 | The change date is in the future or before the current modality's |
| `odometer.regression` | 400 | The reading is lower than the last one and is not a correction |
| `odometer.reason_required` | 400 | A correction without its reason |
| `odometer.reason_too_long` | 400 | Reason over 300 characters |
| `odometer.invalid_date` | 400 | Reading date in the future |
| `obligation.not_applicable` | 404 | That document does not apply to the vehicle (no rule for its type, service, modality and city) |
| `obligation.not_payable` | 400 | The document is only a date (`UsefulLife`, `PreventiveReview`): nothing to pay |
| `obligation.invalid_amount` | 400 | Amount missing, zero or too large |
| `obligation.invalid_paid_on` | 400 | Payment date missing or in the future |
| `obligation.invalid_valid_until` | 400 | `validUntil` is not after the payment date |
| `obligation.valid_until_required` | 400 | The rule does not say how long a payment lasts: send `validUntil` |
| `person.not_found` | 404 | The person does not exist or is not the user's |
| `person.generic_locked` | 409 | "Cliente ocasional" cannot be edited, inactivated, activated or get documents |
| `person.document_taken` | 409 | Another person of the account has the same document type and number |
| `person.name_required` | 400 | Empty name |
| `person.name_too_long` | 400 | Name over 200 characters |
| `person.document_incomplete` | 400 | Document type without number or number without type |
| `person.field_too_long` | 400 | Document or licence number over 30, phone over 30 or note over 500 characters |
| `person.invalid_licence_category` | 400 | A licence category that does not exist (A1, A2, B1, B2, B3, C1, C2, C3) |
| `person.inactive` | 400 | The person is inactive: activate them before assigning |
| `document.invalid_type` | 400 | A person's document must be `IdentityCard` or `DrivingLicence` |
| `assignment.not_found` | 404 | The assignment does not exist or its vehicle is not the user's |
| `assignment.role_required` | 400 | `role` missing |
| `assignment.invalid_date` | 400 | Start date in the future, or end date before the start or in the future |
| `assignment.already_assigned` | 409 | The person already has a current assignment in that vehicle |
| `assignment.already_ended` | 409 | The assignment already has an end date |
| `catalog.make_not_found` | 404 | Unknown make id |
| `movement.invalid_amount` | 400 | Amount missing, not a whole number, or outside 1 – 999 999 999 |
| `movement.invalid_date` | 400 | Date in the future |
| `movement.date_locked` | 400 | Changing the date of a movement with km (its km is an odometer reading) |
| `movement.invalid_km` | 400 | Km missing (fuel log) or outside 0 – 3 000 000 |
| `movement.field_too_long` | 400 | Station or provider over 120, description over 500 characters (`fields.field` names it) |
| `movement.needs_confirmation` | 409 | Soft warnings (KB §14): nothing saved; `fields` is `[{ code, detail }]`; send again with `acceptWarnings: true` to save |
| `fuel_log.not_found` | 404 | The fuel log does not exist or is not of that vehicle |
| `fuel_log.invalid_quantity` | 400 | Quantity missing or outside 0,1 – 300 |
| `fuel_log.unit_required` | 400 | `unit` missing |
| `expense.not_found` | 404 | The expense does not exist or is not of that vehicle |
| `expense.invalid_concept` | 400 | Unknown concept, or fuel / maintenance (they have their own forms) |
| `expense.description_required` | 400 | "Otro gasto" without a description |
| `expense.from_document` | 409 | The expense is a document payment (BC-07): it cannot be changed or deleted here |
| `receipt.invalid_file` | 400 | Not a JPG, PNG, WebP or PDF, or over 5 MB |
| `receipt.not_found` | 404 | The movement has no receipt, or is not the user's |
| `income.not_found` | 404 | The income does not exist or is not the user's |
| `income.type_required` | 400 | Income without a type |
| `income.invalid_rental_dates` | 400 | Rental returned before it left |
| `quota.not_found` | 404 | The fixed quota does not exist or is not the user's |
| `quota.direction_required` | 400 | No `direction` |
| `quota.person_required` | 400 | Incoming quota without an active person |
| `quota.counterparty_required` | 400 | Outgoing quota with neither a person nor a counterparty name (or a name over 150 characters) |
| `quota.concept_required` | 400 | Outgoing quota without a selectable expense concept |
| `quota.frequency_required` | 400 | No `frequency` |
| `quota.days_required` | 400 | Daily quota with no applicable day |
| `quota.invalid_end_date` | 400 | End date before the start |
| `quota.invalid_total` | 400 | Number of quotas outside 1 – 1 000 |
| `quota.invalid_date` | 400 | Date in the future or before the quota starts |
| `quota.ended` | 409 | The quota ended: only debt payments and forgiveness are allowed |
| `quota.already_paused` / `quota.not_paused` | 409 | Pause twice, or resume a quota that is not paused |
| `quota.not_due` | 400 | No quota was due that day |
| `quota.entry_exists` | 409 | That quota already has an exception (not paid, partial or not applicable) |
| `quota.invalid_partial` | 400 | Partial payment not above 0 and below the quota |
| `quota.no_debt` | 409 | Debt payment or forgiveness with nothing owed |
| `quota.payment_exceeds_debt` | 400 | Debt payment or forgiveness above what is owed |
| `quota.invalid_entry_type` | 400 | Missing type, or one that is not an exception (`AmountChange`, `Pause`, `Resume` have their own routes) |
| `person.invalid_month` | 400 | `month` is not `yyyy-MM` |
| `maintenance.not_found` | 404 | The maintenance record does not exist or is not on the user's vehicle |
| `maintenance.type_not_found` | 404 | The maintenance type of the plan route does not exist |
| `maintenance.items_required` | 400 | No items, more than 10, a missing type or a repeated one |
| `maintenance.invalid_type` | 400 | An item's type does not exist |
| `maintenance.description_required` | 400 | "Otro" without `otherDescription` |
| `maintenance.field_too_long` | 400 | Description over 200, workshop name over 120 or note over 500 characters (`fields.field` names it) |
| `maintenance.invalid_cost` | 400 | Parts or labour not a whole number of 0 – 999 999 999 |
| `maintenance.invalid_duration` | 400 | Hours outside 0.1 – 2 000 |
| `maintenance.interval_required` | 400 | An active plan item with neither km nor months |
| `maintenance.invalid_interval` | 400 | Interval outside 100 – 1 000 000 km or 1 – 120 months |
| `maintenance.invalid_last_done` | 400 | Last date in the future, or last km above the current km |
| `dashboard.invalid_month` | 400 | `month` is not `yyyy-MM` |
| `dashboard.invalid_months` | 400 | Trend months outside 1 – 24 |
| `upcoming.invalid_filter` | 400 | A Pendientes `status` or `kind` that does not exist |
| `tip.invalid_key` | 400 | An empty or malformed tip key (over 200 characters or without `:`) |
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
| DELETE | `/api/profile` | — | `204`. Deletes the account (BC-13): everything disappears at once and signing in again starts an empty account; after `AccountDeletion:RetentionDays` (30) a background job deletes its files and clears its personal data. The app signs the user out afterwards |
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
| GET | `/api/catalog/expense-concepts` | `[{ code, name, concepts: [{ id, code, name, requiresDescription }] }]`: the concepts a user can pick, by category in catalog order (KB §7.2); fuel and maintenance are not there (BC-09) |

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

### Manage vehicles (BC-06)

Every route needs a token; a vehicle or photo of another user is a `404`. Only `Active` vehicles exist for now (selling or removing a vehicle is not built).

`VehicleListItem`: `{ id, makeName, lineName, year, plate, municipalityName, type, service, modality, currentKm, status, isInUserName, coverPhotoId, photoIds, assignedPeople }`. `assignedPeople`: `[{ personId, fullName, role }]`, the current assignments, main driver first (BC-08). `figures` (BC-12, D-35): the month's `{ spent, received, result, kmPerUnit, mostUrgent }` — `result` is a `MonthlyResult`, `kmPerUnit` the km per gallon (or m³ / kWh) of the last full tank that has one (`null` without two full tanks), `mostUrgent` the first Vencido or Por vencer `UpcomingItem` of the vehicle (`null` when none).

`VehicleDetail`: the same plus `modalityDetails`, `vehicleClass`, `fuel`, `displacementCc`, `color`, `bodyType`, `capacity`, `axles`, `engineNumber`, `vin`, `serialNumber`, `chassisNumber`, `transitLicenceNumber`, `transitAuthority`, `registrationDate`, `purchaseDate`, `purchasePrice`, `taxAppraisal`, `estimatedValue`, `monthlyLegalCost` and `assignedPeople`. The card owner is never returned. `currentKm` is the last reading (not the highest). `estimatedValue` is informative only (straight line from `rules/depreciation.json`, today 10 % a year) and `null` without purchase price and date. `monthlyLegalCost` (KB §6.3): per document, what the user paid in the last 12 months (a 2-year payment spread over 2 years), else the rule estimate; sum ÷ 12 rounded to thousands; `null` when no document has a known cost ("Sin datos").

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| GET | `/api/vehicles?status=&type=&page=&pageSize=&month=` | — | Paged `VehicleListItem`s, newest first (`status` defaults to `Active`; page size up to 50); `figures` are for `month` (`yyyy-MM`, default the current one) |
| GET | `/api/vehicles/{id}` | — | `VehicleDetail` |
| PATCH | `/api/vehicles/{id}` | `{ purchaseDate, purchasePrice, taxAppraisal }` — a field left out stays as it is | `VehicleDetail`. Any other field → `vehicle.card_field_locked` |
| POST | `/api/vehicles/{id}/modality` | `{ modality, modalityDetails, validFrom }` — `validFrom` optional (today) | `VehicleDetail`; the previous modality stays in the history |

**New card** (card data changes only with a new card, D-34): read it with `POST /api/vehicles/card-readings`, then `POST /api/vehicles/{id}/card` with `{ cardReadingId, plate, vehicleClass, service, brand, line, year, displacementCc, fuel, type?, modality?, modalityDetails?, registrationMunicipalityId?, isInMyName }` → `VehicleDetail`. It is verified like the first card (`vehicle.card_mismatch`, `vehicle.card_unreadable`, `vehicle.owner_mismatch`, `vehicle.id_card_required`, `vehicle.plate_taken`, `vehicle.invalid_year`, `vehicle.type_not_allowed`, `vehicle.in_my_name_required`). What the card shows wins; the rest keeps its value. `type` is needed only when the current one no longer fits the card; `modality` when the current one no longer fits the type and service (it starts today). `isInMyName` is required again.

| Method | Route | Answer |
| --- | --- | --- |
| GET | `/api/vehicles/{id}/documents` | `[{ documentId, uploadedAt, isCurrent }]`, every confirmed card, newest first |
| GET | `/api/vehicles/{id}/documents/{documentId}/front` and `/back` | The picture (`Cache-Control: private, no-store`); `404` when none |

**Photos** (up to 5, one is the cover; encrypted, owner-only):

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/photos` | `multipart/form-data`: `file` (JPG, PNG or WebP, up to 5 MB) | `201 { photoId, isCover }`; the first photo is the cover |
| PUT | `/api/vehicles/{id}/photos/{photoId}/cover` | — | `204` |
| DELETE | `/api/vehicles/{id}/photos/{photoId}` | — | `204`; removing the cover makes the next photo the cover |
| GET | `/api/vehicles/{id}/photos/{photoId}` | — | The picture (`Cache-Control: private, no-store`) |

**Odometer** — readings are only added, never edited:

`OdometerReading`: `{ id, km, readingDate, source, isCorrection, reason }` (`source`: `Initial`, `Manual`…).

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/odometer` | `{ km, readingDate?, isCorrection, reason? }` (`readingDate` defaults to today; `km` 0 – 3 000 000) | `201 OdometerReading`. Lower than the last reading → `odometer.regression`, unless `isCorrection` is `true` with a `reason` (the dashboard was changed): saved and flagged |
| GET | `/api/vehicles/{id}/odometer?page=&pageSize=` | — | Paged `OdometerReading`s, newest first |

### People and assignments (BC-08)

Drivers and helpers of the account. Nobody is deleted: a person is inactivated and the history stays. Every account has "Cliente ocasional" (`isGenericClient: true`), listed first and locked (`person.generic_locked`). Another user's person, vehicle, assignment or document is a `404`.

`PersonInput`: `{ fullName, documentType?, documentNumber?, phone?, role, licenceNumber?, licenceCategories: [{ category, expiryDate? }], note? }` — `documentType`: `CitizenshipCard`, `ForeignerCard`, `Passport`, `TaxId`; `role`: `Driver`, `Helper`. Editing replaces every field.

`PersonDetail`: `{ id, fullName, documentType, documentNumber, phone, role, licenceNumber, licenceCategories: [{ category, expiryDate, status }], licenceStatus, note, status, isGenericClient, assignments: [{ assignmentId, vehicleId, plate, municipalityName, service, makeName, lineName, coverPhotoId, role, validFrom, validTo }], documents: [{ documentId, type, uploadedAt, isCurrent }] }`. `status`: `Active`, `Inactive`. Licence `status` / `licenceStatus` use the values of `Obligation.status` with the user's `alertLeadDays`; `licenceStatus` is the most urgent category (`NoData` without dates).

`PersonListItem`: `{ id, fullName, role, status, isGenericClient, currentVehicles: [{ vehicleId, plate, municipalityName, service, coverPhotoId, role }], licenceStatus, nextLicenceExpiry, currentQuota, quotaBalance }` — `currentQuota`: `{ fixedQuotaId, vehicleId, plate, amount, frequency }` of the oldest incoming quota that has not ended (`null` without one), with today's amount; `quotaBalance`: what the person owes on all their quotas (BC-10).

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/people` | `PersonInput` | `201 PersonDetail` |
| GET | `/api/people?query=&status=&page=&pageSize=` | — | Paged `PersonListItem`s: "Cliente ocasional" first, then by name; `query` searches the name |
| GET | `/api/people/{id}` | — | `PersonDetail` |
| PUT | `/api/people/{id}` | `PersonInput` | `PersonDetail` |
| POST | `/api/people/{id}/inactivate` | — | `PersonDetail`; current assignments and fixed quotas end today (the debt stays) |
| POST | `/api/people/{id}/activate` | — | `PersonDetail` |
| POST | `/api/people/{id}/document` | `multipart/form-data`: `type` (`IdentityCard` or `DrivingLicence`), `front` (required), `back` (optional). Rate limit `ai` | `201 { document: { documentId, type, uploadedAt, isCurrent }, differences: [{ field, typedValue, readValue }], person: PersonDetail }` |
| GET | `/api/people/{id}/documents/{documentId}/front` and `/back` | — | The picture (`Cache-Control: private, no-store`) |

A person's document is applied in one step and never blocks: empty document and licence numbers are filled from it; licence categories and due dates always come from the licence; a field that differs keeps the typed value and is listed in `differences` (`fullName`, `documentNumber`, `licenceNumber`, `licenceCategories`). The new document becomes the current one of its type.

`Assignment`: `{ id, vehicleId, plate, personId, personName, role, validFrom, validTo, warnings: [{ code, detail }] }` — `role`: `MainDriver`, `RelayDriver`, `Helper`; `validTo` `null` = current. Warnings never block and only apply to current drivers: `assignment.licence_category` (the licence has no category for the vehicle's type and service, normativa §15, e.g. B1 in a public buseta) and `assignment.driver_elsewhere` (already the current driver of another vehicle).

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/assignments` | `{ personId, role, validFrom? }` (`validFrom` defaults to today) | `201 Assignment` |
| GET | `/api/vehicles/{id}/assignments` | — | `{ current: [Assignment], history: [Assignment] }`, newest first |
| POST | `/api/assignments/{assignmentId}/end` | `{ validTo? }` (defaults to today) | `Assignment`. Moving someone = end and assign again |

### Fuel logs, expenses and history (BC-09)

Amounts are whole pesos (1 – 999 999 999). A movement's km becomes an odometer reading (`source` `FuelLog` or `Expense`) and cannot be lower than the last reading on or before its date (`odometer.regression`, with `fields.lastKm`). Editing never changes the km, and the date of a movement with km stays (`movement.date_locked`): a wrong km is fixed by deleting the movement and recording it again, or with an odometer correction. Deleting hides the movement (soft delete); its reading stays. Soft warnings (KB §14, limits in `rules/movement-warnings.json`) answer `409 movement.needs_confirmation` with `fields: [{ code, detail }]` and save nothing; the same request with `acceptWarnings: true` saves it ("Guardar de todos modos"). Warning codes: `fuel.price_out_of_range` (price per gallon outside 5 000 – 40 000), `fuel.efficiency_out_of_range` (km per gallon outside the vehicle group's range), `expense.outlier` (more than 10 times the vehicle's average expense, with at least 3 earlier expenses). Gallons only; m³ and kWh have no ranges yet. Another user's vehicle, movement or person is a `404`.

`FuelLog`: `{ id, vehicleId, date, km, amount, quantity, unit, isFullTank, station, personId, personName, kmPerUnit, hasReceipt }` — `unit`: `Gallon`, `CubicMeter`, `KilowattHour`; `kmPerUnit`: km since the previous full tank of the same unit ÷ what was put in since then (partial fills included), only on a full tank with an earlier one; `null` otherwise.

`Expense`: `{ id, vehicleId, conceptId, conceptCode, conceptName, categoryCode, categoryName, amount, date, km, provider, description, personId, personName, isFromDocument, hasReceipt }` — `isFromDocument`: a document payment (BC-07), locked here.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/fuel-logs` | `{ amount, quantity, unit, km, isFullTank?, date?, station?, personId?, acceptWarnings? }` (`isFullTank` defaults to `true`, `date` to today, the person to the current main driver) | `201 FuelLog` |
| PUT | `/api/vehicles/{id}/fuel-logs/{fuelLogId}` | `{ amount, quantity, unit, isFullTank, date?, station?, personId?, acceptWarnings? }` — replaces every field but the km; no `personId` = none | `FuelLog` |
| DELETE | `/api/vehicles/{id}/fuel-logs/{fuelLogId}` | — | `204` |
| POST | `/api/vehicles/{id}/expenses` | `{ conceptId, amount, date?, km?, provider?, description?, personId?, acceptWarnings? }` (`date` defaults to today, the person to the current main driver) | `201 Expense` |
| PUT | `/api/vehicles/{id}/expenses/{expenseId}` | `{ conceptId, amount, date?, provider?, description?, personId?, acceptWarnings? }` — replaces every field but the km | `Expense` |
| DELETE | `/api/vehicles/{id}/expenses/{expenseId}` | — | `204` |
| POST | `/api/vehicles/{id}/fuel-logs/{fuelLogId}/receipt`, `/expenses/{expenseId}/receipt` and `/maintenance/{recordId}/receipt` (BC-11) | `multipart/form-data` with `file` (JPG, PNG, WebP or PDF, up to 5 MB) | `201 { receiptId, contentType }`; a new one replaces the old one |
| GET | `/api/vehicles/{id}/fuel-logs/{fuelLogId}/receipt`, `/expenses/{expenseId}/receipt` and `/maintenance/{recordId}/receipt` | — | The file (`Cache-Control: private, no-store`) |
| GET | `/api/vehicles/{id}/history?type=&page=&pageSize=` | — | `{ items: [{ kind, id, date, amount, fuelLog, expense, income, quotaEntry, maintenance }], page, pageSize, total, months: [{ year, month, spent, received }] }` |

History: newest first (date, then when it was saved), paged in SQL (one `UNION ALL` query); `pageSize` defaults to 20, at most 50. `kind`: `FuelLog` (with `fuelLog`), `Expense` (with `expense`), `Income` (with `income`), `QuotaEntry` (with `quotaEntry`: a quota exception — not paid, partial, not applicable, debt payment or forgiveness) or `Maintenance` (with `maintenance`: a `MaintenanceRecord`, amount = its total). `type`: `All` (default), `Fuel`, `Documents` (expenses of "Documentos e impuestos"), `Maintenance` (maintenance records and expenses of the maintenance category) and `Income` (incomes and the exceptions of incoming quotas). `months` has the totals, with the same filter, of each month on the page ("Entró · Salió", wireframe 06): `spent` adds what outgoing quotas paid and `received` incomes plus what incoming quotas paid — quotas count as paid without any record (BC-10).

### Incomes and fixed quotas (BC-10)

Amounts are whole pesos (1 – 999 999 999). Another user's vehicle, income, quota or person is a `404`.

`Income`: `{ id, vehicleId, type, amount, date, rentedFrom, rentedTo, personId, personName, km, note }` — `type`: `Takings` ("producido"), `TripOrFreight`, `Rental`, `Other`. Without `personId`, `Takings` takes the current main driver; the other types take nobody. A km becomes an odometer reading (same rules as fuel logs). Deleting hides it.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/incomes` | `{ type, amount, date?, rentedFrom?, rentedTo?, personId?, km?, note? }` (`date` defaults to today; rental dates only for `Rental`) | `201 Income` |
| PUT | `/api/vehicles/{id}/incomes/{incomeId}` | `{ type, amount, date?, rentedFrom?, rentedTo?, personId?, note? }` — replaces every field but the km | `Income` |
| DELETE | `/api/vehicles/{id}/incomes/{incomeId}` | — | `204` |

A fixed quota is configured once and every quota is assumed paid; only exceptions are recorded (KB §7.3). `direction`: `Incoming` (a person pays the user: `personId` required) or `Outgoing` (the user pays: `personId` or `counterpartyName`, plus `expenseConceptId`). `frequency`: `Daily` (on `applicableDays`, default Monday – Saturday; flags as `"Monday, Tuesday"`), `Weekly` and `Biweekly` (every 7 or 14 days from `startDate`), `Monthly` (the start day each month, or the month's last day). Each quota is due on the first day of its period. `totalQuotas` (1 – 1 000) ends it after that many counted quotas (a loan). Frequency, days and start cannot change: end the quota and create another.

`FixedQuota`: `{ id, vehicleId, plate, direction, personId, personName, counterpartyName, expenseConceptId, expenseConceptName, startingAmount, currentAmount, frequency, applicableDays, startDate, endDate, totalQuotas, quotasCounted, isComplete, status, balance, owedDates }` — `status`: `Active`, `Paused`, `Ended` (also once `endDate` has passed); `balance`: what is owed today; `owedDates`: the due dates still owed, oldest first.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/fixed-quotas` | `{ direction, personId?, counterpartyName?, expenseConceptId?, amount, frequency, applicableDays?, startDate?, endDate?, totalQuotas? }` (`startDate` defaults to today) | `201 FixedQuota` |
| GET | `/api/vehicles/{id}/fixed-quotas` | — | `[FixedQuota]`, newest first |
| PUT | `/api/fixed-quotas/{quotaId}` | `{ personId?, counterpartyName?, expenseConceptId?, totalQuotas? }` | `FixedQuota` |
| POST | `/api/fixed-quotas/{quotaId}/amount` | `{ amount, date? }` | `FixedQuota`; the new amount applies from `date` (default today), earlier quotas keep theirs |
| POST | `/api/fixed-quotas/{quotaId}/pause` and `/resume` | `{ date? }` | `FixedQuota`; paused quotas are not due |
| POST | `/api/fixed-quotas/{quotaId}/end` | `{ date? }` | `FixedQuota`; the debt stays |
| POST | `/api/fixed-quotas/{quotaId}/entries` | `{ type, date?, toDate?, amount?, note? }` | `201 FixedQuota` |
| GET | `/api/fixed-quotas/{quotaId}/periods?from=&to=` | — | `{ quota: FixedQuota, from, to, periods: [{ dueDate, number, amount, paid, owed, state }], events: [{ id, date, type, amount, note }] }` (default: the last 90 days) |
| GET | `/api/people/{id}/summary?month=yyyy-MM` | — | `{ personId, year, month, deliveredAmount, quotasDue, quotasMet, owesAmount, owedDates, deliveredThisYear, quotas: [FixedQuota] }` (default: this month; D-35) |

Exception `type`: `NotPaid` and `NotApplicable` (`date`, or `date`–`toDate` for every quota due in the range), `PartialPayment` (`amount` above 0 and below the quota), `DebtPayment` (`amount` up to what is owed) and `Forgiveness` (`amount`, or none to forgive the whole balance). Debt payments and forgiveness pay the oldest owed quota first. Period `state`: `Paid`, `PartlyPaid`, `NotPaid`, `NotApplicable`, `Paused`.

The modalities of `GET /api/catalog/vehicle-types` carry `suggestedQuota` (`None`, `DriverDailyOrWeekly`, `MonthlyPerClient`, `OneOffIncomes`, `RentalByDays`) and `suggestsRodamiento` (public service), so the app can propose the usual quota.

### Maintenance (BC-11)

Another user's vehicle or record is a `404`; workshops are private to each account.

`GET /api/catalog/maintenance-types` → `[{ id, code, name, requiresDescription }]` in catalog order (KB §8.1; "Otro" requires a description).

`MaintenanceRecord`: `{ id, vehicleId, date, km, items: [{ maintenanceTypeId, code, name, otherDescription }], totalCost, partsCost, laborCost, durationHours, isCorrective, note, workshopId, workshopName, hasReceipt }`. Amounts are whole pesos (total 1 – 999 999 999; parts and labour 0 – 999 999 999). A typed km becomes an odometer reading (`source` `Maintenance`, no regression); without km the last known km on that date is used. A typed `workshopName` finds the account's workshop with the same normalized name ("Taller Pérez" = "taller perez") or creates it. Editing replaces every field and the items but not the km or the date (`movement.date_locked`). Deleting hides the record; its reading stays.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| POST | `/api/vehicles/{id}/maintenance` | `{ items: [{ maintenanceTypeId, otherDescription? }], totalCost, km?, date?, workshopName?, partsCost?, laborCost?, durationHours?, isCorrective?, note? }` (1 – 10 items, `date` defaults to today) | `201 MaintenanceRecord` |
| PUT | `/api/vehicles/{id}/maintenance/{recordId}` | the same without `km` | `MaintenanceRecord` |
| DELETE | `/api/vehicles/{id}/maintenance/{recordId}` | — | `204` |
| GET | `/api/workshops?query=` | — | Up to 10 `{ id, name, city }` of the account whose name contains the text (accents and capitals ignored) |
| GET | `/api/vehicles/{id}/maintenance-plan` | — | `MaintenancePlan` |
| PUT | `/api/vehicles/{id}/maintenance-plan/{maintenanceTypeId}` | `{ intervalKm?, intervalMonths?, isActive?, lastDoneDate?, lastDoneKm? }` — replaces every field; `isActive` defaults to `true` and then needs an interval | `MaintenancePlan` |
| GET | `/api/vehicles/{id}/workshop-comparisons` | — | `[{ maintenanceTypeId, code, name, expensiveWorkshopId, expensiveWorkshopName, expensivePrice, cheapWorkshopId, cheapWorkshopName, cheapPrice, difference }]` |

`MaintenancePlan`: `{ vehicleId, note, currentKm, kmPerDay, items: [{ maintenanceTypeId, code, name, intervalKm, intervalMonths, isActive, isCustomized, lastDate, lastKm, lastSource, dueKm, remainingKm, dueDate, estimatedDate, nextDate, status }] }`. The plan is computed on read from the reference intervals of the vehicle's group in `rules/maintenance.json` (not official: `note` says to check the manual; public service adds `general_check` with no interval), with the user's changes on top (`isCustomized`). The last one done is the latest record of that type (`lastSource` `Record`), else the date and km the user entered (`Entered`), else none: it is counted from today and the current km. `dueKm` = last km + interval; `dueDate` = last date + months; `kmPerDay` = km between the first and the last reading of the last 90 days ÷ the days between them (at least 2 readings 14 days apart, otherwise `null`); `estimatedDate` = today + km left ÷ km per day (rounded down); `nextDate` = the earlier of `dueDate` and `estimatedDate`. `status` uses the values of `Obligation.status`: `Overdue` (no km left or `dueDate` passed), `DueSoon` (`nextDate` within the user's `alertLeadDays`, or `Upcoming:SoonKm` km or less left — 500 today, BC-12), `UpToDate`, `NoData` (nothing known about the last one, no interval, or removed). Items come active first, most urgent first.

Workshop comparison: per maintenance type, only records with that single type and a workshop (a total cannot be split per type); the latest price at each workshop; shown when two or more workshops differ by at least 15 % of the cheaper price (`comparisonMinDifference` in `rules/maintenance.json`). The app writes the message: "El último cambio de aceite en {expensiveWorkshopName} te salió {difference} más caro que en {cheapWorkshopName}".

### Legal documents (BC-07)

What applies comes from the rules in `WebApi/rules/` by the vehicle's type, service, current modality and city of registration (KB §6.2). Every route needs a token; another user's vehicle is a `404`.

`Obligation`: `{ type, status, nextDueDate, lastPaidOn, lastPaidAmount, estimatedAnnualAmount, periodMonths, isPayable, ruleId, source, sourceUrl, help }`.

- `type`: `Soat`, `TechnicalInspection`, `VehicleTax`, `CirculationTax`, `TrafficLights`, `LiabilityPolicies`, `OperationCard`, `PreventiveReview`, `UsefulLife`.
- `status`: `Overdue` (Vencido), `DueSoon` (Por vencer: due within the user's `alertLeadDays`), `UpToDate` (Al día), `NoData` (no due date known yet).
- `nextDueDate`: the last payment's, else the first one the rule gives (RTM from the registration date, useful life = 31 Dec of model year + years); `null` until the user records a payment.
- `estimatedAnnualAmount` `null` = "Sin datos" (today no amount is verified). `periodMonths` `null` = the payment needs `validUntil`. `isPayable` `false` for documents that are only a date.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| GET | `/api/vehicles/{id}/obligations` | — | `[Obligation]` in a fixed order |
| POST | `/api/vehicles/{id}/obligations/{type}/payment` | `{ amount, paidOn, validUntil? }` | `201 Obligation`. Creates the expense (concept of KB §7.2, with the rule id); next due = `validUntil` or `paidOn` + `periodMonths` |
| GET | `/api/vehicles/{id}/restrictions/today` | — | `{ date, hasRule, isRestricted }`. No pico y placa rule is verified yet, so today always `hasRule: false`: show nothing |
| GET | `/api/help/obligations` | — | `[{ ruleId, type, jurisdictionLevel, jurisdictionName, appliesTo, help, source, sourceUrl }]`: every rule in force (`jurisdictionLevel`: `National`, `Department`, `Municipality`) |

### Dashboard, vehicle figures, Pendientes and tips (BC-12)

Computed on read for the acting user's active vehicles; one endpoint per group of cards (D-35). Months are calendar months in Bogotá; `month` is `yyyy-MM` (default the current one). Money of a month: received = incomes + what the incoming fixed quotas paid; spent = fuel logs + expenses + maintenance + what the outgoing fixed quotas paid (assumed paid unless an exception says otherwise, BC-10).

`MonthlyResult`: `{ kind, leftOver, amount }` — `kind` `Profit` / `Loss` for business use, `NetCost` for personal use with income, `None` for personal use without income, also when there is spending (show only what was spent); `leftOver` = received − spent.

`UpcomingItem`: `{ kind, status, dueDate, remainingKm, vehicleId, plate, municipalityName, service, obligationType, maintenanceTypeId, maintenanceName, personId, personName, licenceCategory, fixedQuotaId, quotaDirection, counterpartyName, amount }`. `kind`: `Obligation` (a document), `UsefulLife`, `Maintenance` (date and/or km left), `Licence` (a driver licence category, no vehicle: `vehicleId`, `plate`, `municipalityName` and `service` are `null`), `Quota` (a fixed quota with debt: `amount` owed, `dueDate` the oldest owed date, always `Overdue`). `status` uses `Obligation.status`; items without data are left out. Order: `Overdue`, `DueSoon`, `UpToDate`; then date (none last), then km left.

| Method | Route | Body | Answer |
| --- | --- | --- | --- |
| GET | `/api/dashboard/summary?month=` | — | `{ year, month, received, spent, leftOver, result, owedToYou, mainDebtor, youOwe, previous, vehicles, byCategory }`. `owedToYou` / `youOwe`: balances of the incoming / outgoing quotas; `mainDebtor` `{ personId, personName, amount }` or `null`. `previous` `{ received, spent, leftOver, receivedDifference, spentDifference, leftOverDifference }` only when that month is complete (every vehicle was already in the app when it started), else `null`; differences in pesos. `vehicles`: `[{ vehicleId, plate, municipalityName, service, makeName, lineName, coverPhotoId, use, received, spent, leftOver, result }]` most left over first (`use` `Personal` / `Business`). `byCategory`: `[{ code, name, amount }]` largest first |
| GET | `/api/dashboard/trend?months=6&vehicleId=` | — | `[{ year, month, received, spent }]`, oldest first, ending with the current month (`months` 1 – 24) |
| GET | `/api/dashboard/quota-week` | — | `{ weekStart, weekEnd, quotas: [{ fixedQuotaId, personId, personName, vehicleId, plate, amount, days: [{ date, state }], paidThisWeek, owedThisWeek }] }` for the incoming daily quotas, Monday – Sunday. `state`: `Paid`, `PartlyPaid`, `NotPaid`, `NotCharged`, `Paused`, `ToCome`, `NoQuota` |
| GET | `/api/dashboard/forecast` | — | "Lo que te toca pagar": `{ from, to, total, hasUnknownAmounts, items: [{ kind, date, amount, vehicleId, plate, obligationType, fixedQuotaId, counterpartyName }] }` up to today + `Dashboard:ForecastDays` (30): payable documents due by then (overdue too) with the last paid amount or the rule estimate (`null` unknown), and the due dates of the active outgoing quotas |
| GET | `/api/vehicles/{id}/summary?month=` | — | `{ vehicleId, year, month, received, spent, leftOver, result, previous, kmPerUnit, monthKm, costPerKm, ownershipMonthlyCost, usageMonthlyCost, byCategory, upcoming }`. `monthKm` from the readings (`null` without any in the month); `ownershipMonthlyCost` = legal monthly cost + voluntary insurance and loan or leasing of the last 12 months ÷ 12; `usageMonthlyCost` = average of fuel, maintenance, operation and other over the last 3 complete months that have any (fines in neither); `upcoming`: the vehicle's Vencido and Por vencer items |
| GET | `/api/upcoming?status=&kind=&vehicleId=` | — | `{ items, byStatus: { overdue, dueSoon, upToDate }, byKind: { obligation, maintenance, licence, usefulLife, quota }, badge }`. `status`: comma list of `overdue`, `soon`, `ok` (default `overdue,soon`, D-32); `kind`: comma list of the kinds (default all); `vehicleId` keeps that vehicle's items (licences drop out). `byStatus` counts with the kind and vehicle filters, `byKind` with the status and vehicle filters; `badge` = Vencido + Por vencer of everything (the menu badge) |
| GET | `/api/tips` | — | `{ tip }` — one tip or `null`: `{ key, kind, vehicleId, plate, lineName, dueDate, personName, amount }`. `kind` in this order: `QuotaOverdue` (someone owes the user), `SoatSoon` (SOAT Vencido or Por vencer), `SecondFullTank` (one full tank: a second gives its km per gallon), `NotInUserName`. The app writes the text |
| POST | `/api/tips/{key}/dismiss` | — | `204`. That key never comes back (it names the situation, e.g. `soat-soon:{vehicleId}:{dueDate}`, so next year's SOAT is a new tip); closing twice is fine |
