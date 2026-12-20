# FE-04 — Vehicle detail & hoja de vida

| Field | Value |
| --- | --- |
| Status | Draft |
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

- [ ] 1. Page and tabs
- [ ] 2. Resumen + value tooltip
- [ ] 3. Historial
- [ ] 4. Actions
- [ ] 5. Tests for pure logic

## Acceptance criteria

- [ ] AC1 — All actions work against the API in the browser
- [ ] AC2 — Lower km shows the API message; correction saves
- [ ] AC3 — Checked at 360 px and desktop; matches its FE-00 wireframes; loading, empty and error states designed here

## Follow-ups

## Close-out
