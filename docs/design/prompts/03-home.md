# Inicio

Route: `/`. Monthly summary across all vehicles, what's coming up, who owes/who is owed, and the vehicle list (KB §16, §10, §11, §7.3). This is the single-owner dashboard — no "flota"/fleet language, no role picker.

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger" home/dashboard. Light background #F8FAFC, Inter font, bottom tab bar visible.

Top header: "Hola, Steven 👋" bold 20px (#0F172A), small caption below "Junio 2026" with a small calendar icon and chevron to change month. A bell/notification icon top-right with a small red dot badge.

Below, a horizontal-scroll row of 2 KPI cards (white, rounded 16px, soft shadow, ~160px wide each):
- Card 1: label "Gasto del mes" (gray caption), big bold number "$482.750" (Number style), small trend caption "↑ 8% vs. mayo" in red/error if it's an increase in spending
- Card 2: label "Ganancia del mes" (gray caption), big bold green number "+$1.250.000", trend caption "↑ 18% vs. mayo" in green with an up arrow

Below: a "Lo que viene" card (white, rounded, soft shadow): section title "Lo que viene" bold, a "Ver todo →" link in brand blue top-right; 2-3 rows each with an icon (shield for SOAT, wrench for maintenance), a label ("SOAT · Toyota Corolla · ABC123"), and a small pill badge: amber "Por vencer · 12 días" or red "Vencido".

Below: a "Te deben / Debes" card: title "Saldos" bold; two rows: "Carlos te debe" with amount "$180.000" in dark text and small caption "(2 días)"; "Le debes a Cootaxi" with amount "$250.000".

Below: section "Mis vehículos" bold, "Ver todos →" link; a horizontal scroll of 2 vehicle summary cards (white rounded cards) each with: small rounded vehicle photo placeholder, title "Toyota Corolla · ABC123", caption row with a speedometer icon "48.320 km" and a fuel icon "12,5 km/galón".

Bottom: a 5-item bottom navigation bar on a white bar with top border: "Inicio" (active, brand blue icon+label), "Vehículos", a raised circular center "+" button in brand blue (quick add), "Lo que viene", "Perfil" — inactive items in gray.

Warm and clear, no corporate jargon, large legible numbers, money never shown with a space after "$".
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger" home dashboard, two-pane layout.

Left: a fixed dark navy sidebar (#0F172A family, ~260px wide). Top: logo mark + "CarLedger" wordmark in white. Below, a vertical nav list with icons and labels in light gray, active item "Inicio" highlighted with a brand-blue rounded background and white text: Inicio, Mis vehículos, Lo que viene, Conductores, Ayuda. Bottom of sidebar: "Configuración" and "Cerrar sesión" in muted light gray.

Right content area, background #F8FAFC, padding 24px:
- Top bar: greeting "Hola, Steven 👋" bold 24px, subtext gray "Aquí tienes el resumen de tus vehículos este mes."; on the right, a month selector pill "Junio 2026" with chevron, and a bell icon with a small red badge.
- Row of 3 KPI cards (white, rounded 16px, soft shadow, equal width): "Gasto del mes" "$482.750" with trend caption; "Ganancia del mes" "+$1.250.000" in green with up arrow and trend caption; "Te deben / Debes" showing two compact lines "Te deben $180.000" (green) and "Debes $250.000" (neutral/red), each as Number-style figures.
- Two-column row below: left column ~60% width, a "Mis vehículos" card listing 2-3 compact vehicle rows (small photo, "Toyota Corolla · ABC123", km, km/galón, a small status pill like "SOAT vence en 12 días" in amber) with a "Ver todos →" link top-right of the card; right column ~40% width, a "Lo que viene" card with a vertical list of 3 rows (icon, label, amber/red/green pill with days remaining) and a "Ver todo →" link.

Inter font, rounded 12-16px cards, soft low shadows, brand blue #2563EB for primary/active elements, semantic green/amber/red only for meaning. No "Administrador" role badge, no fleet grouping — this is one person's own vehicles.
```
