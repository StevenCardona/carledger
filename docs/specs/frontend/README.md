# Frontend specs

Order is mandatory. Each spec branches from `dev` and merges back into `dev` ([`../../../AGENTS.md`](../../../AGENTS.md) §5). It uses only endpoints already in [`../../context/bc/api-reference.md`](../../context/bc/api-reference.md). Global order: [`../README.md`](../README.md).

| # | Spec | Status | Outcome |
| --- | --- | --- | --- |
| 00 | [UX wireframes](./FE-00-ux-wireframes.md) | Draft | Every KB §16 screen with its states, mobile and desktop, approved (ideally with older users) |
| 01 | [Frontend foundation](./FE-01-frontend-foundation.md) | Draft | `web/` with the PrepWise layout, Clerk in Spanish, httpClient, copy in `messages/es.json`, ⓘ help component, app shell; `web-ui/` removed |
| 02 | [Onboarding, profile & first-time guide](./FE-02-onboarding-profile-and-guide.md) | Draft | Sign up → onboarding → guide → first vehicle; profile with the user's cédula |
| 03 | [Vehicles: list & add with verified card](./FE-03-vehicles-list-and-add.md) | Draft | Card photo → prefilled form → differences one by one until it matches; drafts |
| 04 | [Vehicle detail & hoja de vida](./FE-04-vehicle-detail.md) | Draft | Tabs, summary, history, actions, card history, value tooltip |
| 05 | [Papeles](./FE-05-papers.md) | Draft | Papers with status, estimate, source and help; record payment; legal monthly cost; pico y placa |
| 06 | [Conductores](./FE-06-people.md) | Draft | People with optional document photo; assignments and history; "Cliente ocasional" |
| 07 | [Capture: fuel, expenses, incomes & fixed quotas](./FE-07-capture-and-fixed-quotas.md) | Draft | Quick forms; fixed quotas with one-tap exceptions; te deben / debes |
| 08 | [Mantenimiento](./FE-08-maintenance.md) | Draft | Plan with "te quedan X km (fecha)", record maintenance, workshop comparison |
| 09 | [Inicio, lo que viene & ayuda](./FE-09-home-upcoming-and-help.md) | Draft | Month at a glance, upcoming with actions, tips, help page |
| 10 | [Final pass with real users](./FE-10-final-pass.md) | Draft | Usability with 5 users (50+), accessibility, copy, low-end phone |

`Draft` specs are refined and promoted to `Ready` with the user right before they start.
