# AGENTS.md — CarLedger

Operating manual for **any** coding agent (Claude Code, Codex, Cursor…) and for humans working in this repo. If something here conflicts with a spec, **stop and ask** — do not guess.

---

## 1. Golden rule — simple and professional

- **Professional, clean code, good architecture and patterns — without over-engineering.**
- **Build only what was asked or discussed.** No extra features, layers, abstractions, packages, endpoints or config "just in case". If you think something is needed, propose it and wait for the user's OK.
- **Prefer the obvious solution.** Concrete classes over interfaces unless there is a real second implementation or a real testing need. Data access only through the read/write repositories and the unit of work (§6); no mediators, no interface per use case, no wrappers around framework APIs.
- **Few, readable files.** A new reader should follow a use case from endpoint to database in a few minutes.
- **Simple docs too.** Short, direct, no repetition. Update the one place that owns the information.

Before opening a spec and before merging it, ask: *"Is there anything here nobody asked for? Could this be simpler and still correct?"*

Why this rule is strict here: the first CarLedger build (Oct 2026) grew features nobody had validated and became hard to change. The scope was reset on 2026-12-19 ([`docs/context/decisions.md`](docs/context/decisions.md)).

---

## 2. What this repo is

**CarLedger**: owners of one or many vehicles in Colombia (a motorbike, a family car, taxis, trucks) register them from a photo of the registration card read and verified by AI — and see what each vehicle costs to own (legal obligations by city of registration), what it costs to use (fuel, maintenance), what it earns, what is due next, and who drives it. Backend: ASP.NET Core (.NET 10) + PostgreSQL on Neon; identity with Clerk; AI through `IAiProvider` (LM-Kit, OpenAI or Anthropic). Frontend: Next.js + TypeScript in `web/`, responsive.

Phases: **BC** (backend core) and **frontend**, in the global order of [`docs/specs/README.md`](docs/specs/README.md). Status of every spec: [`docs/specs/bc/README.md`](docs/specs/bc/README.md) and [`docs/specs/frontend/README.md`](docs/specs/frontend/README.md) — the only places status is tracked.

Sister projects with the same rules: `rag-portal` (AskAI) and `prepwise`. When in doubt about a pattern, look at how PrepWise does it.

**Legacy code:** the first build (`web-services/`, `web-ui/`) was removed on 2026-12-19 (decision D-25). It lives only in git history at commit `6d64548`; read it there (`git show 6d64548:<path>`) only to port what a spec lists.

---

## 3. Read order — before any change

1. This file.
2. [`docs/context/knowledge-base/carledger.md`](docs/context/knowledge-base/carledger.md) — domain truth — and, for anything legal, [`colombia-normativa.md`](docs/context/knowledge-base/colombia-normativa.md). Unknown fact → `[por confirmar]` and ask.
3. [`docs/context/coding-guidelines.md`](docs/context/coding-guidelines.md) — how code is written and where it goes (backend and frontend).
4. [`docs/context/bc/architecture.md`](docs/context/bc/architecture.md), [`workflow.md`](docs/context/bc/workflow.md) and [`security.md`](docs/context/bc/security.md).
5. The active spec and the status table in its phase README.

Frontend work: same order with `docs/context/frontend/` + [`docs/design/DESIGN.md`](docs/design/DESIGN.md) + the FE-00 wireframes. The API contract is [`docs/context/bc/api-reference.md`](docs/context/bc/api-reference.md): never call an endpoint or read a field that is not there.

---

## 4. Repo map

```text
README.md                 Project overview
AGENTS.md  CLAUDE.md      Agent instructions (CLAUDE.md imports this file)
.env.example              Config template (real .env is gitignored) — from BC-01
backend/                  .NET solution (from BC-01; today only the seed data in Database/Seeding/Data/)
  src/CarLedger.Models          Entities + enums
  src/CarLedger.Database        DbContext, EF configurations, repositories + unit of work, migrations, seeders
  src/CarLedger.Infrastructure  AI providers (LM-Kit, OpenAI, Anthropic), file storage
  src/CarLedger.Application     Use cases + domain rules (legal rules, calculations)
  src/CarLedger.WebApi          Controllers, Shared/Security, Program.cs, appsettings.json, prompts.json, rules/
  tests/CarLedger.Tests         Use cases, rules, security
web/                      Next.js app (from FE-01)
docs/context/             knowledge-base/, coding-guidelines.md, bc/, frontend/, future/, decisions.md
docs/specs/               What to build — one spec = one branch; README = status
docs/design/              Visual system
data/  logs/  /models/    Runtime only — never committed
```

---

## 5. Workflow — spec → branch → dev

Branches: `main` (stable) ← `dev` (integration) ← `spec/<phase>-NN-<slug>` (one per spec).

1. `git checkout dev` → `git checkout -b spec/<phase>-NN-<slug>`
2. Check the spec is `Ready` (Definition of Ready in [`docs/specs/README.md`](docs/specs/README.md)); set it `In progress`; present a short plan to the user.
3. Implement the tasks in order; small commits (Conventional Commits, English).
4. Verify the acceptance criteria against the running system; write a short *Close-out* in the spec.
5. Spec → `Done` in the spec file and the phase README; commit on the spec branch.
6. **Ask the user**, then `git checkout dev` → `git merge --no-ff spec/<phase>-NN-<slug>`.
7. Next spec starts again from `dev`.

Rules: one spec at a time; extra ideas go to the spec's *Follow-ups* or [`docs/context/future/`](docs/context/future/README.md); a spec is not `Done` while an acceptance criterion is unverified (verify it or move it explicitly to another spec); merge, push, merge to `main` or rewrite history only with explicit user approval.

---

## 6. Architecture (summary)

```text
WebApi ──► Application ──► Database ──────► Models
                      └──► Infrastructure ─► Database (only for DataProtector) ─► Models
```

- Same folder pattern in every project: `<Context>/…` + `Shared/…`. Contexts: `Profile`, `Catalog`, `Vehicles`, `Legal`, `Movements`, `Maintenance`, `People`, `Dashboard`.
- Use case = folder `<Name>/` with `<Name>UseCase.cs` (+ `Input` / `Output` when needed); receives the acting user's id and filters by it; a foreign id → 404.
- Controllers only bind → call use case → return result. Inherit `Shared/ApiController`. Every route needs a valid Clerk token unless `[AllowAnonymous]`.
- Use cases read through `IReadOnlyRepository<T>` and write through `IRepository<T>` + `IUnitOfWork` (one `SaveChangesAsync` per use case). Use cases are concrete classes injected straight into controllers — no `I<Name>UseCase`.
- Interfaces only for `IAiProvider` (three real implementations) and the data-access ports `IReadOnlyRepository<T>`, `IRepository<T>`, `IUnitOfWork`. Do not add others without the user's OK.
- Legal rules are versioned JSON data (`WebApi/rules/`), never constants in code. Calculations are pure functions in `Application/<Context>/Rules/` with unit tests.
- AI provider, model and limits in `appsettings.json` (`Ai`); API key only in `.env`. Prompts in `prompts.json`. Never hard-code them.

Frontend: `web/src/app/` for Next.js routes only, `web/src/modules/<module>/` (`screens/` · `components/` · `hooks/` · `apis/` · `models/` · `schemas/` · `constants/` · `utils/` · `tests/`), `src/shared/`, `src/providers/`, `src/lib/`. HTTP only through `shared/api/httpClient`. Details: [`docs/context/frontend/architecture.md`](docs/context/frontend/architecture.md) and [`docs/context/coding-guidelines.md`](docs/context/coding-guidelines.md).

---

## 7. Conventions

- English for identifiers, files, tables, routes, config keys, logs, comments, commits, specs and technical docs. The KB stays in Spanish. User-visible text only in `web/messages/es.json`.
- **Braces always** in C# and TypeScript; no expression-bodied members in C# (lambdas excepted).
- **Names are never ambiguous:** domain words from the glossary (`coding-guidelines.md` §2.3) — never `db`, `ct`, `x`, `candidates`, `data`, `helper`.
- **No one-liners that hide steps:** call → variable → next step, also in controllers and React handlers (`coding-guidelines.md` §1).
- **One public type per file; folders group what belongs together; no catch-all files** (`coding-guidelines.md` §4–§7).
- 4 spaces in C#, 2 in JSON / csproj / TS. Nullable on, warnings as errors, file-scoped namespaces, async with `CancellationToken`. Tables/columns snake_case.
- Money: `decimal` / `numeric(14,2)`, COP. Business dates `DateOnly` in `America/Bogota`; timestamps UTC.
- Secrets only in `.env` or environment variables. Never in code, docs, logs or commits.
- Never log plates with owner data, document images (registration cards, ID cards, driving licences), document numbers or API keys. Sensitive data is encrypted (`security.md`).
- TypeScript: strict, no `any`, named exports, Prettier, lint warnings fail; never `dangerouslySetInnerHTML`; no hex colours in components; API limits only in `shared/constants/limits.ts`.
- Evaluation sets (document images excluded — personal data), end-to-end scripts and rule fixtures are versioned in the repo, not left in the scratchpad.
- Never commit `.env`, `data/`, `logs/`, `/models/`, `node_modules/`, `.next/`. Before committing, `git status` must show every new source file.

---

## 8. Definition of Done

- [ ] Spec tasks done; acceptance criteria verified (evidence in the close-out)
- [ ] Golden rule respected — nothing unrequested, nothing over-built
- [ ] `dotnet build` 0 warnings; `dotnet test` green; app runs
- [ ] `dotnet list backend/CarLedger.slnx package --vulnerable --include-transitive` clean
- [ ] New endpoints follow [`security.md`](docs/context/bc/security.md)
- [ ] Frontend: `npm run build`, `npm run lint` (0 warnings), `npm test` green; `npm audit` no high/critical; checked in the browser against the running API, desktop and mobile width
- [ ] Docs updated only where behavior changed (`api-reference.md` for any API change; README and architecture docs re-read); spec status in the phase README
- [ ] User approved the merge to `dev`

---

## 9. Commands

```bash
dotnet build backend/CarLedger.slnx
dotnet test  backend/CarLedger.slnx
dotnet run --project backend/src/CarLedger.WebApi       # http://localhost:5346 · Swagger /swagger · /health
dotnet ef migrations add <Name> -p backend/src/CarLedger.Database -s backend/src/CarLedger.WebApi
dotnet ef database update      -p backend/src/CarLedger.Database -s backend/src/CarLedger.WebApi
dotnet list backend/CarLedger.slnx package --vulnerable --include-transitive

# frontend (inside web/)
npm install
npm run dev        # http://localhost:3001 · rewrites /api and /health to http://localhost:5346
npm run build
npm run lint
npm test
npm audit
```

Ports: rag-portal uses 5146/5173 and PrepWise 5246/3000, so all three can run at once.

---

## 10. Skills and MCP servers

Installed skills live in `.claude/skills/` (versions pinned in `skills-lock.json`); MCP servers in `.mcp.json`. Use them **without being asked** when the task matches. Repo rules (§1, §7, `coding-guidelines.md`) always win over a skill's generic advice.

| When the task involves… | Use |
| --- | --- |
| Clerk setup, sign-in/up UI, middleware, JWT/claims, webhooks, user sync | skills `clerk`, `clerk-nextjs-patterns`, `clerk-backend-api`; MCP `clerk` |
| Neon: schema design, branches, connection strings, SQL checks | skill `neon-postgres`; MCP `neon` (dev branch only — never run writes against production without the user's OK) |
| ASP.NET Core endpoints, controllers, API shape | skill `dotnet-webapi` |
| EF Core queries, slow queries, N+1, migrations review | skill `optimizing-ef-core-queries` |
| Writing or reviewing .NET tests | skill `test-authoring` |
| shadcn/ui components, theming, adding components | skill `shadcn`; MCP `shadcn` |
| React/Next.js components, performance, composition | skills `vercel-react-best-practices`, `vercel-composition-patterns` |
| UI review against accessibility / UX guidelines | skill `web-design-guidelines` |
| Up-to-date docs of any library (.NET, Next.js, TanStack Query, Vitest…) | MCP `context7` |

MCP servers authenticate with OAuth the first time (`/mcp`); never put tokens in `.mcp.json`. New skills or servers need the user's OK (§1).
