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


## Close-out

**Accessibility pass by code (AC2, 2026-12-23):** checked every screen against KB §14 and DESIGN §4.

- Contrast (computed from the tokens): white text on the bright success / warning / error fills was 2.2–3.8:1 → quota day squares use the soft fill and dark text (as wireframe 07b), the menu badge and the finished wizard step use the dark shades (≥ 5:1); initials on the soft blue use the darker blue (≥ 4.5:1). Body, muted and coloured texts on their backgrounds were already ≥ 4.5:1.
- Touch targets: small buttons and small icon buttons grow to 44 px on touch screens (`pointer-coarse`); with a mouse they keep DESIGN's 36 px.
- Glossary: "Rendimiento" → "Km por galón", "Te costó" → "Costo neto", "Licencia de conducción" → "Pase o licencia" in short labels.
- Ganancia / Pérdida with word and colour: the Inicio "Resultado" card now says the word.
- Already right: numeric keyboard on every amount and km (`inputMode`), one column in forms, money format, no internal values on screen.
- User decisions (2026-12-23): secondary text at 14 px everywhere, badges and bottom bar labels included (KB §14 wins over DESIGN's 12 px badges); on a vehicle card, tapping the left or right half of the photo changes photo (the dots only show where you are); "Quitar" a driver asks for confirmation.
- Kept small on purpose: the city printed inside the plate graphic.
- Still open for AC2: the check in a real browser with a screen reader.

**Visual review with the user (2026-12-28, D-40):** fixes from using the running app.

- ⓘ help kept reopening: closing it gave the focus back to the icon, and that focus opened it again. It now opens on hover, keyboard focus or tap, and closes when the mouse leaves.
- "Sin movimientos" in red with a fuel log saved: personal use without income has no result (KB §10) and Inicio read that as "no movements". Now "Solo gastos" on the greeting, the card and the ranking.
- The greeting said "No tienes pendientes" when Pendientes had not loaded; now it says nothing about it.
- One plate component with the city; `municipalityName` and `service` added to the dashboard, upcoming and people answers.
- Vehicle card opens the vehicle page; "Verificado" in green; Ayuda all closed; month picker with arrows and a grid; one short line under every figure.
- Forms per D-40 (maintenance: 20 types as icon tiles and the fields beside them); every save or load button shows it is working; cards and dialogs that fail to load offer "Intentar de nuevo" instead of loading forever.
- Phone: the tabs with a side column were 401 px wide on a 360 px screen; now they fit.

Checked in Chrome at 1536×730 and 360 px with a test user, against the API of this branch: ⓘ in and out four times, Tab, Escape and click; every dialog opened, with no text outside its box and the save button visible; "Registrar mantenimiento" without scroll at 1536×730; empty save flags the required fields; "Guardando…" with a 2.5 s delay; failed requests and their retry. The halves of a card photo still change photo and Enter on the name opens the vehicle. A licence photo and a screen reader were not checked in this pass.

**Second review with the user (2026-12-28, D-41):**

- More space in every dialog, and wider ones, so the forms still fit without scroll at 1536×730.
- Explanations moved from under the fields to the ⓘ beside the label: fuel, edit vehicle, fixed quota, change amount, maintenance plan, new vehicle ("Más datos") and onboarding.
- "Registrar tanqueo": the unit is in the label. "Registrar gasto": without the quick concepts.
- Negative amounts in red without "−"; the total of Historial says "Te costó en diciembre" when more went out than came in.
- Phone: the "¿Le cambiaron el tablero?" link was cut and long dialog titles touched the close button; both fixed. "Editar datos" scrolled twice; now only its fields scroll.

Checked in Chrome at 1536×730 and 360 px with a test user: every dialog listed, except the new vehicle form and onboarding, not opened in this pass.

**Third review with the user (2026-12-28, D-42):** Pendientes.

- One row of filters: type chips and the "Estado" menu, which replaces the three status tiles; on the phone the chips scroll sideways and the menu goes below.
- One list per status instead of cards: what, plate, when or how much, and the button. "Cobrar" → "Registrar abono", "Ya lo hice" → "Registrar mantenimiento".
- Small buttons had lost the colour of their label in the whole app: `cn` took `text-caption` for a colour and removed the real one. The type scale is now declared in `lib/utils.ts`, with a test. Other texts that mix a size and a colour now show both, as written.

Checked in Chrome at 1600, 900 and 360 px with the real screen and sample answers of the API, outside the app: filters, "Estado" with one more status, no sideways scroll. Not checked signed in, nor the dialogs each button opens (their code did not change).

**Fourth review with the user (2026-12-28, D-43):** the driver's page.

- "Entregas" takes over the quota card: tap a day, or "Registrar pago". The weeks were drawn from Saturday to Monday, because the API gives the newest day first; now Monday to Saturday. On the phone the dates and the amount of each week were swapped.
- A day whose debt was covered later shows as paid (`applyDebtPayments`, oldest first as in the API).
- "Lo que ha pasado" scrolls inside its card and shows the whole month, not only ten items.
- Vehicles with their cover photo: `coverPhotoId` added to the assignments of `PersonDetail`.
- "* Obligatorio" removed from every form.
- Inicio and the vehicle summary failed with a fixed quota the user pays (its category was not loaded); fixed, with a test.

Checked in Chrome at 1520 and 360 px with the real page and sample answers of the API, outside the app: a day paid, a day owed, the button, and what is sent when saving. Not checked signed in.

**Fifth review with the user (2026-12-28, D-44):** Inicio, Mis vehículos, Pendientes and Ayuda.

- Inicio: tip as a bell, no Pendientes card, bigger donut with its values below, "Lo que te toca pagar" in red with scroll, the month only in the header.
- `coverPhotoId` added to the vehicles of the dashboard summary and of the people list, with tests; photos in the Inicio ranking and in Conductores.
- Pendientes: the "Estado" menu shows each status with its dot, colour and count.
- Mis vehículos: four cards per row on a wide screen; the gaps around the type chips were doubled.
- Short names (`shortenName`) where a person is only mentioned.
- Ayuda: every icon in gray; the closing note under the documents removed.

Checked in Chrome at 1520 and 360 px with the real screens and sample answers of the API, outside the app. Not checked signed in.

**Sixth review with the user (2026-12-28, D-45):** one component for each thing.

- New in `shared/`: `Badge`, `PersonAvatar`, `IconCircle`, `ListRow`, `DocumentCard`, `DocumentImagesDialog`, `Notice`, `ConfirmDialog`, `useUpcomingTitle` and the month names. They replace the copies on every screen (DESIGN §6.10).
- Fixed on the way: the tag of a vehicle card said "te debe" for a quota the user owes; the same person had different initials on two screens; the tabs of the vehicle page showed a tiny vertical scroll bar.
- README with screenshots of the real screens and invented data.

Checked in Chrome at 1440 and 390 px with sample answers of the API, outside the app: Inicio, Mis vehículos, the five tabs of a vehicle, Pendientes, Conductores, a driver and Perfil. Not checked signed in, nor the dialogs to confirm, assign a driver and see a document.

**Proposed, waiting for the user:** one figure card (Inicio and the driver page), one square for the days of a quota, one icon tile, one frame for section cards, one frame for form dialogs, one progress bar.

**Found, not fixed:** a saved "novedad" cannot be corrected or deleted (the API has no route for it).

**Found, not fixed:** signing in with a one-time test link sometimes returned to /sign-in: the first API calls left before the Clerk token was ready, got a 401, and `ApiProvider` signs out on any 401. Not seen with the normal sign-in form, which was not tested.
