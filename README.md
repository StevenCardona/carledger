# CarLedger

[![CI](https://github.com/StevenCardona/carledger/actions/workflows/ci.yml/badge.svg)](https://github.com/StevenCardona/carledger/actions/workflows/ci.yml)

*La hoja de vida y la contabilidad de tus vehículos.*

Register your vehicles from a photo of the registration card and see, for each one and for all together: what it costs to own (SOAT, technical inspection, taxes, by city of registration), what it costs to use (fuel, maintenance), what it earns, what is due next and who drives it. For Colombia; for one motorbike or a small fleet of trucks.

![Inicio: the month at a glance](docs/design/screenshots/home.webp)

| | |
| --- | --- |
| Backend | ASP.NET Core (.NET 10) · PostgreSQL on Neon · Clerk (identity) · AI via LM-Kit (local), OpenAI or Anthropic |
| Frontend | Next.js · TypeScript · Tailwind · shadcn/ui · responsive web |
| Status | Backend and every screen built. In progress: the [final pass with real users](docs/specs/frontend/FE-10-final-pass.md) and the [deployment](docs/specs/bc/BC-14-deployment.md); it is not deployed yet |

## How it works

The app is in Spanish. The screenshots are the real screens with invented people, plates and amounts.

### 1. Add a vehicle with its card

You take a photo of the registration card (*tarjeta de propiedad*). The AI reads it and fills in the form; the vehicle is created only when the form matches the card. That is what the green "Verificado" means.

**Mis vehículos** shows each one with who drives it, what it spent and what it left this month. The tag on the photo is its most urgent pending item.

![Mis vehículos: one card per vehicle](docs/design/screenshots/vehicles.webp)

### 2. Record what happens

"Registrar algo" is always at hand, also on the phone: a refuel, an expense, an income or a maintenance.

Someone who drives for you and pays every day, week or month has a **fixed quota**. You set it once and every quota counts as paid; you only record what was different.

### 3. See how each vehicle is doing

The vehicle page has the figures of the month and five tabs: summary, history, quotas, maintenance and documents.

![Vehicle page: figures of the month, chart, last movements and who drives it](docs/design/screenshots/vehicle-detail.webp)

**Documentos** lists what the law asks of that vehicle, by its type, service and city, with its due date.

![Documentos: each document with its status and its last payment](docs/design/screenshots/vehicle-documents.webp)

**Mantenimiento** works out how many km are left and the likely date, from how much you drive.

![Mantenimiento: the plan with what is due next](docs/design/screenshots/vehicle-maintenance.webp)

### 4. Know what is due

**Pendientes** puts together overdue and soon-due documents, maintenance, driving licences and quotas, the most urgent first. Each row has the button that settles it.

![Pendientes: a list per status](docs/design/screenshots/upcoming.webp)

### 5. Keep accounts with your drivers

Each driver has a page with the days paid, the ones owed and what has happened.

![Driver page: deliveries of the month by week](docs/design/screenshots/driver.webp)

Tap a day to say what was different: not paid, paid a part, or not charged.

<img src="docs/design/screenshots/driver-day.webp" alt="Dialog of one day: not paid, paid a part or not charged" width="560">

### On the phone

<p>
  <img src="docs/design/screenshots/phone-home.webp" alt="Inicio on a phone" width="200">
  <img src="docs/design/screenshots/phone-vehicles.webp" alt="Mis vehículos on a phone" width="200">
  <img src="docs/design/screenshots/phone-upcoming.webp" alt="Pendientes on a phone" width="200">
  <img src="docs/design/screenshots/phone-add.webp" alt="What to record, on a phone" width="200">
</p>

## Run it locally

You need the .NET 10 SDK, Node.js 24, a PostgreSQL database (Neon) and a Clerk application.

1. Copy `.env.example` to `.env` and `web/.env.example` to `web/.env.local`, and fill them in. Both files are ignored by git.
2. Create the tables: `dotnet ef database update -p backend/src/CarLedger.Database -s backend/src/CarLedger.WebApi`
3. Start the API: `dotnet run --project backend/src/CarLedger.WebApi` (http://localhost:5346, Swagger at `/swagger`)
4. Start the web app: `cd web`, `npm install`, `npm run dev` (http://localhost:3001)

Tests: `dotnet test backend/CarLedger.slnx` and, inside `web/`, `npm test`. More in the [backend](docs/context/bc/workflow.md) and [frontend](docs/context/frontend/workflow.md) workflows.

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
| Know how it should look and which component to reuse | [`docs/design/DESIGN.md`](docs/design/DESIGN.md) |
| Know why things are the way they are | [`docs/context/decisions.md`](docs/context/decisions.md) |
| Know what is built and what is next | [`docs/specs/README.md`](docs/specs/README.md) |
| Change code | [`AGENTS.md`](AGENTS.md) first |

The first build (October 2026) was removed on 2026-12-19; it stays in git history at commit `6d64548`.

## Photo credits

Vehicle photos in the screenshots come from Wikimedia Commons, cropped by the app:

- [Suzuki Dzire](https://commons.wikimedia.org/wiki/File:Suzuki_Dzire_II_1.2_GLX_Hybrid_Magma_Gray_Metallic_01.jpg) by Ethan Llamas, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0)
- [Isuzu Elf](https://commons.wikimedia.org/wiki/File:2013-2017_Isuzu_Elf_NHR_55_CC_2.8_%2820190131%29.jpg) by オーバードライブ83, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0)
- [Bajaj Platina](https://commons.wikimedia.org/wiki/File:Bajaj_Platina_110_cc.jpg) by Rameshpayan27, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0)
- [Hyundai taxi](https://commons.wikimedia.org/wiki/File:Hyundai_Grand_Metro_Taxi_Hatchback_%2852530896881%29.jpg) by Jason Lawrence, [CC BY 2.0](https://creativecommons.org/licenses/by/2.0), plate blurred
