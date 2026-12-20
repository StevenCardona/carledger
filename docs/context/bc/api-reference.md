# CarLedger — API reference (for the frontend)

The contract between `backend/` and `web/`. The frontend never calls an endpoint or reads a field that is not here. Each BC spec adds its endpoints when it is done; every route, field and error code here must exist in the code and nothing else.

**Status:** `/health` (BC-01) and the profile endpoints (BC-04).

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
