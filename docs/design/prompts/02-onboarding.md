# Bienvenida (onboarding)

Route: `/onboarding`. First screen after creating the account: name, city (determines legal rules, KB §6.2), and data consent (KB §15). Then a short, skippable guided tour (3–4 steps) that leads to adding the first vehicle (KB §16.1).

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844), onboarding step for "CarLedger". Light background #F8FAFC, Inter font.

Top: progress dots (3 small dots, first one filled brand blue #2563EB, others light gray) indicating step 1 of 3. A "Saltar" (skip) text link top-right in gray.

Center illustration: a simple, friendly line-style icon or flat illustration of a car with a check mark, in brand blue and green tones, rounded and soft (not photographic).

Below: heading bold 24px "¡Hola! Cuéntanos de ti" (#0F172A). Subtext gray 16px "Esto nos ayuda a calcular bien los papeles de tus vehículos."

Form fields, one per row, rounded border #E2E8F0:
- "¿Cómo te llamas?" text field
- "¿En qué ciudad tienes matriculados tus vehículos?" select field with a location pin icon and chevron
- A checkbox row with small text: "Acepto el tratamiento de mis datos personales según la Ley 1581 de 2012" with a small link "Ver política" in brand blue

Bottom: full-width primary button, brand blue #2563EB, white bold text "Continuar" with a right arrow icon, rounded 12px.

Warm, encouraging, uncluttered. Large tap targets (at least 44px tall fields), text at least 16px — this app is used by many older, non-technical people.
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900), onboarding welcome step for "CarLedger". Centered card layout (max width ~640px) on a soft light gradient background (#EFF6FF to #F8FAFC), no sidebar yet (user has no vehicles).

Top center: CarLedger logo mark + wordmark. Below, 3 step-progress dots, step 1 active in brand blue #2563EB.

Inside a white rounded card (16px, soft shadow, padding ~32px):
- Bold heading 24px "¡Hola! Cuéntanos de ti"
- Gray subtext "Esto nos ayuda a calcular bien los papeles de tus vehículos, según tu ciudad."
- Two-column form row: "¿Cómo te llamas?" text field, "¿En qué ciudad tienes matriculados tus vehículos?" select field with a pin icon and search/chevron
- A short illustrated strip below the fields: 3 small icons in a row representing the upcoming guided tour — a camera icon ("Foto de tu tarjeta"), a car icon ("Tu primer vehículo"), a bell icon ("Recordatorios") — each with a one-line caption underneath in gray caption text
- A consent checkbox with text "Acepto el tratamiento de mis datos personales (Ley 1581 de 2012)" and a small "Ver política" link in brand blue
- Bottom-right: primary button "Continuar" filled brand blue with white bold label and right arrow; a plain text "Saltar por ahora" link to its left in gray

Friendly, reassuring, Inter font, rounded 12-16px corners, generous spacing. Avoid any enterprise/dashboard feel at this stage — it should feel like the very first, calm step of the product.
```
