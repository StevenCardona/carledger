# CarLedger

*La hoja de vida y la contabilidad de tus vehículos.* Register your vehicles from a photo of the registration card and see, for each one and for all together: what it costs to own (SOAT, technical inspection, taxes — by city of registration), what it costs to use (fuel, maintenance), what it earns, what is due next and who drives it. For Colombia; for one motorbike or a small fleet of trucks.

| | |
| --- | --- |
| Backend | ASP.NET Core (.NET 10) · PostgreSQL on Neon · Clerk (identity) · AI via LM-Kit (local), OpenAI or Anthropic |
| Frontend | Next.js · TypeScript · Tailwind · shadcn/ui · responsive web |
| Status | BC-01 backend foundation done (pending merge); next: [BC-02](docs/specs/bc/BC-02-document-reading-spike.md) |

The first build (October 2026, `web-services/` and `web-ui/`) was removed on 2026-12-19; it stays in git history at commit `6d64548`. Only its seed data was kept (`backend/src/CarLedger.Database/Seeding/Data/`).

## Documentation map

| I want to… | Read |
| --- | --- |
| Understand the product and its rules | [`docs/context/knowledge-base/carledger.md`](docs/context/knowledge-base/carledger.md) |
| Know the Colombian legal rules the app models | [`docs/context/knowledge-base/colombia-normativa.md`](docs/context/knowledge-base/colombia-normativa.md) |
| Write code the way this project does (style, names, structure) | [`docs/context/coding-guidelines.md`](docs/context/coding-guidelines.md) |
| See how the backend is built | [`docs/context/bc/architecture.md`](docs/context/bc/architecture.md) |
| Call the API | [`docs/context/bc/api-reference.md`](docs/context/bc/api-reference.md) |
| Know how security is handled | [`docs/context/bc/security.md`](docs/context/bc/security.md) |
| See how the web app is built | [`docs/context/frontend/architecture.md`](docs/context/frontend/architecture.md) |
| Know why things are the way they are | [`docs/context/decisions.md`](docs/context/decisions.md) |
| Know what is built and what is next | [`docs/specs/README.md`](docs/specs/README.md) |
| Change code | [`AGENTS.md`](AGENTS.md) first |
