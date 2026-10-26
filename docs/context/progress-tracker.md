# Progress tracker

Actualizar al cerrar cada spec o gate. Fuente: [`docs/carledger-diseno-final.md`](../carledger-diseno-final.md). Secuencia: [`build-plan.md`](build-plan.md).

**Fases:** 1 · 2 · 3 · 4 (sin subfases).

## Estado actual

**Fase activa:** Fase **1** — implementación web cerrada en rama; pendiente Gate / migraciones en DB.  
**Siguiente:** Gate Fase 1 (AT diseño §16); luego mobile-ui o Fase 2.  
**Móvil:** contrato ws 16–18 listo; UI móvil no iniciada.  
**Código:** `feature/12-consolidation` — núcleo→ampliación (API+UI); builds verdes.

## Progreso definición

- [x] Diseño final como fuente
- [x] DDS / contexto alineados a Fase 1 única
- [x] Specs Fase 1 unificados (ws 01–27, ui 01–25, mobile 01–10)
- [x] Sin carpetas fase-1a / fase-1b

## web-services — Fase 1

| Spec | Estado |
| --- | --- |
| 01–04, 09 | Hecho |
| 03, 05–08, 10 | Hecho (conceptos, gastos, fuel PUT, incomes nullable, pending_items, dashboard/movements) |
| 11–15 | Hecho (reference/Redis, webhook, JIT, reingreso, C2) |
| 16–18 | Hecho (members + IVehicleAccessService; providers; fuel station fields parcial) |
| 19 | Hecho (fleets) |
| 20–27 | Hecho API (pólizas, eventos, schedules, annual-cost, planes, imports, ficha campos; migración `Phase1ExpansionB05ToB12`) |

## web-ui — Fase 1

| Spec | Estado |
| --- | --- |
| 01–16 | Hecho (auth, C2 onboarding/sidebar, glosario, lista/detalle/alta, capturas, pendientes, Home `/dashboard`, a11y, estado reglamentario, miembros, proveedores, tanqueo estación) |
| 17 | Hecho (flotas) |
| 18–21 | Hecho (pólizas, eventos, schedules, costo anual en detalle) |
| 22–25 | Hecho con shells (plan, salud, importación, ficha compradores) |

## mobile-ui — Fase 1

01–10 abiertos; contrato API 16–18 listo; implementar tras Gate web.

## Fase 2+

Specs con deltas del diseño; cero código. Tras Gate Fase 1.

## Preguntas abiertas

- ¿Quién mantiene el catálogo más allá del seed Colombia?

## Decisiones

- Fases solo 1–4; IDs UX/B/F1 del diseño = trabajo interno.
- Cobro: D-16 (gratis hasta Fase 4; suscripción desde 4.º vehículo).
- Clerk; sin auth-service; sin Insights Express/BFF.
- Pendientes (`pending_items`) reemplazan reminders/recurring.
- Móvil tras ws 16–18.
