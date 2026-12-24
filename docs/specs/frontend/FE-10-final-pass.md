# FE-10 — Final pass with real users

| Field | Value |
| --- | --- |
| Status | Draft |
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

## Close-out
