# Frontend — Workflow

Frontend specifics. General process lives in [`AGENTS.md`](../../../AGENTS.md).

---

## Before any change

Read [`overview.md`](overview.md) → [`architecture.md`](architecture.md) → [`../bc/api-reference.md`](../bc/api-reference.md) → [`../../design/DESIGN.md`](../../design/DESIGN.md) → the FE-00 wireframe of the screen → the active spec.

## Running it

```bash
cd web
cp .env.example .env.local   # Clerk keys of the same instance as the API (root .env: Clerk__PublishableKey, Clerk__SecretKey)
npm install
npm run dev     # http://localhost:3001 — rewrites /api to http://localhost:5346 (API must be running)
                # a phone on the same Wi-Fi opens http://<PC IP>:3001 (allowedDevOrigins in next.config.ts)
```

## Adding a screen or API call

Full rules: [`../coding-guidelines.md`](../coding-guidelines.md) §7–§8.

1. Endpoint function in `modules/<module>/apis/` (only fields from `api-reference.md`).
2. React Query hook in `modules/<module>/hooks/` (one per file, keys in `<module>QueryKeys.ts`); mutations invalidate related keys.
3. Types in `models/`, zod schemas in `schemas/`, option lists in `constants/`.
4. Dumb components in `components/` (a folder only for a composite component); smart screen in `screens/`.
5. Route file in `src/app/…/page.tsx` that only renders the screen.
6. Strings in `messages/es.json`, following the KB tone and glossary.
7. Tests for pure logic in `modules/<module>/tests/`.

## UI checklist (every spec)

- [ ] Matches the FE-00 wireframe, including loading, empty and error states
- [ ] Tokens only, no hex; text ≥ 16 px; touch targets ≥ 44 px; contrast ≥ 4.5:1
- [ ] Max 3 required fields per capture form; defaults filled
- [ ] Money and dates through the shared formatters; vehicles shown as name + plate
- [ ] Glossary words only (KB §14); no raw internal values
- [ ] Estimates labelled "Estimado"
- [ ] Toasts for save success and errors
- [ ] Works at mobile width (360 px) and desktop
- [ ] Checked in the browser against the running API
