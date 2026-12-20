# UI mockup prompts

Text prompts to generate **high-fidelity screen mockups** with an external AI image tool (Google Stitch, ChatGPT/GPT image, Midjourney, etc.). They exist because this assistant cannot generate images directly in this environment.

Each file below is self-contained: open it, copy the prompt block(s), paste into the tool. When the tool accepts an image reference, also attach [`../design-system.png`](../design-system.png) (the brand board) for closer color/type matching.

## Relationship to the HTML wireframes and FE-00

Three different things live under `docs/design/` now, for three different jobs:

- **This folder (`prompts/`)** — text prompts for an external AI image tool, for a few polished, photographic-style mockups when that look is worth the extra round-trip.
- **[`../wireframes/`](../wireframes/)** — real, static HTML/CSS screens (no logic, no API), built from [`../design-system/index.html`](../design-system/index.html)'s components. This is the faster, actually-maintained way to see and reshuffle a screen, click between pages and open a dialog, and screenshot it for the team — prefer it over generating an image.
- **[`docs/specs/frontend/FE-00-ux-wireframes.md`](../../specs/frontend/FE-00-ux-wireframes.md)** stays the spec of record: it still needs every screen's loading/empty/error/success states approved by the user, ideally shown to a few older vehicle owners, before FE-01+ write any frontend code.

## What every prompt assumes

- **One responsive web app**, not a native app (KB §19 — no native mobile app; "mobile" below means the same web app at a narrow viewport). Mobile uses the bottom tab bar (DESIGN.md §6.8); desktop uses the dark sidebar.
- **One account, one owner, no roles** (KB §2). Never show "Administrador", multi-user switches, or a "Flota" ("fleet") grouping — those belonged to the retired legacy screens; only their visual style carried over into the design system and wireframes.
- **Spanish UI copy**, tone cercano/alegre/de tú, using the approved glossary (KB §14): "Kilometraje" (not "Odómetro"), "Km por galón", "Ganancia/Pérdida" or "Costo neto" (not "Utilidad"), "Cuota"/"Cuota fija" (not "canon"/"suscripción"), "Te debe/Te deben/Debes" (not "cartera"), "Papeles" (not "documentación legal"), "Lo que viene" (not "vencimientos"). Money as `$1.220.965` (no decimals, no space after `$`).
- **Light theme**, brand tokens from `DESIGN.md` §3–§4:
  - Primary `#2563EB`, secondary `#10B981`
  - Text primary `#0F172A`, text secondary `#475569`, border `#E2E8F0`
  - Page background `#F8FAFC`, card `#FFFFFF`
  - Success `#22C55E`, warning `#F59E0B`, error `#EF4444`, info `#3B82F6`
  - Font: Inter. H1 32/40, H2 24/32, H3 20/28, Body 16/24, Caption 14/20, Number 28/36 (bold for large numbers)
  - Desktop sidebar: dark navy `#0F172A` family, light labels, brand-primary active item
  - Cards: white, rounded 12–16px, soft shadow; buttons rounded 10–12px; chips fully rounded
- **Accessibility** (KB §14): body text ≥16px, secondary ≥14px, touch targets ≥44px, one column in forms.

## Screens

| # | File | Screen | Route(s) |
| --- | --- | --- | --- |
| 1 | [01-sign-in-sign-up.md](01-sign-in-sign-up.md) | Entrar / Crear cuenta | `/sign-in`, `/sign-up` |
| 2 | [02-onboarding.md](02-onboarding.md) | Bienvenida + recorrido guiado | `/onboarding` |
| 3 | [03-home.md](03-home.md) | Inicio | `/` |
| 4 | [04-vehicles-list.md](04-vehicles-list.md) | Mis vehículos | `/vehicles` |
| 5 | [05-add-vehicle.md](05-add-vehicle.md) | Agregar vehículo (tarjeta → lectura → formulario → diferencias → verificado) | `/vehicles/new` |
| 6 | [06-vehicle-detail.md](06-vehicle-detail.md) | Detalle del vehículo (Resumen, Historial, Cuotas, Mantenimiento, Papeles) | `/vehicles/[id]` |
| 7 | [07-people.md](07-people.md) | Conductores y ayudantes | `/people`, `/people/[id]` |
| 8 | [08-upcoming.md](08-upcoming.md) | Lo que viene | `/upcoming` |
| 9 | [09-profile.md](09-profile.md) | Perfil | `/profile` |
| 10 | [10-help.md](10-help.md) | Ayuda | `/help` |
| 11 | [11-quick-action-dialogs.md](11-quick-action-dialogs.md) | Diálogos rápidos: tanqueo, gasto, ingreso, mantenimiento, excepción de cuota | modales desde Inicio y el detalle del vehículo |

Each file gives a **mobile (390×844)** and a **desktop (1440×900)** prompt. Run them as separate generations.
