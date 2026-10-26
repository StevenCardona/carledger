# Estado actual — CarLedger

Fuente de producto: [`carledger-diseno-final.md`](carledger-diseno-final.md). Fases: **1 · 2 · 3 · 4**.

**Rama:** `feature/12-consolidation`.  
**Fecha de esta foto:** 2026-10-25.

## Foto de hoy

| Área | Estado |
| --- | --- |
| web-services | Fase 1 en código (`api/v1`); migraciones Phase1 núcleo → plataforma → ampliación |
| web-ui | Núcleo y ampliación operativa; shells en ficha para plan / salud / import / ficha compradores |
| Móvil | Specs listos; código cero; contrato API 16–18 publicado |
| Fase 2+ | Specs e índices; cero código |

**Siguiente:** Gate Fase 1 (aceptación AT diseño §16; aplicar migraciones en entornos). Luego `mobile-ui` o Fase 2. Ver [`build-plan.md`](context/build-plan.md) y [`progress-tracker.md`](context/progress-tracker.md).

---

## web-services

API bajo `api/v1`. Modelo actual: `pending_items` (tablas legacy `reminders` / `recurring_costs` eliminadas). Migraciones relevantes: `Phase1Nucleus`, `Phase1PlatformF101ToF107`, `Phase1ExpansionB05ToB12`.

### Hecho

| Specs | Capacidad |
| --- | --- |
| 01–04, 09 | Fundación, usuario `GET/PUT /users/me`, catálogo, vehículos (CRUD, odometer, summary, soft-delete con reason), adjuntos |
| 05–08 | Gastos con `conceptCode`; combustible con PUT; ingresos; pendientes (upcoming, complete) |
| 10–12, 14–15 | `GET /dashboard`, `/movements`; referencia + Redis; webhook Clerk; reingreso soft-delete; consentimientos agregados |
| 16, 18–23, 25 | Miembros e invitaciones; tanqueo con estación; flotas; pólizas; eventos; income schedules; `GET .../annual-cost`; salud en summary |

### Parcial

| Spec | Qué hay | Qué falta |
| --- | --- | --- |
| 13 JIT | Alta/reactivación en `users/me` y webhook | Rutas de negocio exigen perfil completo (sin JIT inline) |
| 17 Proveedores | Listar y crear (dedupe por nombre) | Merge / edición admin |
| 24 Plan mantenimiento | Admin crea planes; sugerencias + accept | CRUD de planes para el usuario |
| 26 Importación | Preview CSV + confirm | Listado / GET de import por id |
| 27 Ficha compradores | Campos en create/update/get de vehículo | Recurso o endpoint dedicado |

Sin suite de tests automatizados en el repo.

---

## web-ui

Rutas: `/` (Home), `/vehicles`, `/vehicles/new`, `/vehicles/[id]` (+ edit), `/pendientes`, `/fleets`, `/onboarding`, `/sign-in` · `/sign-up`, `/invitations/[token]/accept`. Capturas de gasto/tanqueo/ingreso vía diálogo en el detalle (`?action=`).

### Hecho

| Specs | Capacidad |
| --- | --- |
| 01–02 | Clerk; onboarding (ciudad, C1); gate de perfil; C2 en sidebar |
| 03–06 | Glosario y format COP; lista; detalle (resumen, historial, pendientes, ficha); alta en una pantalla |
| 07–10 | Gasto, tanqueo, ingreso; pendientes globales y por vehículo |
| 11–16, 21 | Home con dashboard; formularios/a11y; estado reglamentario; miembros; proveedores en captura; estación; reserva anual |

### Parcial

| Spec | Qué hay | Qué falta |
| --- | --- | --- |
| 17 Flotas | Crear y borrar | Renombrar / reasignar vehículos; filtro Home por flota |
| 18 Pólizas | Listar y crear en ficha | Editar / borrar |
| 19 Eventos | Listar y crear en ficha | Editar / borrar |
| 20 Ingresos repetidos | “Se repite” al crear; detener schedule | Editar campos del schedule |

### Shells (UI estática en ficha)

Specs **22–25**: plan de mantenimiento, salud del vehículo, importación histórica, ficha para compradores. El API ya cubre parte (sugerencias, health en summary, import preview/confirm, campos de ficha); la UI aún no los consume.

---

## Fuera de web

- **mobile-ui:** specs 01–10; implementar tras Gate y contrato 16–18.
- **Fases 2–4:** solo documentación.

## Preguntas

Abierta: mantenimiento del catálogo más allá del seed Colombia.  
Cerrada: D-16 cobro; Colombia; Clerk; fases solo 1–4; pendientes reemplazan reminders/recurring.
