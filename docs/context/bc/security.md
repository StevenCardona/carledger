# BC — Security

Same baseline as PrepWise and rag-portal (OWASP Top 10 + OWASP LLM Top 10), with Clerk instead of cookie auth. Never weaken a protection listed here without the user's OK. Tests: `CarLedger.Tests/Security/SecurityTests.cs` plus the "another user's id → 404" test of every use case.

## Where it lives (from BC-01 / BC-04)

| File | What |
| --- | --- |
| `WebApi/Shared/Security/ApiSecurity.cs` | Everything wired in one place, in pipeline order: exception handler, status pages, HSTS + HTTPS (outside Development), headers, CORS, authentication, authorization, rate limiter. Kestrel: 1 MB body by default, no `Server` header |
| `WebApi/Shared/Security/SecurityHeaders.cs` | `nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, CSP `default-src 'none'; frame-ancestors 'none'` (not on `/swagger`) |
| Body limits | Kestrel: 1 MB for every request; an upload action raises its own limit with `[RequestSizeLimit]` (the ID card: 12 MB for two pictures). Each file is checked again by size and content in `DocumentFilePreparer` |
| `WebApi/Shared/Security/RateLimiting.cs` | Policies below; 429 ProblemDetails `request.rate_limited` with `Retry-After` |
| `WebApi/Shared/Auth/ClerkAuth.cs` | `JwtBearer` against Clerk's JWKS: issuer, lifetime and `azp` (authorized parties) checked; fallback policy (authenticated by default); 401/403 without redirects; current user id resolved from `sub` |

CORS: closed by default; the Next.js rewrites keep one origin.

## Map

| OWASP | Risk | Protection |
| --- | --- | --- |
| A01 | Seeing or changing what you should not | Authenticated by default; every query filtered by the account's user id; foreign id → 404; people, workshops and files belong to the account |
| A02 | Token or data over plain HTTP; sensitive data readable at rest | HTTPS + HSTS outside Development; document files and sensitive columns (document numbers, owner names, birth dates) encrypted by the app with AES-GCM; key only in `.env` / secret store, never in the database ; no key rotation in v1, each value carries a version byte (D-37); back the key up |
| A03 | Injection | EF Core parameters only; never string SQL |
| A04 | Abuse of the API and the AI | Rate limits, body limits, image count and size limits, field length limits |
| A05 | Misconfiguration | Security headers, no `Server` header, no error details, CORS closed |
| A06 | Vulnerable packages | Warnings as errors; `dotnet list package --vulnerable` and `npm audit` in the Definition of Done |
| A07 | Account takeover | Delegated to Clerk (passwords, verification, recovery, optional MFA); API accepts only valid Clerk tokens for this instance |
| A08 | Untrusted uploads | Images checked by content (magic bytes), not by extension; stored outside the web root with random names; served only through an authenticated endpoint |
| A09 | Attacks leave no trace / logs leak | Security events logged; never log card images, document numbers, phone numbers or keys |
| A10 | SSRF | Outgoing calls only to Clerk JWKS and the configured AI provider; no URL inputs |
| LLM01 | Prompt injection through an image | Image content treated as data; output only through the JSON schema; the user confirms every field |
| LLM05 | Unsafe output | AI output validated against a schema and field formats (plate, year, VIN length); the frontend renders text, never HTML |
| LLM10 | Unbounded consumption | Max output tokens, request timeout, JSON retries ≤ 2, `ai` rate limit |

## Rate limits (`RateLimits` in appsettings)

| Policy | Key | Default |
| --- | --- | --- |
| `ai` (read registration card, ID card or driving licence) | user | 10 / 60 s |
| `uploads` (vehicle photos and receipts) | user | 30 / 60 s |
| `writes` (any POST/PUT/DELETE, global limiter on top of the route policy) | user | 120 / 60 s |

Checked against the running API by `backend/scripts/check-security.mjs`: 401 without a token on every Swagger route, headers, 413, 429 with `Retry-After`, account deletion, and `api-reference.md` = Swagger.

## Secrets

`ConnectionStrings__Database`, `Ai__ApiKey`, the data-encryption key and Clerk secrets only in `.env` (gitignored) or environment variables.

## Personal data (Ley 1581)

The account stores the user's ID card and third-party data (drivers' ID cards or licences, owners named on registration cards). Document images, document numbers and phones are shown only to the account owner and never logged. Documents and sensitive columns are encrypted by the app; document history is kept while the account exists and deleted when the account is anonymised. Deleting the account (`DELETE /api/profile`) soft-deletes the user and frees its Clerk id at once, so everything disappears; `AccountAnonymizerJob` (every `AccountDeletion:CheckIntervalHours`) then, after `AccountDeletion:RetentionDays` (30), deletes its documents, receipts and vehicle photos and clears the personal columns of the user, their people and their vehicles. Free text the user typed in movements (provider, notes) is kept. With a cloud AI provider the image leaves the server at reading time. The capture screens show no notice about it (user decision, 2026-12-20, with LM-Kit running locally); review this before switching to a cloud provider.
