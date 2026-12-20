# Ayuda

Route: `/help`. FAQ in plain language plus "¿qué es cada papel?" per vehicle type (KB §16.1). Supports the first-time guided tour and the in-context ⓘ help icons used across the app. No legal-advice tone — explains what the rule requires and its source, without opining on the user's case (KB §16.1, §3).

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", "Ayuda". Light background #F8FAFC, Inter font, bottom tab bar visible.

Top: title "Ayuda" bold 22px, subtext gray "Preguntas frecuentes y explicaciones de cada papel." A search field below with a magnifying glass icon, placeholder "Busca una pregunta...".

Below: a "Repetir el recorrido guiado" card (light blue background #EFF6FF, rounded, a small compass/play icon, bold text "Repetir el recorrido guiado", a text button "Empezar →").

Below: section "¿Qué es cada papel?" bold, a horizontal scroll of small chips by vehicle type: "Carro", "Moto", "Camión"; below, a list of expandable rows (accordion style, chevron that would rotate when open), each with a document icon and a term: "¿Qué es el SOAT?", "¿Qué es la técnico-mecánica?", "¿Qué es la tarjeta de operación?" — one shown expanded with a short plain-language answer in gray body text: "Es un seguro obligatorio que cubre a las personas heridas en un accidente de tránsito. Se renueva una vez al año."

Below: section "Preguntas frecuentes" bold, more accordion rows: "¿Por qué piden la foto de mi tarjeta?", "¿Qué pasa si mi vehículo no está a mi nombre?", "¿Cómo registro lo que me debe un conductor?".

Friendly, plain language, no legal jargon, large touch targets for accordions (≥44px).
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger", "Ayuda", with the dark sidebar on the left (Inicio, Mis vehículos, Lo que viene, Conductores, Ayuda (active)).

Content area (#F8FAFC, padding 24px), two-column layout:
- Header: title "Ayuda" bold 28px, subtext gray "Preguntas frecuentes y explicaciones de cada papel, en lenguaje sencillo."; a search bar below, full width, rounded, magnifying glass icon, placeholder "Busca una pregunta o un papel...".
- Left column (~65%): section "Preguntas frecuentes" with a list of accordion rows (white rounded card, each row a bordered accordion item): "¿Por qué piden la foto de mi tarjeta?", "¿Qué pasa si mi vehículo no está a mi nombre?", "¿Cómo registro lo que me debe un conductor?", "¿Qué pasa si cambio de conductor?" — the first one expanded showing a short, warm plain-language answer.
- Right column (~35%): a card "Repetir el recorrido guiado" with a compass icon and a button "Empezar"; below it, a card "¿Qué es cada papel?" with type chips (Carro/Moto/Camión) and a short list of document terms with small ⓘ icons: "SOAT", "Técnico-mecánica", "Tarjeta de operación", "Impuesto vehicular" — each row expandable to a 1-2 sentence plain explanation citing where the rule comes from, e.g. "Lo exige el Ministerio de Transporte. Fuente: normativa nacional."

Inter font, rounded cards, calm and reassuring, never implies legal advice — states what the rule requires and its source only.
```
