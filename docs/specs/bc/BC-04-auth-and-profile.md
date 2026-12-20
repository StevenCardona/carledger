# BC-04 — Auth & profile

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-04-auth-and-profile` |
| Depends on | BC-02, BC-03 |

## Goal

Every API call needs a valid Clerk token; the user exists in our database on the first call; onboarding saves name, alert lead days and consent (no city: the city of registration belongs to each vehicle, D-28); the user uploads their cédula once and it is read by AI and stored encrypted.

## Scope

**In:**

- `Shared/Auth/ClerkAuth.cs` (JWKS, issuer, lifetime, `azp`), fallback policy, `CurrentUserId` in `ApiController`; first call creates the `User` and the fixed person "Cliente ocasional" (KB §9).
- `Shared/Security/ApiSecurity.cs` skeleton: exception handler, status pages, headers, body limits, rate limiter with `ai` and `uploads` policies (completed in BC-13).
- `GET /api/profile` (name, email, alert lead days, consent, whether the cédula is uploaded), `PUT /api/profile` (name, `alertLeadDays` ∈ 5, 10, 15, 20 — D-31), `POST /api/profile/consent` (version + date). Onboarding is complete when name and consent exist.
- `FileStorage` (local `data/`, encrypted files, random names, magic-byte check, images and 1–2 page PDFs) and the document upload pattern reused by BC-05 and BC-11.
- `POST /api/profile/id-card` (front + back) → `ReadIdentityCard` → returns read fields; `PUT` confirms; history kept (KB §5.5). `GET /api/profile/id-card` (data) and an authenticated file download.
- `api-reference.md` for these endpoints and error codes.

**Out:** vehicle and people documents (BC-05, BC-11), account deletion (BC-13).

## Decisions

- Consent text version lives in `appsettings.json` (`Profile:ConsentVersion`); the text itself in `web/messages/es.json`.
- Alert lead days only mark "Por vencer" (BC-07, BC-08, BC-12); nothing is sent by email or any channel (D-31).

## Tasks

- [ ] 1. Clerk JWT validation + current user + user creation + "Cliente ocasional"
- [ ] 2. Security skeleton
- [ ] 3. Profile and consent use cases + endpoints
- [ ] 4. `FileStorage` + document upload pattern
- [ ] 5. ID card upload, reading, confirmation, history, download
- [ ] 6. Tests (foreign user → 404, no token → 401, invalid file → 400, encrypted on disk) + api-reference

## Acceptance criteria

- [ ] AC1 — Without token → 401; with a token from another Clerk instance → 401; with a valid test-user token → 200 (script in `backend/scripts/`)
- [ ] AC2 — First call creates the user and "Cliente ocasional" exactly once (two parallel calls → one user)
- [ ] AC3 — Uploading a real cédula returns name and number read; the stored file is not a readable image on disk; the number column is encrypted
- [ ] AC4 — A second cédula upload keeps the first in history
- [ ] AC5 — A `.exe` renamed to `.jpg` → 400 `document.invalid_file`
- [ ] AC6 — `PUT /api/profile` with `alertLeadDays: 7` → 400 `profile.invalid_alert_lead_days`; with 20 → saved and returned by `GET`; a new user gets 15
- [ ] AC7 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

## Close-out
