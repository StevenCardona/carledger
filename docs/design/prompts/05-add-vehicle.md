# Agregar vehículo

Route: `/vehicles/new`. The mandatory, verified registration-card flow (KB §5.2): photo of the "tarjeta de propiedad" (front + back) → AI reads it and fills the form → user completes only what the card didn't give (plate, type/service, make/line/year, registration city, modality, mileage are the required fields, KB §4.3) → server compares field by field → **differences block creation** until corrected or a new photo is taken → "¿Está a tu nombre?" → verified vehicle. Failure cases: blurry photo, a field the AI couldn't read, AI unavailable (falls back to a draft, nothing is lost).

This is one flow with several steps — generate each step prompt as its own image.

## Step 1 — Capture the card photo (mobile, 390×844)

```
Design a mobile web screen (390x844) for "CarLedger", step 1 of adding a vehicle: capturing the registration card photo. Light background #F8FAFC, Inter font.

Top: a thin progress bar with "Paso 1 de 3" small caption, a back chevron, and title "Agregar vehículo".

Heading bold 20px: "Necesitamos la foto de tu tarjeta de propiedad". Subtext gray 16px: "Así tus cálculos salen con los datos reales de tu vehículo." (warm, reassuring, not legalistic).

Below: two large rounded dashed-border capture tiles stacked vertically, each ~140px tall:
- Tile 1: camera icon centered, label "Foto del frente", small gray caption "Toca para tomar o subir una foto"
- Tile 2: same style, label "Foto del reverso"

Below the tiles, a small tip card (light blue background #EFF6FF, rounded, small info icon): "Consejo: busca buena luz y evita reflejos para que la lectura salga bien a la primera."

Bottom: full-width primary button "Continuar" (disabled/muted gray style since no photo yet) with right arrow, rounded 12px.

Friendly, reassuring, large tap targets, no technical jargon.
```

## Step 2 — Reading / verification differences (mobile, 390×844)

```
Design a mobile web screen (390x844) for "CarLedger", the verification step after the AI reads the registration card and compares it with what the user typed. Light background #F8FAFC, Inter font.

Top: progress "Paso 2 de 3", back chevron, title "Revisemos unos datos".

A warm, non-alarming banner card (soft amber background #FEF3C7, rounded 12px, warning amber #F59E0B left accent bar, a small alert icon): heading "Encontramos una diferencia" bold, body text "En la tarjeta dice modelo 2019 y tú escribiste 2018. ¿Cuál es el correcto?"

Below the banner, two side-by-side choice cards:
- Card "Lo que escribiste": shows "2018" struck through lightly, a secondary outlined button "Corregir mi dato"
- Card "Lo que dice la tarjeta": shows "2019" in bold, a primary filled button "Usar este dato"

Below, a plain text button, centered, with a camera icon: "Tomar otra foto" in brand blue — for when the AI misread due to light or focus.

Footer note in small gray caption: "Mientras haya una diferencia, el vehículo no se crea. No te preocupes, no perdemos lo que ya escribiste."

No "guardar de todos modos" button anywhere on this screen — differences must be resolved, by design.
```

## Step 3 — "¿Está a tu nombre?" (mobile, 390×844)

```
Design a mobile web screen (390x844) for "CarLedger", the ownership question step, right after the card data matches. Light background #F8FAFC, Inter font.

Top: progress "Paso 3 de 3", title "Último paso".

A success banner card (soft green background #DCFCE7, rounded, check icon, success green #22C55E): "¡Los datos coinciden! Tu Toyota Corolla ABC-123 está casi listo."

Heading bold 20px: "¿Este vehículo está a tu nombre?" Subtext gray: "Lo preguntamos para verificar tu identidad, no afecta en nada más."

Two large selectable option cards side by side, rounded 12px, bordered:
- "Sí, está a mi nombre" with a person-check icon
- "No, está a nombre de otra persona" with a document icon

Below (shown as if "Sí" were selected): a short inline note, light blue background, small info icon: "Para confirmarlo necesitamos tu cédula. Se guarda una sola vez en tu perfil."

Bottom: full-width primary button "Guardar vehículo" filled brand blue with a right arrow and a small car check icon, rounded 12px.

Warm, respectful tone — never feels like a legal interrogation.
```

## Step 2b — AI unavailable / draft fallback (mobile, 390×844)

```
Design a mobile web screen (390x844) for "CarLedger", a calm fallback state when the AI reading service is unavailable or slow. Light background #F8FAFC, Inter font.

A centered illustration area: a simple line-style icon of a document with a small clock, in muted blue-gray tones (not alarming, not a red error).

Heading bold 20px, centered: "Estamos leyendo tu tarjeta con calma". Subtext gray, centered: "A veces toma un poco más. Guardamos lo que ya escribiste como borrador y seguimos apenas la lectura esté lista. No se pierde nada."

Below: a summary card (white, rounded, soft shadow) showing what was already entered: "Placa: ABC-123", "Kilometraje: 48.320 km", with a small gray "Borrador" pill badge top-right of the card.

Bottom: a secondary outlined button "Ver mis vehículos" and, below it, a plain text link "Reintentar ahora" in brand blue.

Reassuring, never blaming the user, matches the product voice: "Los errores son nuestros y dicen qué hacer."
```

## Full flow — Desktop (1440×900), form step

```
Design a desktop web screen (1440x900) for "CarLedger", adding a vehicle, the form-completion step (after the card photo was read), with the dark sidebar (#0F172A) on the left (Inicio, Mis vehículos (active), Lo que viene, Conductores, Ayuda).

Content area (#F8FAFC, padding 24px), two-column layout:
- Breadcrumb "Vehículos / Agregar nuevo"; title "Completa los datos de tu vehículo" bold 28px; a step indicator "Paso 2 de 3" as a thin progress bar.
- Left column (~60%): a white rounded card with the form. A highlighted light-blue strip at top: "Leímos tu tarjeta automáticamente ✓ Solo revisa y completa lo que falta." Below, labeled fields in a single column (not cramped two-column, to keep it simple and legible): "Placa" (prefilled "ABC-123" with a small green check), "Tipo de vehículo" as 4 icon-tiles (Moto, Carro, Camioneta, Camión) with "Carro" selected (brand-blue outline), "Marca" select prefilled "Toyota", "Línea o modelo" prefilled "Corolla", "Año" prefilled "2020", "Ciudad de matrícula" select with a pin icon (required, determines legal rules — add a small info ⓘ icon next to the label with a tooltip style callout: "Con esto calculamos el SOAT, el impuesto y la técnico-mecánica de tu ciudad"), "¿A qué se dedica?" select (modalidad) e.g. "Uso personal", "Kilometraje actual" numeric field. Bottom of the card: secondary button "Guardar borrador" and primary button "Continuar" with right arrow.
- Right column (~40%): a live preview card (white, rounded, soft shadow): small label "Vista previa", a vehicle photo placeholder, "Toyota Corolla · ABC-123" bold, "2020 · Particular · Uso personal" caption, and a small note: "Verificaremos estos datos contra tu tarjeta antes de crear el vehículo."

Inter font, rounded 12-16px, soft shadows, brand blue primary. Keep the form to one column so it stays simple for non-technical users — avoid a dense two-column form.
```
