# Frontend — Architecture

How the Next.js client is built. Same module pattern as PrepWise. Contract: [`../bc/api-reference.md`](../bc/api-reference.md). Tokens: [`../../design/DESIGN.md`](../../design/DESIGN.md).

---

## Stack

| Layer | Choice | Role |
| --- | --- | --- |
| App | Next.js (App Router) + TypeScript strict | Routes and layouts; screens are client components |
| UI | Tailwind CSS v4 + shadcn/ui (Radix) + lucide-react | DESIGN tokens as CSS variables |
| Identity | Clerk (`@clerk/nextjs`) with Spanish localization and DESIGN appearance | Sign in/up, session; token added to every API call |
| Server state | TanStack React Query | All API data; mutations invalidate related keys |
| HTTP | axios, wrapped once in `shared/api/httpClient.ts` | `get/post/put/patch/delete<T>` return data; Bearer token from Clerk; every error → `ApiError` with `code` |
| Forms | react-hook-form + zod | Every form |
| Toasts | sonner | Success / error feedback |
| Copy | `messages/es.json` read through a tiny `t()` helper (or next-intl with one locale) `[decide in FE-01]` | All visible text in one place |
| Camera | `<input type="file" accept="image/*" capture="environment">` | Registration-card photos from the phone; no extra library |
| Tests / quality | Vitest · oxlint · Prettier | Same rules as PrepWise |

No other state library.

## Dev proxy

`next.config.ts` rewrites `/api/:path*` and `/health` to `http://localhost:5346`, so the app and the API share one origin (no CORS).

## Folder structure

```text
web/
  next.config.ts  package.json  tsconfig.json  components.json  .oxlintrc.json  .prettierrc  vitest.config.mts
  messages/es.json
  src/
    app/                      Next.js routes only — each page.tsx renders a module's Page
      sign-in  sign-up  onboarding
      (app)/layout.tsx        Session + onboarding guard + AppLayout (sidebar / bottom bar)
      (app)/page.tsx  vehicles/…  people/…  upcoming/  profile/
      layout.tsx  providers.tsx
    components/ui/            shadcn generated components (themed)
    lib/utils.ts              shadcn `cn` helper
    shared/                   Used by 2+ modules; never imports a module
      api/  components/  constants/limits.ts  hooks/  utils/ (formatCop, formatDate, labels)
    profile/ vehicles/ legal/ movements/ maintenance/ people/ dashboard/   One folder per module:
      <Module>Page.tsx        Smart page: calls hooks, composes components
      apis/                   Only endpoints, through httpClient
      hooks/                  One React Query hook per file + page logic hooks
      models/                 Types and zod schemas
      components/             Dumb components (props in, events out)
      utils/  tests/          Pure functions and their Vitest tests
```

Flow: **page → hooks → apis → `shared/api/httpClient` → `/api/...`**.

## Session

Clerk middleware protects every route except `/sign-in` and `/sign-up`. After sign-in, `GET /api/profile` decides: profile incomplete → `/onboarding`; otherwise the app. Any `401` from the API → sign out and back to `/sign-in`. Nothing of ours in `localStorage`.

## Rules

- TypeScript strict, no `any`, named exports, braces always, full names; lint warnings fail.
- No hex colours in components — tokens only.
- User text rendered as plain text; never `dangerouslySetInnerHTML`.
- One formatter for money and dates; a Vitest test fails if a raw internal value (`fuel`, `soat`, `daily`…) can reach the screen.
- Mobile: bottom bar with the main sections; forms in a single column; primary button reachable with one hand.
- Every page: loading, empty and error states from FE-00.
- Toasts bottom right (bottom centre on mobile).

## Legacy rescue (FE-01)

From `web-ui/` only: Clerk Spanish localization and appearance (`lib/clerk/`), the DESIGN tokens in `globals.css`, and the `SearchableSelect` idea for make/model/city. Everything else is rebuilt.
