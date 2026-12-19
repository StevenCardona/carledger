# BC-13 — Security baseline, account deletion & docs

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-13-security-baseline-and-docs` |
| Depends on | BC-12 |

## Goal

Every protection of `security.md` is in place and tested, the user can delete their account, and `api-reference.md` matches the code exactly, so the frontend can rely on it.

## Scope

**In:**

- Complete `ApiSecurity`: rate limits `ai`, `uploads`, `writes`; headers; body limits per route; HSTS/HTTPS outside Development.
- `Security/SecurityTests.cs`: no token → 401 on every route (reflection over controllers), foreign id → 404 per context, headers present, 413 over limit, 429 with `Retry-After`, invalid files rejected, logs contain no document numbers.
- `DELETE /api/profile` → soft delete now; anonymisation and file deletion after the period `[30 days to agree]` by a hosted background job (first background job of the app).
- Review against `security.md` and OWASP LLM items (prompt injection via images: output only through schema; user confirms).
- `api-reference.md` review endpoint by endpoint; architecture, overview and README re-read; simplifications found.
- `dotnet list package --vulnerable` clean.

## Tasks

- [ ] 1. Complete security wiring
- [ ] 2. Security tests
- [ ] 3. Account deletion + anonymisation job
- [ ] 4. Docs review and simplifications

## Acceptance criteria

- [ ] AC1 — Security tests green (list in close-out)
- [ ] AC2 — Deleting an account hides all data at once; after the period the files are gone and personal columns anonymised (test with a short period)
- [ ] AC3 — Every route in Swagger appears in `api-reference.md` and vice versa (script)
- [ ] AC4 — No vulnerable packages; build 0 warnings

## Follow-ups

## Close-out
