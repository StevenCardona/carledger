# Detalle del vehículo

Route: `/vehicles/[id]`. Tabs: **Resumen · Historial · Cuotas (si tiene) · Mantenimiento · Papeles** (KB §16). Primary generation below is the "Resumen" tab; two extra prompts cover "Cuotas" (KB §7.3) and "Papeles" (KB §5), since those carry the most CarLedger-specific content.

## Tab: Resumen — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", vehicle detail, "Resumen" tab. Light background #F8FAFC, Inter font, bottom tab bar visible.

Top: back chevron, small breadcrumb-style caption "Mis vehículos /", title "Toyota Corolla · ABC-123" bold 20px, a status pill "Verificado" (info blue, check icon) next to it. A "⋯" menu icon top-right.

Below: a horizontal scroll tab bar: "Resumen" (active, brand-blue underline), "Historial", "Cuotas", "Mantenimiento", "Papeles".

Content:
- A photo banner (rounded, vehicle photo placeholder) with a small overlay caption "2020 · Particular · Uso personal".
- Row of 2 KPI cards: "Gasto del mes" "$482.750" with trend caption; "Ganancia del mes" "+$1.250.000" green with up arrow.
- A horizontal-scroll secondary stats row: "Kilometraje 48.320 km", "Km por galón 12,5", "Costo por km $385".
- "Lo que viene de este vehículo" card: rows "SOAT · Por vencer · 12 días" (amber pill), "Técnico-mecánica · Al día" (green pill).
- "Próximo mantenimiento" card: "Cambio de aceite · te quedan 1.680 km (más o menos el 12 de marzo)" with a thin progress bar showing km used vs. interval.
- "Últimos movimientos" card: 3 rows with category icon, label ("Combustible", "Mantenimiento", "SOAT"), amount right-aligned, date caption below.

Bottom: a floating primary button "+" (circular, brand blue) above the bottom nav bar for quick add (tanqueo/gasto/ingreso/mantenimiento), plus the 5-item nav bar.
```

## Tab: Cuotas — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger", vehicle detail, "Cuotas" tab, with the dark sidebar on the left (Inicio, Mis vehículos (active), Lo que viene, Conductores, Ayuda).

Content area (#F8FAFC): header "Toyota Corolla · ABC-123" with the same tab row as the mobile version, "Cuotas" tab active. A primary button "Nueva cuota fija" top-right.

Below, a summary strip of 2 cards: "Te deben" "$180.000" green, caption "Carlos · 2 días"; "Debes" "$250.000", caption "Cootaxi · 1 mes".

Below, a list of fixed-quota cards (white, rounded, soft shadow), each row showing: a person/avatar initials circle, name "Carlos (conductor)", direction label "Te paga" (green small pill) or "Le pagas" (neutral pill), concept if it's an expense ("Rodamiento"), amount "$90.000", frequency caption "Diario · lunes a sábado", a small saldo line "Debe 2 días · $180.000" in green/red depending on direction, and a "⋯" menu for actions: "Registrar excepción", "Pausar", "Cambiar monto", "Terminar".

One row shown expanded/highlighted as an example of registering an exception: an inline small panel with 4 pill buttons: "No se pagó", "Pago parcial", "No aplica", "Abono" — "No se pagó" selected (filled amber).

Inter font, rounded cards, brand blue primary, green for "te deben/a favor", neutral dark for "debes" (never alarming red unless actually overdue).
```

## Tab: Papeles — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", vehicle detail, "Papeles" tab. Light background #F8FAFC, Inter font.

Top: same header as Resumen tab, tab row with "Papeles" active.

A list of document/obligation cards (white, rounded, soft shadow), each with: a document-type icon (shield for SOAT, clipboard-check for Técnico-mecánica, receipt for Impuesto vehicular), the name in bold, a status pill (green "Al día", amber "Por vencer · 12 días", red "Vencido"), a caption line "Vence 15 jul 2026 · Último pago $620.000", and a small text button "Registrar pago" or "Ver historial".

A separate section lower on the page: "Tarjeta de propiedad" card showing a small thumbnail of the uploaded card photo, "Vigente desde 10 ene 2026" caption, a "Verificado ✓" pill, and a text link "Ver historial de tarjetas →".

Small ⓘ info icons next to unfamiliar terms like "Técnico-mecánica", tappable, matching the KB's in-context help pattern.

Friendly, reassuring, not bureaucratic — colors used only for real status meaning.
```
