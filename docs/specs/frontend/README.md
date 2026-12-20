# Frontend specs

Order is mandatory. Each spec branches from `dev` and merges back into `dev` ([`../../../AGENTS.md`](../../../AGENTS.md) §5). It uses only endpoints already in [`../../context/bc/api-reference.md`](../../context/bc/api-reference.md). Global order: [`../README.md`](../README.md).

| # | Spec | Status | Outcome |
| --- | --- | --- | --- |
| 00 | [UX wireframes](./FE-00-ux-wireframes.md) | In progress | Every KB §16 screen and dialog as responsive HTML in `docs/design/wireframes/`, aligned with KB and specs; waiting for approval |
| 01 | [Frontend foundation](./FE-01-frontend-foundation.md) | Draft | `web/` with the PrepWise layout, Clerk in Spanish, httpClient, copy in `messages/es.json`, ⓘ help tip (hover, focus, tap), page header, app shell |
| 02 | [Onboarding & profile](./FE-02-onboarding-and-profile.md) | Draft | Sign up → onboarding (name, alert lead days, consent) → first vehicle; profile with lead days and the user's cédula |
| 03 | [Vehicles: list & add with verified card](./FE-03-vehicles-list-and-add.md) | Draft | Vehicle cards with photos; card photo → prefilled form → differences one by one until it matches; drafts |
| 04 | [Vehicle detail & hoja de vida](./FE-04-vehicle-detail.md) | Draft | Tabs, summary, history, photos, "⋯" actions (edit what is editable, km, new card, sell or remove), value tooltip |
| 05 | [Documentos](./FE-05-documents.md) | Draft | Documents with status, estimate, source and help; record payment; card history; legal monthly cost; pico y placa |
| 06 | [Conductores](./FE-06-people.md) | Draft | People with optional document photo; assignments and history; "Cliente ocasional" |
| 07 | [Capture: fuel, expenses, incomes & fixed quotas](./FE-07-capture-and-fixed-quotas.md) | Draft | Quick forms; fixed quotas with one-tap exceptions; te deben / debes; quota figures on the person page |
| 08 | [Mantenimiento](./FE-08-maintenance.md) | Draft | Plan with "te quedan X km (fecha)", record maintenance, workshop comparison |
| 09 | [Inicio, pendientes & ayuda](./FE-09-home-upcoming-and-help.md) | Draft | Month at a glance, Pendientes (overdue and soon by default), vehicle figures, tips, help page |
| 10 | [Final pass with real users](./FE-10-final-pass.md) | Draft | Usability with 5 users (50+), accessibility, copy, low-end phone |

`Draft` specs are refined and promoted to `Ready` with the user right before they start.
