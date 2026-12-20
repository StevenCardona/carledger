# Mis vehículos

Route: `/vehicles`. List of the user's own vehicles (not a fleet dashboard — up to ~30 vehicles for the largest reference persona, KB §2). Each vehicle shows status chips (`draft`, verified, "a nombre de otra persona"), KPIs per vehicle, filters by type (Moto, Carro, Camión…).

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", "Mis vehículos" list. Light background #F8FAFC, Inter font, bottom tab bar visible.

Top header: back-less title "Mis vehículos" bold 24px, subtext gray "4 vehículos registrados". A circular brand-blue "+" button top-right to add a vehicle.

Below: a horizontal row of filter chips, pill-shaped: "Todos" (selected, filled brand blue, white text), "Moto", "Carro", "Camión" (unselected, white/outline, gray text).

Below: a vertical list of vehicle cards (white, rounded 16px, soft shadow, stacked with spacing):
- Card 1: small rounded photo placeholder on the left; right side: title "Toyota Corolla · ABC123" bold, caption "2020 · Particular · Uso personal"; a status pill "Verificado" (info blue with check icon); below, two small stats "48.320 km" and "12,5 km/galón"; a thin divider; bottom row "Gasto del mes $482.750" left, "Ganancia $1.250.000" in green right.
- Card 2: similar but a moto, with a pill "SOAT vence en 12 días" in amber instead of "Verificado".
- Card 3: a vehicle in `draft` state: photo placeholder with a small "Borrador" gray badge overlay, title "Yamaha · pendiente de verificar", caption "Completa la verificación de la tarjeta para activarlo", a text button "Continuar registro →" in brand blue, no KPIs shown.

At the very bottom, a dashed-border card "Agregar otro vehículo" with a "+" icon centered and small text "Empieza con la foto de la tarjeta".

Bottom: 5-item navigation bar, "Vehículos" tab active in brand blue.
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger" "Mis vehículos", with the dark sidebar (#0F172A, nav: Inicio, Mis vehículos (active, highlighted), Lo que viene, Conductores, Ayuda) on the left.

Content area (#F8FAFC, padding 24px):
- Header row: title "Mis vehículos" bold 24px, subtext gray "4 vehículos registrados"; right side, a primary button "Agregar vehículo" filled brand blue with a "+" icon.
- Filter row: pill chips "Todos (4)" selected filled brand blue, "Carro (2)", "Moto (1)", "Camión (1)" unselected outline; a sort dropdown "Más reciente" aligned right.
- A responsive grid of vehicle cards, 3 per row, white rounded 16px cards with soft shadow:
  - Card A (active, verified): rounded photo area at top with a small plate badge "ABC-123" bottom-left corner of the photo; below, title "Toyota Corolla 2.0 XEi · 2020" bold, caption "Particular · Uso personal"; a status pill "Verificado" (info blue); a thin divider; two-column stats "Gasto mes $482.750" / "Ganancia mes $1.250.000" (green); footer row "48.320 km" and "12,5 km/galón" small gray text with icons; a "Ver detalle →" link bottom-right.
  - Card B (amber alert): same structure but with pill "SOAT vence en 12 días" amber and a small "Renovar" text button next to it.
  - Card C (draft/unverified): photo area with "Borrador" gray badge, title "Yamaha MT-03 · pendiente", a short line "Falta verificar la foto de la tarjeta", a filled secondary button "Continuar registro".
  - Card D (ghost/add card): dashed border, centered "+" icon in a circle, bold text "Agregar nuevo vehículo", small gray caption "Empieza con la foto de la tarjeta", a secondary button "Registrar vehículo".

Inter font, rounded 12-16px cards, soft shadows, brand blue #2563EB primary, semantic colors only for status pills. No "flota" header, no multi-user avatars — one owner.
```
