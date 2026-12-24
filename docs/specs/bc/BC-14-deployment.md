# BC-14 — Deployment

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/bc-14-deployment` |
| Depends on | BC-13, FE-10 |

## Goal

CarLedger runs in production: API, web, database, identity, file storage and AI, with secrets out of the repo and a way to update legal rules and deploy again.

## Scope

**In:**

- Hosting for the API and the web `[provider to decide with the user, as in rag-portal / PrepWise]`.
- Neon: delete the old legacy `production` branch and promote `dev` to production (D-23), then migrations on deploy; later work uses new branches off production.
- Clerk production instance (domain, Spanish localization, allowed origins).
- Private object storage for documents; encryption key in the provider's secret store.
- AI provider for production from BC-02 (cloud likely; LM-Kit needs a GPU).
- Health check and logs in the host; backups (Neon point-in-time).
- `docs/context/bc/deployment.md`: how to deploy, how to roll back, how to publish a legal rules update.
- CI if a remote repository exists (build, test, lint, audit).

## Tasks

Decisions so far (user, 2026-12-24):

- **Not publishing yet.** Hosting, Clerk production instance, storage and the Neon branch swap wait until the user decides to publish.
- **AI:** the three providers (LM-Kit, OpenAI, Anthropic) must keep working; no API key is configured for now.
- **Domain:** none yet; Clerk production waits for it.
- **Repository:** private GitHub repository with CI.

- [x] CI workflow (`.github/workflows/ci.yml`): backend build (warnings as errors), tests and vulnerable packages; web lint, tests, build and `npm audit --audit-level=high`. No secret needed (in-memory database in tests, placeholder Clerk keys for the build).
- [ ] Push `main` and `dev` to the private repository (the user creates it; `gh` is not installed) and check the first CI run.
- [ ] The rest of the scope, when the user decides to publish.

## Acceptance criteria

- [ ] AC1 — A new user signs up in production, registers a vehicle with a real card and sees its documents
- [ ] AC2 — A legal rule change goes to production by the documented steps, without a migration
- [ ] AC3 — No secret in the repo or in logs; restore from a backup tested once

## Follow-ups

## Close-out
