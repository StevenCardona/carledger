# BC-04 — Auth & profile

| Field | Value |
| --- | --- |
| Status | Done |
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

- [x] 1. Clerk JWT validation + current user + user creation + "Cliente ocasional"
- [x] 2. Security skeleton
- [x] 3. Profile and consent use cases + endpoints
- [x] 4. `FileStorage` + document upload pattern
- [x] 5. ID card upload, reading, confirmation, history, download
- [x] 6. Tests (foreign user → 404, no token → 401, invalid file → 400, encrypted on disk) + api-reference

## Acceptance criteria

- [x] AC1 — Without token → 401; with a token from another Clerk instance → 401; with a valid test-user token → 200 (script in `backend/scripts/`)
- [x] AC2 — First call creates the user and "Cliente ocasional" exactly once (two parallel calls → one user)
- [x] AC3 — Uploading a real cédula returns name and number read; the stored file is not a readable image on disk; the number column is encrypted
- [x] AC4 — A second cédula upload keeps the first in history
- [x] AC5 — A `.exe` renamed to `.jpg` → 400 `document.invalid_file`
- [x] AC6 — `PUT /api/profile` with `alertLeadDays: 7` → 400 `profile.invalid_alert_lead_days`; with 20 → saved and returned by `GET`; a new user gets 15
- [x] AC7 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- Serialize local AI reads: two simultaneous readings with LM-Kit on a 4 GB GPU can run out of memory. Decide with the GPU lock / queue when the capture screens exist (FE) or in BC-13.
- `Cors`, HSTS behaviour behind the real proxy and the final rate limits are completed in BC-13.
- The first cédula read after the API starts loads the local model (a few seconds); consider loading it at startup in production.

## Close-out

Done 2026-12-20. Evidence: `node backend/scripts/check-auth.mjs` against the running API and the Clerk development instance (instance `polite-clam-5244`): 23 checks passed.

- **AC1** — no token, a garbage token and a token signed by another key (same issuer) → 401; a Clerk test-user token → 200. `/health` stays anonymous.
- **AC2** — a brand-new Clerk user firing 5 parallel first requests: all 200, one `users` row and one "Cliente ocasional" (checked in Neon). The race is settled by the unique index on `clerk_user_id`; the loser re-reads the winner.
- **AC3** — a real cédula PDF returned number and names. On disk the file starts with the version byte, not `%PDF-`; `users.identity_document_number` is 52 characters of cipher text and `documents.read_fields_json` has no readable `documentNumber`.
- **AC4** — two confirmed cédulas: history of 2, the newest current.
- **AC5** — an `.exe` renamed `.jpg` → 400 `document.invalid_file`.
- **AC6** — `alertLeadDays: 7` → 400 `profile.invalid_alert_lead_days`; 20 saved and returned by `GET`; a new user gets 15.
- **AC7** — `dotnet build` 0 warnings, `dotnet test` 58 passed, vulnerable-package list clean, `api-reference.md` updated.

Decisions made here:
- **Confirmation step:** the upload only stores a reading (`Document.ConfirmedAt` is null, not current, not in the history); `PUT` confirms. This needed a column (`confirmed_at`, migration `AddDocumentConfirmedAt`). BC-05 and BC-11 reuse the same flow.
- `Infrastructure` now references `Database` only to use `DataProtector` for file encryption (diagram updated in AGENTS.md and architecture.md).
- The resolved user id reaches controllers through `CurrentUserMiddleware` (own scope) and `ApiController.CurrentUserId`.
- Body limits are Kestrel's 1 MB plus `[RequestSizeLimit]` on the upload action, instead of a separate `RequestBodyLimits` class.
- `Microsoft.Bcl.Cryptography` pinned to 10.0.16 (CVE in the version brought by JwtBearer).
- Neon, Clerk and the MCP servers had intermittent DNS failures on this machine (`Host desconocido` / `ENOTFOUND`); repeating the call fixes it.
