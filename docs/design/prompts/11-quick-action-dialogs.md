# Diálogos rápidos: tanqueo, gasto, ingreso, mantenimiento, excepción de cuota

Opened from the center **+** on mobile or from Inicio/vehicle detail on desktop (KB §16, §7.1, §8.1, §7.3). Each must be fast to fill — recording a fuel fill or expense should take under ~15 seconds (KB §3, §7.1): at most 2-3 required fields, the rest folded under "Agregar detalles".

## Tanqueo (fuel log) — Mobile bottom sheet (390×844)

```
Design a mobile web screen (390x844) showing a bottom sheet modal (slides up, covering about 70% of the screen, rounded top corners 20px, white, soft shadow, a small gray drag handle bar centered at top) over a dimmed "CarLedger" background. Inter font.

Sheet header: title "Registrar tanqueo" bold 20px, a close "X" icon top-right.

Vehicle selector chip at top: small car icon + "Toyota Corolla · ABC-123" with a chevron to change vehicle.

Form (large, simple, numeric keypad implied by big centered amount style):
- "¿Cuánto pagaste?" with a big centered "$" prefixed numeric field, placeholder "0"
- "¿Cuánto echaste?" numeric field with a unit toggle pill "Galones" (selectable: Galones / m³ / kWh)
- "Kilometraje" numeric field, prefilled with the last known value "48.320" in gray, editable
- A toggle row "¿Llenaste el tanque?" with a switch, ON by default (brand blue)
- A collapsed text link "Agregar detalles (fecha, estación, foto, conductor) ⌄"

Bottom: full-width primary button "Guardar tanqueo" filled brand blue with a check icon, rounded 12px.

Minimal, fast, big touch targets, numeric-first.
```

## Gasto (expense) — Mobile bottom sheet (390×844)

```
Design a mobile web screen (390x844), bottom sheet modal (rounded top 20px, white, drag handle) over a dimmed background, "CarLedger", Inter font.

Header: "Registrar gasto" bold 20px, close "X".

Vehicle chip: "Chevrolet NHR · TLM-302" with chevron.

Form:
- "¿Qué fue?" a select/autocomplete field with a receipt icon, placeholder "Elige o escribe un concepto" (examples shown as suggestion chips below: "Peajes", "Parqueadero", "Multas")
- "¿Cuánto fue?" big centered "$" numeric field
- Collapsed link "Agregar detalles (fecha, kilometraje, proveedor, nota, foto, conductor) ⌄"

Bottom: full-width primary button "Guardar gasto" filled brand blue, rounded 12px.
```

## Ingreso (income) — Desktop modal (1440×900 background, centered modal ~560px wide)

```
Design a desktop web screen (1440x900) for "CarLedger" showing a centered modal dialog (white, rounded 16px, soft shadow, ~560px wide) over a dimmed blurred background of the vehicle detail page. Inter font.

Modal header: title "Registrar ingreso" bold 20px, close "X" top-right, a vehicle chip "Toyota Corolla · ABC-123" below the title.

Form, single column, generous spacing:
- "¿Cuánto te entró?" big "$" numeric field
- "¿De qué fue?" a set of selectable pill options: "Producido del día", "Viaje o flete", "Alquiler por días", "Préstamo ocasional", "Otro" — "Producido del día" selected (filled brand blue)
- If "Alquiler por días" were selected, show two date fields "Desde" / "Hasta" (describe them as present but grayed/optional since another option is selected)
- A collapsed link "Agregar detalles (fecha, conductor o cliente, kilometraje, nota) ⌄"

Footer: a text button "Cancelar" (gray, left) and a primary button "Guardar ingreso" (filled brand blue, right) with a check icon.
```

## Mantenimiento — Desktop modal (1440×900 background, centered modal ~640px wide)

```
Design a desktop web screen (1440x900) for "CarLedger" showing a centered modal dialog (white, rounded 16px, soft shadow, ~640px wide) over a dimmed background of the vehicle detail page. Inter font.

Modal header: "Registrar mantenimiento" bold 20px, close "X", vehicle chip "Toyota Corolla · ABC-123".

Form:
- "¿Qué se le hizo?" a multi-select set of chips with small icons: "Cambio de aceite" (selected, filled), "Filtro de aire", "Frenos", "Llantas", "Otro" — allow multiple selection visually (2 chips filled)
- "¿Cuánto costó?" big "$" numeric field
- "Kilometraje" numeric field prefilled "48.320"
- A toggle "¿Fue por una falla?" with two options "Preventivo" (selected, default) / "Correctivo"
- Collapsed link "Agregar detalles (fecha, taller, repuestos y mano de obra, tiempo en el taller, nota o factura) ⌄"

Footer: "Cancelar" text button and primary button "Guardar mantenimiento" filled brand blue with a wrench-check icon.
```

## Excepción de cuota (fixed-quota exception) — Mobile bottom sheet (390×844)

```
Design a mobile web screen (390x844), a compact bottom sheet modal (rounded top 20px, white, drag handle, about 45% of screen height since this is a very short interaction) over a dimmed background, "CarLedger", Inter font.

Header: "Carlos · cuota de hoy" bold 18px, close "X". Subtext gray: "Entrega diaria · $90.000".

Four large pill-style option buttons, stacked or in a 2x2 grid, each with an icon:
- "No se pagó" (outline, warning amber icon)
- "Pago parcial" (outline, with a small "$" icon) — shown selected/focused with a brand-blue border and an inline amount field appearing below it ("¿Cuánto pagó?" numeric field)
- "No aplica" (outline, calendar-off icon) with small caption "Descanso, taller, festivo..."
- "Abono" (outline, down-arrow-on-wallet icon) with caption "Pago de lo que debía"

Bottom: full-width primary button "Guardar" filled brand blue, rounded 12px.

Extremely fast to use — one tap plus, at most, one amount field.
```
