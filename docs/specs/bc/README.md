# BC specs — backend core

Order is mandatory. Each spec branches from `dev` and merges back into `dev` ([`../../../AGENTS.md`](../../../AGENTS.md) §5). Global order with the frontend: [`../README.md`](../README.md).

| # | Spec | Status | Outcome |
| --- | --- | --- | --- |
| 01 | [Backend foundation](./BC-01-backend-foundation.md) | In progress | .NET 10 solution with the PrepWise layout; Neon `rebuild` branch, Serilog, Swagger, `/health`; read/write repositories + unit of work |
| 02 | [Document reading spike](./BC-02-document-reading-spike.md) | Draft | `IAiProvider` (LM-Kit, OpenAI, Anthropic); accuracy and time per field on real registration cards, cédulas and licences; provider chosen; must-match field list |
| 03 | [Domain model & database](./BC-03-domain-model-and-database.md) | Draft | All KB §12 entities, encrypted sensitive columns, first migration, seeds |
| 04 | [Auth & profile](./BC-04-auth-and-profile.md) | Draft | Clerk JWT, user + "Cliente ocasional" on first call, profile with alert lead days, consent, encrypted file storage, the user's cédula |
| 05 | [Vehicle registration with verified card](./BC-05-vehicle-registration.md) | Draft | Card → AI reading → form → field-by-field verification, no override; owner vs cédula; drafts; catalogs |
| 06 | [Vehicles: manage & odometer](./BC-06-vehicles-and-odometer.md) | Draft | List, detail, edit what is editable, photos, modality history, sell/remove, card history, odometer, informative value |
| 07 | [Legal rules & obligations](./BC-07-legal-rules-and-obligations.md) | Draft | JSON rules for 4 cities, resolver with fixtures, documents per vehicle, payments, legal monthly cost, pico y placa, help texts |
| 08 | [People & assignments](./BC-08-people-and-assignments.md) | Draft | Drivers and helpers, optional ID card or licence with AI, assignments with history, licence checks |
| 09 | [Fuel logs & expenses](./BC-09-fuel-and-expenses.md) | Draft | Fuel and expenses, km per gallon, cost per km, receipts, vehicle history paged in SQL |
| 10 | [Incomes & fixed quotas](./BC-10-incomes-and-fixed-quotas.md) | Draft | One-off incomes; fixed quotas in and out with exceptions and balances; monthly result by use; quota figures per person |
| 11 | [Maintenance](./BC-11-maintenance.md) | Draft | Records, workshops, plan, "te quedan X km (fecha)", workshop comparison |
| 12 | [Dashboard, vehicle figures & pendientes](./BC-12-dashboard-and-upcoming.md) | Draft | Focused dashboard endpoints, vehicle card figures and summary, Pendientes (overdue and soon by default), one tip at a time |
| 13 | [Security baseline, account deletion & docs](./BC-13-security-baseline-and-docs.md) | Draft | OWASP tests, account deletion with anonymisation, api-reference matches the code |
| 14 | [Deployment](./BC-14-deployment.md) | Draft | Production: hosting, Neon branch, Clerk, storage, AI, rules update procedure |

Track:

```text
Foundation ─── Risk ─── Data & identity ──── Vehicles ──────── Legal ── People ── Movements ─────────── Home ── Quality ── Release
BC-01 ──────► BC-02 ──► BC-03 ──► BC-04 ──► BC-05 ──► BC-06 ──► BC-07 ──► BC-08 ──► BC-09 ──► BC-10 ──► BC-11 ──► BC-12 ──► BC-13 ──► BC-14
```

`Draft` specs are refined and promoted to `Ready` with the user right before they start (Definition of Ready in [`../README.md`](../README.md)).
