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
| Copy | next-intl with one locale: `messages/es.json`, keys type-checked | All visible text in one place |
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
    app/                      Next.js routes only — each page.tsx renders a screen from a module
      sign-in  sign-up  onboarding
      (app)/layout.tsx        Session + onboarding guard + app shell (sidebar / bottom bar)
      (app)/page.tsx  vehicles/…  people/…  upcoming/  help/  profile/
      layout.tsx
    modules/                  One folder per feature module
      profile/ vehicles/ legal/ people/ movements/ maintenance/ dashboard/ help/
    shared/                   Used by 2+ modules; never imports a module
    components/ui/            shadcn generated components (themed)
    providers/                Clerk, React Query, toasts
    lib/                      Third-party setup (shadcn `cn`, Clerk localization and appearance)
```

Inside each module: `screens/` · `components/` · `hooks/` · `apis/` · `models/` · `schemas/` · `constants/` · `utils/` · `tests/`, only the folders it needs. What goes in each one, when to group in subfolders and how to add a module: [`../coding-guidelines.md`](../coding-guidelines.md) §5, §7, §8.

Flow: **screen → hooks → apis → `shared/api/httpClient` → `/api/...`**.

## Session

`proxy.ts` runs `clerkMiddleware()` and the `(app)` layout calls `auth.protect()`, so every route except `/sign-in` and `/sign-up` needs a session. After sign-in, `GET /api/profile` decides: profile incomplete → `/onboarding`; otherwise the app. Any `401` from the API → sign out and back to `/sign-in`. Nothing of ours in `localStorage`.

## Rules

- TypeScript strict, no `any`, named exports, braces always, no one-liners hiding steps, names from the glossary ([`../coding-guidelines.md`](../coding-guidelines.md)); lint warnings fail.
- No hex colours in components — tokens only.
- User text rendered as plain text; never `dangerouslySetInnerHTML`.
- One formatter for money and dates; a Vitest test fails if a raw internal value (`fuel`, `soat`, `daily`…) can reach the screen.
- Mobile: bottom bar with the main sections; forms in a single column; primary button reachable with one hand.
- Every screen: loading, empty and error states from FE-00.
- Toasts bottom right (bottom centre on mobile).

## Legacy (FE-01)

The first frontend (`web-ui/`) was removed (D-25). FE-01 ports a few pieces from git history (Clerk Spanish localization and appearance, money and date formatters, the `SearchableSelect` idea); the exact paths are in the spec. Everything else is rebuilt.
