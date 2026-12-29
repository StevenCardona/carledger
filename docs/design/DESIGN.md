# CarLedger Design System

**Source of truth for UI.** This document transcribes the visual design board at [`design-system.png`](design-system.png) and defines how brand, tokens, and components must be used across CarLedger (responsive web first; a native app may come later).

Product context lives in the KB: [`../context/knowledge-base/carledger.md`](../context/knowledge-base/carledger.md). This file covers presentation only. The old screen images (before the 2026-12 scope reset) were retired once their visual style was carried into [`design-system/index.html`](design-system/index.html) and [`wireframes/`](wireframes/) — do not look for a second set of flows there, those two folders are the current reference.

---

## 1. Purpose and rules for future UI work

CarLedger is a vehicle expense, maintenance, fuel, and profitability product. Users manage one or many vehicles, see monthly cost and profit, and keep a verifiable history with reminders (SOAT, tecnomecánica, taxes, and similar).

### Binding rules

1. **Reuse this system.** New screens compose existing tokens and components. Do not introduce a second palette, typeface, or button style.
2. **Board values win.** Hex codes, font family, and type scale printed on the board are fixed. Spacing, radius, and elevation below are **implementation conventions** derived from the board (not measured pixels). Treat conventions as defaults until a design update replaces them.
3. **Product UI copy is Spanish** (labels, navigation, badges, chip text as shown on the board). This specification is written in English for implementers and AI agents.
4. **One visual language for web and mobile.** Shared semantic token names; platform-specific components map to the same tokens.
5. **Light theme is default.** Dark mode is a token variant of the same components, not a separate UI kit.

---

## 2. Brand

| Element | Value |
| --- | --- |
| Product name | **CarLedger** |
| Tagline | Tu vehículo, en buenas manos |
| Positioning (board copy) | Control expenses, maintenance, fuel, and profitability; reminders and a verifiable history in one place |

### Logo

- **Mark:** Rounded square filled with brand primary blue (`#2563EB`). Inside: white car silhouette with a circular / signal motif above the vehicle.
- **Wordmark:** “CarLedger” in bold sans-serif, brand blue / primary text color. On dark surfaces use `assets/logo-wordmark-dark.png`: “Car” in white and “Ledger” slightly lighter, directly on the surface.
- **Clear space:** Keep padding around the mark at least equal to a quarter of the mark’s width (convention).
- **Do not** stretch the mark, recolor it outside approved brand/semantic colors, or place it on busy photography without a solid or soft surface behind it.

---

## 3. Color tokens

### 3.1 Light theme (default)

#### Brand

| Token | Hex | Role |
| --- | --- | --- |
| `color.brand.primary` | `#2563EB` | Primary actions, links, focus rings, active navigation, selected chips |
| `color.brand.secondary` | `#10B981` | Complementary brand accents, positive supporting emphasis |

#### Neutrals

| Token | Hex | Role |
| --- | --- | --- |
| `color.text.primary` | `#0F172A` | Titles, body, primary labels |
| `color.text.secondary` | `#475569` | Supporting text, captions, placeholders |
| `color.border.default` | `#E2E8F0` | Borders, dividers, input outlines |
| `color.surface.page` | `#F8FAFC` | Page / app background |
| `color.surface.card` | `#FFFFFF` | Cards and elevated surfaces (convention: white on page background) |

#### Semantic

| Token | Hex | Role |
| --- | --- | --- |
| `color.semantic.success` | `#22C55E` | Success, profit up, safe reminder window, verified identity |
| `color.semantic.warning` | `#F59E0B` | Warning, approaching due dates, pending states |
| `color.semantic.error` | `#EF4444` | Errors, overdue, loss / negative trend, notification badges |
| `color.semantic.info` | `#3B82F6` | Informational emphasis |

> **Note:** Info (`#3B82F6`) and dark-mode primary share a similar blue. Use **semantic.info** for meaning (informational), and **brand.primary** for interactive brand chrome. Do not mix roles arbitrarily.

### 3.2 Dark theme (variant)

| Token | Hex | Role |
| --- | --- | --- |
| `color.surface.page` | `#0B1220` | App / page background |
| `color.surface.card` | `#1E293B` | Cards, panels, elevated surfaces |
| `color.brand.primary` | `#3B82F6` | Primary actions and focus (lighter than light-theme primary for contrast) |
| `color.text.secondary` | `#94A3B8` | Secondary / muted text |

Semantic success, warning, and error keep the same hex values as light theme (`#22C55E`, `#F59E0B`, `#EF4444`) unless a future board update says otherwise.

**Web sidebar:** The desktop navigation panel uses a dark navy surface aligned with `color.text.primary` / near `#0F172A`, even when the main content area is light. Icons and labels on the sidebar are light; the active item uses brand primary.

### 3.3 Usage rules

| Use | Color |
| --- | --- |
| Main CTA, active tab, selected chip, switch ON | `color.brand.primary` |
| Positive money delta, success badges | `color.semantic.success` |
| Warning due dates, pending | `color.semantic.warning` |
| Overdue, destructive emphasis, loss delta, count badges | `color.semantic.error` |
| Informational callouts | `color.semantic.info` |
| Body and titles | `color.text.primary` |
| Meta, hints, inactive chips | `color.text.secondary` |
| Page chrome | `color.surface.page` |
| Grouped content | `color.surface.card` + soft shadow |

---

## 4. Typography

**Family:** Inter (modern, highly legible sans-serif). Use Inter across web and mobile. Fallback stack (convention): `Inter, system-ui, -apple-system, Segoe UI, Roboto, sans-serif`.

### Type scale

Values are **font-size / line-height** in pixels, as printed on the board.

| Style | Size / line-height | Use |
| --- | --- | --- |
| H1 | 32 / 40 | Main screen titles |
| H2 | 24 / 32 | Subtitles, major blocks |
| H3 | 20 / 28 | Section titles inside cards or panels |
| Body | 16 / 24 | Default paragraph and list text |
| Caption | 14 / 20 | Secondary labels, meta, chart legends |
| Button | 16 / 24 | Button and control labels |
| Number | 28 / 36 | Currency, KPIs, large metrics |

### Weight (conventions)

| Content | Weight |
| --- | --- |
| Body, captions | Regular (400) |
| Section titles, button labels | Semibold (600) |
| H1 / H2, large numbers, wordmark | Bold (700) |

### Numbers and currency

- Money and key metrics use the **Number** style.
- Default currency: **COP**. Format for Colombia (diseño final §6.4): `$1.220.965` (punto de miles, **sin** espacio tras `$`, sin decimales en UI).
- Mixed lists (expenses + incomes): expense `$40.965` in red, without “−” (D-41); income `+$28.000` in green. Single-type expense lists: no sign.
- Negative amounts never show a minus: red, plus a word that says what they are (Pérdida, Solo gastos).
- **Ganancia / Pérdida:** always the word **and** color (green / red); never color alone.
- Interface copy (glosario, empty states) lives in `docs/carledger-diseno-final.md`, not in this file.
- Trend lines under metrics use Caption (or Body) with semantic color plus text (↑ ↓ / phrases from the design doc).

---

## 5. Shape, spacing, and elevation (conventions)

These values are **not printed** on the board. They match the look of the board and should stay consistent until design revises them.

| Token | Suggested value | Notes |
| --- | --- | --- |
| Spacing unit | `8px` | All gaps are multiples of 8 |
| Page padding | `16–24px` | Mobile toward 16; web content area toward 24 |
| Card radius | `12–16px` | Soft, modern cards |
| Control radius | `10–12px` | Buttons and text fields |
| Chip / pill radius | Fully rounded | Filter chips |
| Card shadow | Soft, low elevation | White card on `#F8FAFC`; avoid heavy drop shadows |
| Focus ring | Brand primary at ~2px | Visible keyboard / focus states |

---

## 6. Components

### 6.1 Buttons

| Variant | Appearance | When to use |
| --- | --- | --- |
| **Primary** | Filled `color.brand.primary`, white label, optional trailing chevron / arrow | Main action of the view |
| **Secondary** | White / transparent fill, primary border and label | Alternative action beside primary |
| **Text** | No border or fill, primary-colored label | Tertiary actions, inline links-as-buttons |
| **Disabled** | Muted light-gray fill and text; no pointer interaction | Action unavailable |
| **Loading** | Spinner + what it is doing (“Guardando…”), disabled | From the click until the answer; never only disabled |

**Rules**

- Prefer **one primary button** per view or modal.
- Label style: Button (16/24), semibold.
- Primary may show a right arrow (as on the board) for forward navigation (“Continuar”, “Guardar y seguir”).

### 6.2 Fields and controls

| Control | Anatomy | Notes |
| --- | --- | --- |
| **Text input** | Rounded border (`color.border.default`), optional leading icon, placeholder in secondary text | Used for free text (plates, notes, amounts) |
| **Select** | Same shell as text; leading vehicle / category icon; trailing chevron | Vehicle or category pickers |
| **Date** | Same shell; leading calendar icon | Due dates, expense dates |
| **Switch** | Track + thumb; **ON** uses brand primary | Toggles (notifications, preferences) |
| **Chips** | Pill shape; examples: Todos, Carro, Moto, Camión | Selected = filled primary + white label; unselected = white/outline + secondary text |

**Forms and dialogs (D-40, D-41)**

- Required fields carry a red `*`, the rest “(opcional)”; no “* Obligatorio” note (D-43). Required fields first; nothing folded.
- One column on the phone, two or more on desktop. The title and the save button stay visible; only the fields scroll when they do not fit.
- Explanations go in the ⓘ beside the label, never under the field; the unit goes in the label (“¿Cuánto echaste? (galones)”). Only errors and live feedback are shown under a field.
- Spacing: 8px label to field, 24px between fields, 32px dialog padding (24px on the phone). The maintenance and person forms use 20px between rows so they fit without scroll.
- A dialog that must load something opens at once with a skeleton, and shows the error with “Intentar de nuevo”.

### 6.3 Cards

Shared: `color.surface.card`, rounded corners, soft shadow, internal padding ~16px (convention).

#### Vehicle summary card

- Vehicle photo (rounded)
- Title: make/model (e.g. Toyota Corolla)
- Meta: plate, year or trim as available
- Stats: odometer (e.g. `48.320 km`), consumption (e.g. `12,5 km/l` or product unit)
- Optional link into vehicle detail

#### Metric / KPI card

- Label (Caption / Body secondary): e.g. gasto del mes, ganancia (glossary: KB §14), with a ⓘ help tip when the label may confuse (6.9)
- Value in **Number** style
- Trend row: arrow + percent vs previous period (`↑ 12% vs. mes anterior`)
  - Positive → `color.semantic.success`
  - Negative → `color.semantic.error`

#### Reminders card ("Pendientes")

- Section title: Pendientes (KB §11) — only Vencido and Por vencer by default
- Rows: document name (SOAT, Tecnomecánica, Impuesto) + status chip with days remaining
  - Urgent / overdue → error (red)
  - Soon → warning (amber)
  - Comfortable window → success (green)

#### Inicio, vehicles and names (D-44)

- **Tip:** a bell with a red dot beside the greeting, only when there is a tip. It opens on tap; "Entendido" dismisses it.
- **Spending donut:** the chart on top, the values below (name, amount, %).
- **"Lo que te toca pagar":** money out, so amounts and total are red; about four rows in view, the rest by scroll; the total stays in view.
- **Vehicle photo:** `VehicleThumbnail` wherever a list has a vehicle as an item; a car icon without photo.
- **Mis vehículos:** up to four cards per row, never narrower than 280 px.
- **Names:** `shortenName` where a person is only mentioned; full name on their page, in the people list and in confirmations.
- **Ayuda:** every icon in the same gray.

#### Driver page (D-43)

- Left: "Entregas" (a row per week; each day is a button), "Lo que ha pasado" (scrolls inside, about five rows) and Documentos. Right: Vehículos
- Day colours: paid → success, a part → warning, not paid → error, not charged → gray; a debt paid later turns success
- "Lo que ha pasado": a part delivered → warning pill; a day not charged → one small gray line
- Vehicle row: photo → name → role and "Desde…" with the plate beside them

#### Pendientes screen (D-42)

- One row of filters: type chips on the left, "Estado" menu (one or several) on the right; on the phone the chips scroll sideways and the menu goes below
- One white list per status, most urgent first; only the heading of the status has colour
- Row: gray icon → what → plate → when or how much → Secondary small button that says what it records

### 6.4 Badges (insignias)

| Badge (Spanish UI) | Treatment |
| --- | --- |
| Identidad verificada | Success green + check |
| Vehículo verificado | Success green + check |
| Pendiente | Warning amber + clock |

Use badges on public vehicle history and profile surfaces (Phase 3 verification in the DDS). Until verification ships, do not invent alternate badge colors.

### 6.5 Icons

Line-style, minimal stroke icons. Set shown on the board:

| Icon | Typical use |
| --- | --- |
| Moto | Vehicle class filter / type |
| Carro | Vehicle class / default vehicle |
| Camión | Vehicle class truck |
| Gasolina | Fuel logs and fuel KPIs |
| Taller | Maintenance |
| Factura | Expenses / attachments |
| Alerta | Reminders / warnings |
| Calendario | Dates / scheduling |

Keep stroke weight consistent. Prefer monochrome icons that inherit `currentColor` (primary text or brand primary when active).

### 6.6 Charts

| Chart | Board example | Guidance |
| --- | --- | --- |
| **Bar** | Gastos por categoría | Vertical bars; use a fixed category color order from the semantic / brand palette |
| **Line** | Tendencia de gastos | Brand-primary line, visible points; light grid |
| **Donut** | Expenses by category on web | Legend labels: Combustible, Mantenimiento, Impuestos, Seguros (as on board) |

Category color order should stay stable across screens so users learn the mapping. Prefer: fuel, maintenance, taxes, insurance (and extend carefully for new categories).

### 6.7 Transaction list

- Row: leading category icon → label (e.g. Combustible) → amount (right) → date (caption)
- Separators: `color.border.default` or spacing-only (convention)
- Amounts use body or semibold body; what came in is green with “+”, what went out is red without “−” (D-41)

### 6.8 Navigation

#### Mobile — bottom bar

Five slots (KB §16):

1. Inicio (Home)
2. Vehículos
3. **+** (center FAB-style primary circle — quick add: expense, fuel, income)
4. Pendientes
5. Perfil

Active item: brand primary. Inactive: secondary text / muted icon.

#### Web — sidebar

- Dark vertical panel (`#0F172A` family)
- Wordmark for dark backgrounds at the top (`assets/logo-wordmark-dark.png`), without a plate
- “Registrar algo” in white with blue text, as on the Inicio banner, so it is not mistaken for the active item
- Primary nav (KB §16): Inicio, Mis vehículos, Pendientes (red count = Vencido + Por vencer), Conductores, Ayuda
- Footer of sidebar: the user's avatar and name only (a link to Perfil, no extra caption), then Cerrar sesión
- Active item: brand primary highlight; inactive: light muted labels

### 6.9 Help tip (ⓘ) and "⋯" menu

- **Help tip:** a small ⓘ next to any word or figure that may confuse, across the whole app (KB §16.1). Hover, keyboard focus or a tap shows 1–2 plain sentences in a dark bubble, which closes as soon as the mouse or the focus leaves; the touch area is 44px even though the icon is small. Never legal advice. Classes: `.help-tip` (`.is-end` near a right edge).
- **"⋯" menu:** secondary and destructive actions of a page (edit, update km, photos, new card, sell or remove; edit or inactivate a person), each destructive one with a confirmation. Class: `.more-menu`.
- **Page header:** list pages (Mis vehículos, Pendientes, Conductores) use the same title size and a one-line subtitle (`.page-header`).

---

### 6.10 Shared components (D-45)

Look here before writing a new one. All in `web/src/shared/components/`.

| Component | For | What changes |
| --- | --- | --- |
| `Badge` | Any small pill with a word | `tone` (success, warning, destructive, neutral), `icon` |
| `Figures/StatusBadge` | Vencido, Por vencer, Al día, Sin datos | `status`, `label` for another wording |
| `PersonAvatar` | Initials of a person | `size` (sm, md, lg, xl) |
| `IconCircle` | Round icon of a card title or a row | `icon`, colours by `className` |
| `Figures/MovementIcon` | The same circle, by kind of movement | `category` |
| `ListRow` | Row of a list inside a card | Title, detail and what goes on the right |
| `DocumentCard` | A document of a vehicle or a person | Main fact, badge, detail, buttons |
| `DocumentImagesDialog` | Front and back of a document | Title and the two images |
| `Notice` | Message inside a form or dialog | `tone` (warning, destructive) |
| `ConfirmDialog` | "Are you sure?" before ending or removing | Texts and action |

Names of pending items come from `useUpcomingTitle`; month names from `formatMonthName`, `formatPreviousMonthName` and `formatMonthOfDate`.

## 7. Screen patterns

Compose screens from the components above. Do not invent parallel layouts for the same jobs.

### 7.1 Mobile — vehicle / home dashboard

Typical stack (top → bottom):

1. Greeting or vehicle header
2. Vehicle summary card (photo + plate + km + consumption)
3. Row or stack of metric cards (monthly expense, utility / profit)
4. Reminders card (SOAT, tecnomecánica, taxes)
5. Optional recent transactions or mini chart
6. Bottom navigation always present

**UX principle (from product DDS):** recording a fuel fill or expense should take under ~15 seconds. Prefer primary actions and the center **+** for capture; keep forms short.

### 7.2 Web — main panel

Typical layout:

1. Dark sidebar (section 6.8)
2. Content on `color.surface.page`
3. Greeting (e.g. “Hola, Steven”) + current month context
4. Three KPI cards in a row (e.g. monthly expense, fuel total, estimated profit)
5. Secondary row: category chart (donut or bars) + vehicle list cards
6. Side column or panel: upcoming reminders

Same data model as mobile; web is denser and report-oriented.

```mermaid
flowchart LR
  subgraph tokens [Tokens]
    Color[Color]
    Type[Typography]
    Space[Spacing conventions]
  end
  subgraph components [Components]
    Btn[Buttons]
    Field[Fields]
    Card[Cards]
    Nav[Navigation]
    Chart[Charts]
  end
  subgraph surfaces [Surfaces]
    Mobile[Mobile dashboard]
    Web[Web main panel]
  end
  tokens --> components
  components --> surfaces
```

---

## 8. How to organize implementation later

Guidance only — this repository may not contain these folders yet. When UI code is added, keep web and mobile aligned on **token names**, even if file trees differ.

### Suggested token names

```
color.brand.primary
color.brand.secondary
color.text.primary
color.text.secondary
color.border.default
color.surface.page
color.surface.card
color.semantic.success
color.semantic.warning
color.semantic.error
color.semantic.info
font.family.sans
font.size.h1 | h2 | h3 | body | caption | button | number
font.lineHeight.*   (matching the scale above)
radius.card | radius.control | radius.pill
space.unit          (8)
```

Dark theme overrides the surface, brand primary, and secondary text tokens listed in section 3.2.

### Suggested package layout (monorepo)

```
packages/ui/                 # or apps/web + apps/mobile shared package
  tokens/
    colors.ts
    typography.ts
    spacing.ts
  components/
    button/
    field/
    card/
    badge/
    chip/
    chart/
    navigation/
  icons/
```

- **Next.js:** CSS variables or Tailwind theme extension mapped 1:1 to these tokens.
- **React Native:** theme object with the same keys; Inter loaded via expo-font or equivalent.
- Prefer a shared TypeScript package for token constants so hex values are never duplicated by hand.

### Theming

- Default export / default class: **light**.
- Dark: swap token set; components stay the same.
- Sidebar on web may remain dark in light mode (board pattern).

---

## 9. Do and don’t

### Do

- Use Inter and the printed type scale for all product UI.
- Use brand primary for the main interactive chrome.
- Use semantic colors only for meaning (profit, loss, due, verified, error).
- Keep Spanish product labels consistent with the board and DDS.
- Format COP with the Number style for KPIs.
- Keep icons line-style and charts’ category colors stable.
- Limit each view to a single primary button when possible.

### Don’t

- Add a second brand blue or a decorative rainbow unrelated to semantics.
- Use error red for neutral decoration.
- Mix filled and outline button styles randomly on the same hierarchy level.
- Recreate one-off card styles that diverge from vehicle / metric / reminder patterns.
- Hard-code hex values in random components once tokens exist — import tokens.
- Treat spacing/radius conventions as sacred pixel-perfect board measurements; update them together if design revises the board.

---

## 10. Reference assets

| Asset | Path |
| --- | --- |
| Visual design board | [`docs/design/design-system.png`](design-system.png) |
| Living design system (HTML/CSS) | [`docs/design/design-system/index.html`](design-system/index.html) |
| Screenshots of the app, with invented data (README) | [`docs/design/screenshots/`](screenshots/) |
| Screen mockups (static HTML/CSS, for review and screenshots) | [`docs/design/wireframes/`](wireframes/) |
| Product (domain truth) | [`docs/context/knowledge-base/carledger.md`](../context/knowledge-base/carledger.md) |
| This specification | [`docs/design/DESIGN.md`](DESIGN.md) |

When the board and this file disagree on a **printed** value (hex, type size), update this file to match the board. When only conventions are involved, update both the convention table and any implemented theme in the same change.
