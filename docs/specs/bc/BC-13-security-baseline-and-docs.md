# BC-13 — Security baseline, account deletion & docs

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-13-security-baseline-and-docs` |
| Depends on | BC-12 |

## Goal

Every protection of `security.md` is in place and tested, the user can delete their account, and `api-reference.md` matches the code exactly, so the frontend can rely on it.

## Scope

**In:**

- Complete `ApiSecurity`: rate limits `ai`, `uploads`, `writes`; headers; body limits per route; HSTS/HTTPS outside Development.
- `Security/SecurityTests.cs`: no token → 401 on every route (reflection over controllers), foreign id → 404 per context, headers present, 413 over limit, 429 with `Retry-After`, invalid files rejected, logs contain no document numbers.
- `DELETE /api/profile` → soft delete now; anonymisation and file deletion after the period 30 days (`AccountDeletion:RetentionDays`) by a hosted background job (first background job of the app).
- Review against `security.md` and OWASP LLM items (prompt injection via images: output only through schema; user confirms).
- `api-reference.md` review endpoint by endpoint; architecture, overview and README re-read; simplifications found.
- `dotnet list package --vulnerable` clean.

## Tasks

- [x] 1. Complete security wiring
- [x] 2. Security tests
- [x] 3. Account deletion + anonymisation job
- [x] 4. Docs review and simplifications

## Acceptance criteria

- [x] AC1 — Security tests green (list in close-out)
- [x] AC2 — Deleting an account hides all data at once; after the period the files are gone and personal columns anonymised (test with a short period)
- [x] AC3 — Every route in Swagger appears in `api-reference.md` and vice versa (script)
- [x] AC4 — No vulnerable packages; build 0 warnings

## Follow-ups

- Delete the user in Clerk too when the account is deleted (today the app signs the user out; signing in again starts an empty account).
- Free text in movements (provider, description, notes, counterparty) is not anonymised; decide whether it should be.
- Header and limiter unit tests need an in-process host (`Microsoft.AspNetCore.Mvc.Testing`, a new package): today they are checked against the running API.

## Close-out

Done on 2026-12-22. Decided without asking, as the user requested on 2026-12-22: retention 30 days, job every 6 hours, a second sign-in after deletion starts a new empty account.

- **Built:** global `writes` limiter (120 POST/PUT/DELETE a minute per user) and the `uploads` policy on vehicle photos and receipts; refused requests keep their status (body over 1 MB → 413, before it was a 500); Swagger works again (file parameters without `[FromForm]`, it failed since BC-04); `DELETE /api/profile` and `AccountAnonymizerJob` (the first background job) with `AnonymizeDeletedAccountsUseCase`; `QueryIncludingDeleted` on the read repository, only for that job.
- **AC1:** `SecurityTests` (every controller inherits `ApiController`, none allows anonymous access, no log message names a document number, plate, phone, image, file key or API key) and `check-security.mjs` against the running API, 8/8: 88 routes answer 401 without a token, only `/health` is open, headers (nosniff, DENY, no-referrer, CSP, no `Server`), 413 over 1 MB, 429 `request.rate_limited` with `Retry-After` on the 11th card reading in a minute. Foreign ids → 404 are covered per context by the use-case tests of BC-04 to BC-12. Invalid files: `UploadedFileCheckerTests` and the check scripts of BC-06 and BC-09. OWASP LLM: the AI output only enters through typed JSON schemas and the user confirms every reading (BC-04/05/08), so text in an image cannot act.
- **AC2:** `AccountDeletionTests`: deletion hides the account at once and a new sign-in gets a new empty account; with a 0-day period the job deletes the file, removes the document and clears the user, person and vehicle personal columns; with 30 days it does nothing; a second run does nothing. Against the running API: `DELETE /api/profile` → 204 and the next call sees an empty account.
- **AC3:** `check-security.mjs`: the 88 Swagger routes and the routes in `api-reference.md` are the same (`/health` is not a controller route).
- **AC4:** `dotnet build` 0 warnings, 286 tests green, no vulnerable packages.
