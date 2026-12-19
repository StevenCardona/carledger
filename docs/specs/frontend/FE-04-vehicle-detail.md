# FE-04 — Vehicle detail & hoja de vida

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-04-vehicle-detail` |
| Depends on | FE-03 |

## Goal

Each vehicle has its page: summary, history, and the tabs that later specs fill (Cuotas, Mantenimiento, Papeles); the user edits optional data, updates the km, changes what it does, sells or removes it, sees its card and its history, and an informative value tooltip.

## Scope

**In:**

- `/vehicles/[id]` with tabs Resumen · Historial · Cuotas · Mantenimiento · Papeles (empty states until FE-05/07/08).
- Resumen: name + plate, km, what it does, "a nombre de otra persona" flag, "Completa tu ficha" card, value tooltip (KB §10).
- Historial: list from the history endpoint, paged, with filters by type.
- Actions in "⋯": edit details, update km (with correction), change what it does, new card, sell, remove (confirmations).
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
- [ ] AC3 — Checked at 360 px and desktop; FE-00 states respected

## Follow-ups

## Close-out
