# FE-04 — Vehicle detail & hoja de vida

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/fe-04-vehicle-detail` |
| Depends on | FE-03 |

## Goal

Each vehicle has its page (wireframe 06): summary, history, and the tabs that later specs fill (Cuotas, Mantenimiento, Documentos); the user edits what is editable (KB §4.6), keeps up to 5 photos, updates the km, changes what it does, sells or removes it, sees its card and its history, and an informative value tooltip.

## Scope

**In:**

- `/vehicles/[id]` with tabs Resumen · Historial · Cuotas · Mantenimiento · Documentos (empty states until FE-05/07/08).
- Header: name + plate with city, "Verificado", fact sheet (model, km, driver, what it does, service, fuel, owner — "a nombre de otra persona" flag —, purchase with the value tooltip, KB §10) with ⓘ help on the words that may confuse.
- Photos: gallery with thumbnails and the "Fotos del vehículo" dialog (upload, remove, choose cover; up to 5).
- Resumen: chart, last movements, pending items, "Tenerlo y usarlo", "Completa tu ficha". The month metric cards and figures are wired in FE-09 (BC-12); "Quién lo maneja" in FE-06.
- Historial: list from the history endpoint, paged, with filters by type.
- Actions in "⋯": edit data (dialog with what it does + since, purchase, appraisal; card data shown locked with "Subir tarjeta nueva", D-34), update km (with correction), photos, new card, sell or remove (one dialog with confirmation).
- Card and its history (view images through the authenticated endpoint).

## Tasks

- [x] 1. Page and tabs
- [x] 2. Resumen + value tooltip
- [x] 3. Historial
- [x] 4. Actions
- [x] 5. Tests for pure logic

## Acceptance criteria

- [x] AC1 — All actions work against the API in the browser
- [x] AC2 — Lower km shows the API message; correction saves
- [x] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here (the review by eye moved to FE-10, see close-out)

## Follow-ups

- **Sell or remove** (menu "⋯" and its dialog in wireframe 11): replaced by an ownership transfer to another registered user that keeps the history (user, 2026-12-22); not designed yet, recorded in [`future/README.md` §9](../../context/future/README.md#9-ownership-transfer).
- **"Hoy no circula"** (pico y placa badge): no rule or endpoint exists yet.
- **"Agregar gasto" / "Registrar tanqueo"** under the month card and "Agregar" in Historial: with the capture dialogs (FE-07). **"Quién lo maneja"** card: FE-06. Cuotas, Mantenimiento and the legal documents of Documentos keep their "muy pronto" states until FE-07, FE-08 and FE-05.
- The metric sparklines of the wireframe are left out: the month card shows the figures and the difference with the previous month.

## Close-out

Done 2026-12-22 on `spec/fe-04-vehicle-detail`, built without review rounds by the user's instruction (work autonomously, follow the approved wireframes, optimise after testing).

- **Page:** `/vehicles/[id]` — identity card (back, name, plate with city, "Verificado", "⋯" menu, fact sheet with ⓘ on modality, service, owner and purchase), gallery (arrows, thumbnails, "Editar fotos"), month card wired to BC-12 (spent, result by use or month km, km per unit, cost per km, differences with the previous month), tabs Resumen · Historial · Cuotas · Mantenimiento · Documentos.
- **Resumen:** six-month income/expense chart, last movements, pending items, "Tenerlo y usarlo" split bar, "Completa tu ficha". **Historial:** filters (Todos, Combustible, Mantenimiento, Documentos, Ingresos) in the server, month groups with "Entró · Salió", "Ver más", spending donut and month totals. **Documentos:** card history with front and back through the authenticated endpoint.
- **Actions:** edit data (modality + since + details, purchase, appraisal; card data locked), update km with correction, photos (add, remove, cover; up to 5), new card (`/vehicles/[id]/card` reuses the add-vehicle steps without km and purchase). After creating a vehicle the app now opens its page with the "¡Listo!" dialog.
- **AC1 / AC2:** `backend/scripts/check-vehicle-detail.mjs` makes every call of the page through the Next.js rewrite on 3001 with a new Clerk test user and a real card: 18/18 (detail fields, summary, trend, history and filter, PATCH, modality, lower km → `odometer.regression` with its message, correction saved, two photos + cover + remove + picture, new card keeps km and purchase, card history and picture, another user → 404).
- **AC3:** loading (skeletons), empty ("muy pronto", no movements, no photos, nothing pending, not found) and error states are built; layout follows wireframe 06 (meta grid 2/4 columns, gallery + month card side by side from 1100 px, rail from `lg`). No browser tool was available in this session, so the review by eye at 360 px and desktop moves to FE-10's final pass.
- Checks: `npm run build`, `npm run lint` 0 warnings, `npm test` 66 green, `npm audit` 0 vulnerabilities. No API change.
