# FE-01 — Frontend foundation

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/fe-01-frontend-foundation` |
| Depends on | FE-00, BC-04 |

## Goal

`web/` exists with the layout of `coding-guidelines.md` §7 (`src/app` routes only, `src/modules`, `src/shared`, `src/providers`, `src/lib`); a user signs in with Clerk in Spanish and lands in the app shell (sidebar on desktop, bottom bar on mobile) talking to the real API through one HTTP client.

## Scope

**In:**

- Next.js (App Router) + TypeScript strict, Tailwind v4 + shadcn themed with DESIGN tokens, lucide, oxlint, Prettier, Vitest; port 3001; rewrites `/api` and `/health` to 5346.
- Clerk (`@clerk/nextjs`) with the Spanish localization and appearance ported from the legacy (below); `proxy.ts` runs `clerkMiddleware()` and the `(app)` layout calls `auth.protect()`, so everything but sign-in/up needs a session.
- `shared/api/httpClient.ts` (axios, Bearer token from Clerk, every error → `ApiError` with `code`; 401 → sign out), React Query provider, sonner toasts.
- Copy in `messages/es.json` read with next-intl (one locale, keys type-checked); Vitest test that every key used exists.
- Shared: `formatCop`, `formatDate`, labels, `limits.ts`, `HelpTip` (ⓘ with a plain-Spanish explanation that opens on hover, keyboard focus and tap, 44 px touch area; KB §16.1, DESIGN §6.9), `PageHeader` (title + subtitle, the same on every list page), empty-state component, page states (loading, error). "⋯" menus use the shadcn dropdown.
- App shell with the menu of KB §16 (Inicio, Mis vehículos, Pendientes, Conductores, Ayuda; footer with the user's avatar and name linking to Perfil, and Cerrar sesión), the wordmark on a plate that hugs it (`docs/design/assets/logo-wordmark.png`), and placeholder pages.
- Port from the legacy `web-ui/`, removed in `chore/legacy-cleanup` (D-25) and read from git history (`git show 6d64548:<path>`), adapted to `coding-guidelines.md`:
  - `web-ui/lib/clerk/localization.ts` and `appearance.ts` (rewrite the copy: it mentions fleets, out of scope)
  - `web-ui/shared/lib/format-cop.ts` and `format-es-co.ts` → `formatCop`, `formatDate`, `formatKm`
  - `web-ui/shared/components/searchable-select.tsx` as the idea for make/model/city pickers
  - Tokens: from `docs/design/DESIGN.md` (`web-ui/app/globals.css` matches it, as a reference)

**Out:** screens with data (FE-02 on).

## Decisions

- Types are hand-written in each module's `models/` (PrepWise). Generating types from OpenAPI is a follow-up if drift appears.
- Copy: **next-intl with a single locale (`es`)**, as PrepWise: keys are type-checked against `messages/es.json`, no locale in the URL (2026-12-20).
- Route protection: Clerk deprecated `createRouteMatcher()` in the middleware and asks to protect each resource. `proxy.ts` (the Next.js 16 name for middleware) only runs `clerkMiddleware()`; `src/app/(app)/layout.tsx` calls `auth.protect()` (2026-12-20).
- The "+" quick-add button of the mobile bottom bar opens the capture dialogs of FE-07; until then the bar shows the other four slots.

## Tasks

- [x] 1. Scaffold with the folder layout of `coding-guidelines.md` §7, tooling (lint rules that forbid nested ternaries and barrel files where oxlint allows), tokens, shadcn
- [x] 2. Clerk + middleware + shell
- [x] 3. httpClient + React Query + toasts
- [x] 4. Copy helper + messages + key test
- [x] 5. Shared formatters and components
- [x] 6. Port the legacy pieces listed in Scope

## Acceptance criteria

- [ ] AC1 — `npm run build`, `npm run lint` (0 warnings), `npm test` green; `npm audit` no high/critical
- [ ] AC2 — Sign in with Clerk in Spanish → shell; `GET /api/profile` returns 200 through the rewrite (browser network tab)
- [ ] AC3 — At 360 px the bottom bar shows; at desktop the sidebar

## Follow-ups

## Close-out
