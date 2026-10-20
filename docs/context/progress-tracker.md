# Progress tracker

Actualizar este archivo al cerrar cada spec. Cualquier agente debe saber qué está hecho, qué sigue y qué quedó abierto.

## Estado actual

**Fase:** Implementación MVP
**Último cerrado:** `web-ui-05` / `web-services-05` (gastos API + wizard alta/edición de vehículo).
**Siguiente:** Cablear lista `web-ui-03` a `GET /vehicles`; luego `web-services-06` / `web-ui-06`.

API de gastos y categorías publicada. Alta/edición de vehículo en `/vehicles/new` y `/vehicles/[id]/edit`. Lista web aún con datos de ejemplo. Detalle: métricas/timeline/recordatorios de ejemplo hasta specs 06–08 y 10. Redis cache-aside del catálogo queda en `docs/pendientes/backend.md`.

Contrato y modelo compartidos: [`docs/context/dominio/`](dominio/).

## Progreso

### Definición (docs)

- [x] Carpetas de proyecto (sin `auth-service`)
- [x] DDS actualizado (Clerk + tres proyectos)
- [x] Contexto compartido y por proyecto
- [x] Specs del MVP (web-services, web-ui, mobile-ui)
- [x] Documento de modelo de datos (`docs/context/dominio/modelo-de-datos.md`)
- [x] Contrato HTTP de dominio (`docs/context/dominio/api.md`)

### web-services

- [x] 01 Fundación de datos (JWT Clerk)
- [x] 02 Modelo de datos y usuario (JIT + `GET`/`PUT /users/me`; webhook → `docs/pendientes/backend.md`)
- [x] 03 Catálogo y clasificación (API + DIVIPOLA; Redis diferido)
- [x] 04 Vehículos y propiedad
- [x] 05 Gastos y mantenimiento
- [ ] 06 Combustible
- [ ] 07 Ingresos
- [ ] 08 Recordatorios
- [ ] 09 Adjuntos
- [ ] 10 Resumen y cálculos
- [ ] 11 Datos de referencia y caché

### web-ui

- [x] 01 Autenticación (Clerk)
- [x] 02 Perfil de dominio (gate post-login; ciudades temporales hasta catálogo)
- [ ] 03 Lista de vehículos (esqueleto con datos de ejemplo; cableado pendiente)
- [x] 04 Detalle de vehículo
- [x] 05 Alta y edición de vehículo
- [ ] 06 Registrar gasto
- [ ] 07 Registrar tanqueo
- [ ] 08 Registrar ingreso
- [ ] 09 Recordatorios
- [ ] 10 Reportes

### mobile-ui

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

## Preguntas abiertas

- ¿Quién carga y mantiene el catálogo de vehículos amplio (más allá del seed demo)?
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
- Insights y gateway en Fase 2.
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
- `web-ui`: mobile-first, metadata/SEO en cada página.
- `mobile-ui`: uso a una mano (zona del pulgar, ≥ 44 pt, bottom sheets).

## Skills recomendadas (instalar / crear)

No instaladas aún; checklist para el equipo:

### web-ui (Next.js + Vercel)

- [ ] Skill `auth` del plugin Vercel (Clerk / Next.js)
- [ ] `react-best-practices` (calidad React/TSX)
- [ ] Si el deploy es Vercel: `vercel-cli` y `deployments-cicd`

### mobile-ui (Expo)

- [ ] Crear Agent Skill del repo (vía `create-skill`): Clerk Expo, NativeWind, uso a una mano, smart/view, TanStack Query + Axios, RHF + Zod

### Repo (ambos)

- [ ] Cursor rule (vía `create-rule`): Lucide único, RHF+Zod, Zustand en `lib/stores`, Clerk + ApiContext, no reintroducir `auth-service`
- [ ] Rule o skill de design system CarLedger (tokens, shadcn, Clerk Appearance)

## Notas de sesión

- `web-services-01` cerrado: solución `CarLedger.WebServices.*` (.NET 8, seis capas), esquema PostgreSQL `core`, soft delete/timestamps/`Money`, JWT Clerk (JWKS), `GET /api/v1/health`, stub `GET /api/v1/secure`, Swagger en Development. Criterios del spec marcados.
- Entidades de dominio fase 1 + migración `CoreDomainSchema` aplicadas en Neon. Documento movido a `docs/context/dominio/modelo-de-datos.md`. Specs reordenados: `02` = modelo/usuario; catálogo pasa a `03`; web-ui/mobile-ui `02` = perfil de dominio.
- Entidades/configs agrupadas por contexto; migración `CoreDomainIndexes`; `DemoDataSeeder` (Steven Cardona / Clerk, Swift Dzire + CB 160, historial completo) idempotente en Development (`Seed:DemoData`).
- Backend documentado en inglés: [`web-services/README.md`](../../web-services/README.md) + XML docs en entidades/puertos/API. Neon verificado al día (`dotnet ef database update` → already up to date; migraciones InitialCreate, CoreDomainSchema, CoreDomainIndexes).
- `web-ui-01` cerrado: Clerk app `app_3KmwHdRSH1oecBxwWif22rSfH0P`, layout partido, `proxy.ts`, `AppShell`, `ApiContext`. Criterios del spec marcados. Consentimiento Ley 1581 en `web-ui-02`.
- Eliminado `auth-service`. Identidad = Clerk.
- Candado de ingreso: sesión Clerk + perfil completo (ciudad + consentimiento) antes de usar la app. Pendientes en `docs/pendientes/`.
- `GET`/`PUT /api/v1/users/me` con `profileComplete`; UI gate en `/onboarding` + `ProfileGate` en `(app)`.
- Docs alineados: contrato HTTP en `docs/context/dominio/api.md`; specs 03+ reescritos contra esquema ya existente.
- `web-services-03` cerrado: GET `/catalog/*` (makes, models, trims, classes, service-types, cities), DIVIPOLA embebido, service types completos. Redis cache-aside diferido.
- `web-ui-03` esqueleto: main `/vehicles` con KPIs, chips, tarjetas reutilizables y datos de ejemplo; cableado a `GET /vehicles` pendiente.
- `web-services-04` cerrado: `GET/POST /vehicles`, `GET/PUT/DELETE /vehicles/{id}`, actividades; perfil incompleto → `403`; `monthSummary` stub hasta spec 10.
- `web-ui-04` cerrado: `/vehicles/[id]` según detalle-web; `StatusBadge`/`VehiclePhoto`/`RemindersCard`/`TransactionRow`/`CategoryBarChart`; cabecera → API; resto datos de ejemplo.
- `web-services-05` cerrado: `GET /catalog/expense-categories`; `GET/POST /vehicles/{id}/expenses`; `PUT/DELETE /expenses/{id}`; odómetro + `ODOMETER_REGRESSION`; soft delete; invalidación `vehicle-summary` (no-op sin Redis). `GET /vehicles/{id}` incluye `makeId`/`modelId`.
- `web-ui-05` cerrado: wizard `/vehicles/new` y `/vehicles/[id]/edit` (Tipo → Ficha → Actividad → Legal); catálogo encadenado; `POST`/`PUT /vehicles` + `POST .../activities` en edición; placa duplicada en campo.
- Siguiente: cablear lista `web-ui-03`; luego combustible (`06`).
