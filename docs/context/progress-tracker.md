# Progress tracker

Actualizar este archivo al cerrar cada spec. Cualquier agente debe saber qué está hecho, qué sigue y qué quedó abierto.

Specs por fase: `docs/specs/<proyecto>/fase-1/` y `fase-2/`. Índice: [`docs/specs/README.md`](../specs/README.md).

## Estado actual

**Fase:** Fase 1 (MVP) — **incompleta**
**Último cerrado:** `web-services-10` + `web-ui-10` (portal web de dominio cableado a datos reales).
**Siguiente (Fase 1):** `web-services-11` (datos de referencia y caché). Después: Redis diferido (catálogo/summary), webhook Clerk, luego `mobile-ui` 01 → 10.

En el DDS, **Fase 1 = MVP**. El portal web (specs `web-ui` 01–10 y `web-services` 01–10) está cerrado. Falta cerrar backend 11 + Redis/webhook pendientes y todo `mobile-ui`.

Lista y detalle del portal leen solo datos reales (sin samples). `GET /vehicles` expone color, combustible, actividad y `upcomingReminderCount`. Pestañas del detalle cableadas a expenses / fuel-logs / incomes / attachments. Redis cache-aside de catálogo y vehicle-summary diferidos (`docs/pendientes/backend.md`).

Contrato y modelo compartidos: [`docs/context/dominio/`](dominio/).

## Progreso

### Definición (docs)

- [x] Carpetas de proyecto (sin `auth-service`)
- [x] DDS actualizado (Clerk + tres proyectos)
- [x] Contexto compartido y por proyecto
- [x] Specs Fase 1 agrupados en `fase-1/` (web-services, web-ui, mobile-ui)
- [x] Specs Fase 2 redactados (web-services + web-ui); mobile solo índice
- [x] Documento de modelo de datos (`docs/context/dominio/modelo-de-datos.md`)
- [x] Contrato HTTP de dominio (`docs/context/dominio/api.md`)

### web-services — Fase 1

- [x] 01 Fundación de datos (JWT Clerk)
- [x] 02 Modelo de datos y usuario (JIT + `GET`/`PUT /users/me`; webhook → `docs/pendientes/backend.md`)
- [x] 03 Catálogo y clasificación (API + DIVIPOLA; Redis diferido)
- [x] 04 Vehículos y propiedad
- [x] 05 Gastos y mantenimiento
- [x] 06 Combustible
- [x] 07 Ingresos
- [x] 08 Recordatorios
- [x] 09 Adjuntos
- [x] 10 Resumen y cálculos (Redis summary diferido)
- [ ] 11 Datos de referencia y caché

### web-ui — Fase 1

- [x] 01 Autenticación (Clerk)
- [x] 02 Perfil de dominio (gate post-login)
- [x] 03 Lista de vehículos (cableada a `GET /vehicles`; empty = cero del usuario)
- [x] 04 Detalle de vehículo
- [x] 05 Alta y edición de vehículo
- [x] 06 Registrar gasto
- [x] 07 Registrar tanqueo
- [x] 08 Registrar ingreso
- [x] 09 Recordatorios
- [x] 10 Reportes (Home `/`)

### mobile-ui — Fase 1

- [ ] 01 Autenticación (Clerk)
- [ ] 02 Perfil de dominio
- [ ] 03 Lista de vehículos
- [ ] 04 Detalle de vehículo
- [ ] 05 Alta y edición de vehículo
- [ ] 06 Registrar gasto
- [ ] 07 Registrar tanqueo
- [ ] 08 Registrar ingreso
- [ ] 09 Recordatorios
- [ ] 10 Reportes (resumen corto)

### Fase 2

Specs redactados en `docs/specs/web-services/fase-2/` y `docs/specs/web-ui/fase-2/`. Ninguno implementado. No empezar hasta cerrar Fase 1 (salvo pedido explícito).

## Cobertura API ↔ portal (Fase 1)

| Endpoint / grupo | Portal web |
| --- | --- |
| `GET/PUT /users/me` | Onboarding; sin pantalla de cuenta posterior |
| Catálogo | Alta/edición de vehículo + ciudades onboarding |
| Vehículos CRUD + activities | Lista, detalle, wizard, cambio de actividad |
| Expenses / incomes CRUD | Alta, edición, baja en detalle |
| Fuel-logs GET/POST | Alta; baja vía `DELETE /expenses/{id}` |
| Reminders + completar | Pantalla + detalle |
| Recurring-costs GET/POST | Listar y alta; **sin `PUT /recurring-costs/{id}` en UI** |
| Attachments | Foto vehículo, foto gasto, preview |
| Summary | Home `/` + detalle |
| `GET /reference/rules` | Sin implementar (spec 11); sin pantalla admin (correcto) |
| Health / secure | Operativos; sin UI de producto |

## Preguntas abiertas

- ¿Quién mantiene el catálogo de vehículos más allá del seed Colombia (ampliar trims / versiones)?
- ¿Modelo de negocio: gratis con datos como activo, suscripción para flotas, o ambos? (no bloquea el MVP técnico)

## Decisiones de arquitectura

- Tres proyectos independientes: `web-services`, `web-ui`, `mobile-ui`.
- Identidad y sesión: **Clerk**; no hay `auth-service` propio.
- `web-services` solo valida JWT de Clerk (JWKS); no emite ni renueva tokens.
- Perfil de dominio en `users` con `clerk_user_id`; sync MVP = JIT + onboarding (`PUT /users/me`). Webhook Clerk diferido (`docs/pendientes/`).
- Consentimiento Ley 1581: pantalla de onboarding (`web-ui-02` / `mobile-ui-02`), no metadata de Clerk.
- MVP en Colombia: COP, códigos DANE, SOAT / tecnomecánica / pico y placa.
- Ingresos: un registro ligado a la actividad del vehículo. Conductores y repartos fuera de Fase 1.
- Modelo y contrato HTTP viven en `docs/context/dominio/` (compartido por los tres proyectos).
- Pendientes de diseño/validación: `docs/pendientes/backend.md` y `docs/pendientes/frontend.md`.
- Sin monorepo ni paquete compartido entre Next.js y Expo.
- Diseño visual: única fuente `docs/design/design-system.md`; Clerk Appearance usa esos tokens.
- Insights Express y gateway: el DDS los nombra; en esta secuencia de specs, Fase 2 se implementa en `web-services` + `web-ui` (sin servicio Express ni BFF).
- `web-services`: Clean Architecture en seis capas (Common, Domain, Application, Persistence, Infrastructure, Web API); **.NET 8**.
- Casos de uso con interfaz, `ExecuteAsync`, `{Nombre}Input` / `{Nombre}Output`; puertos en Domain y adaptadores en Persistence / Infrastructure.
- Persistencia: `IReadOnlyRepository<T>` (lectura), `IRepository<T>` (mutaciones), `IUnitOfWork` (`SaveChangesAsync`); DI open-generic; sin `DbContext` en Application.
- Migraciones EF Core siempre; Swagger con Swashbuckle (`/swagger`); NuGet por capa en `web-services/library-docs.md`.
- API versionada bajo `/api/v1`; sobre JSON fijo `{ data, messages, statusCode }`.
- Connection string runtime (Neon pooler) vs migraciones (host directo) en `appsettings.Development.local.json`.
- Redis: cache-aside de catálogo diferido (`docs/pendientes/backend.md`); summary en 10; reglas/tarifas en 11. Sin Redis, lectura desde PostgreSQL.
- `GET /vehicles` incluye `monthSummary` del mes en curso (contrato en `api.md`).
- Baja de vehículo: soft delete (`deleted_at`) + `status = inactive`.
- Escritura de reglas de referencia: API key de carga, no rol en `users`.
- Frontends: arquitectura por features; `app/` ligero; `apiAgent` (Axios) + TanStack Query; React Hook Form + Zod; Zustand en `lib/stores`; Lucide para iconos; Tailwind (NativeWind en móvil); shadcn / primitivos; Sonner / toast; ApiProvider + Clerk; `shared/layout`, `shared/guards`; smart/view; código en inglés; estados carga → reintento automático → recarga manual → error.
- UI: esqueleto y estados vacíos primero; **ningún payload de ejemplo en pantallas autenticadas**; luego cableado al API.
- `web-ui`: mobile-first, metadata/SEO en cada página.
- `mobile-ui`: uso a una mano (zona del pulgar, ≥ 44 pt, bottom sheets).

## Skills recomendadas (instalar / crear)

### web-ui (Next.js + Vercel)

- [x] Skill de proyecto `.cursor/skills/clerk-nextjs` (Clerk + Next; complementa plugin Vercel `auth`)
- [x] Skill de proyecto `.cursor/skills/react-best-practices` (calidad React/TSX; complementa plugin Vercel)
- [ ] Si el deploy es Vercel: `vercel-cli` y `deployments-cicd`

### mobile-ui (Expo)

- [ ] Crear Agent Skill del repo (vía `create-skill`): Clerk Expo, NativeWind, uso a una mano, smart/view, TanStack Query + Axios, RHF + Zod

### Repo (ambos)

- [ ] Cursor rule (vía `create-rule`): Lucide único, RHF+Zod, Zustand en `lib/stores`, Clerk + ApiContext, no reintroducir `auth-service`
- [ ] Rule o skill de design system CarLedger (tokens, shadcn, Clerk Appearance)

## Notas de sesión

- `web-services-01` cerrado: solución `CarLedger.WebServices.*` (.NET 8, seis capas), esquema PostgreSQL `core`, soft delete/timestamps/`Money`, JWT Clerk (JWKS), `GET /api/v1/health`, stub `GET /api/v1/secure`, Swagger en Development.
- Entidades de dominio fase 1 + migración `CoreDomainSchema` aplicadas en Neon. Specs reordenados: `02` = modelo/usuario; catálogo pasa a `03`; web-ui/mobile-ui `02` = perfil de dominio.
- `DemoDataSeeder` (Steven Cardona / Clerk, Swift Dzire + CB 160) idempotente en Development (`Seed:DemoData`).
- `web-ui-01` cerrado: Clerk, layout partido, `proxy.ts`, `AppShell`, `ApiContext`. Consentimiento Ley 1581 en `web-ui-02`.
- Eliminado `auth-service`. Identidad = Clerk.
- Candado de ingreso: sesión Clerk + perfil completo (ciudad + consentimiento) antes de usar la app.
- `GET`/`PUT /api/v1/users/me` con `profileComplete`; UI gate en `/onboarding` + `ProfileGate` en `(app)`.
- `web-services-03`…`10` y `web-ui-03`…`10` cerrados; portal sin samples; Home en `/`.
- Docs reorganizados: specs en `fase-1/` / `fase-2/`; Fase 1 marcada incompleta hasta 11 + Redis/webhook + mobile.
