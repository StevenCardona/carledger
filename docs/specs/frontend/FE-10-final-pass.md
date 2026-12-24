# FE-10 — Final pass with real users

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/fe-10-final-pass` |
| Depends on | FE-09, BC-13 |

## Goal

The app is checked with the people it is for: at least five owners or drivers (several aged 50+, different vehicle types) complete the main tasks without help; accessibility, mobile behaviour, copy and empty states are polished from what they show us.

## Scope

**In:**

- "Borrar mi cuenta" in the profile with its confirmation dialog (wireframe 09, BC-13 endpoint).
- Usability sessions: sign up, add a vehicle with the card, set a fixed quota, record fuel and a maintenance, find what is pending, understand a word through its ⓘ help.
- Accessibility review (contrast, text sizes, touch targets, keyboard, screen-reader labels).
- Copy review against KB §14 and the glossary; tone with real users.
- Performance on a low-end Android phone.
- Fixes found.

## Tasks

To refine with the user before it starts (who the testers are and where).
- [ ] Review by eye at 360 px and desktop the screens built without a browser check (FE-04 vehicle page and new card, FE-05 Documentos and payment dialog, FE-06 Conductores, person page and "Quién lo maneja"; FE-07 capture dialogs, global "+", Cuotas tab and the person's quota page; FE-08 Mantenimiento tab and its dialogs; FE-09 Inicio, Pendientes with each action, the vehicle cards' figures and tag, the tip and Ayuda)
- [ ] Time a fuel log from the global "+" and from Historial: ≤ 3 taps after the dialog opens (FE-07 AC1)
- [ ] Upload a real driving licence on a person and check that its categories and due dates fill in (FE-06 AC2)

## Acceptance criteria

- [ ] AC1 — 4 of 5 testers aged 50+ complete the main tasks unaided (notes in the close-out)
- [ ] AC2 — No accessibility issue of KB §14 open
- [ ] AC3 — `npm run build`, lint, tests, audit green

## Follow-ups

- **To decide (KB §14 vs DESIGN):** KB asks secondary text ≥ 14 px, but DESIGN's approved badges are 12 px (`.badge`) and so are the bottom bar labels; kept as designed until the user decides.
- Photo dots on the vehicle cards are 24 px; on a phone the target is smaller than 44 px. Options: bigger dots or tap left / right half of the photo.
- "Quitar" a driver ends the assignment at once (history is kept, it can be assigned again); KB §14 asks destructive actions in "⋯" with confirmation. Decide if ending an assignment counts as destructive.

## Close-out

**Accessibility pass by code (AC2, 2026-12-23):** checked every screen against KB §14 and DESIGN §4.

- Contrast (computed from the tokens): white text on the bright success / warning / error fills was 2.2–3.8:1 → quota day squares use the soft fill and dark text (as wireframe 07b), the menu badge and the finished wizard step use the dark shades (≥ 5:1); initials on the soft blue use the darker blue (≥ 4.5:1). Body, muted and coloured texts on their backgrounds were already ≥ 4.5:1.
- Touch targets: small buttons and small icon buttons grow to 44 px on touch screens (`pointer-coarse`); with a mouse they keep DESIGN's 36 px.
- Glossary: "Rendimiento" → "Km por galón", "Te costó" → "Costo neto", "Licencia de conducción" → "Pase o licencia" in short labels.
- Ganancia / Pérdida with word and colour: the Inicio "Resultado" card now says the word.
- Already right: numeric keyboard on every amount and km (`inputMode`), one column in forms, money format, no internal values on screen.
- Still open for AC2: the items in Follow-ups and the check in a real browser with a screen reader.
