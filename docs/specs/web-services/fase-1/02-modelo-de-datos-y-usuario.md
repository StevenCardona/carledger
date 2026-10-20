# Spec: Modelo de datos y usuario de dominio

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-02` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-01` |

## Objetivo

Dejar el esquema `core` con las entidades de dominio de la fase 1 y el contrato de sincronización Clerk → `users`, de modo que los specs siguientes solo agreguen endpoints, seeds de lectura y reglas de negocio.

## Resultado esperado

Migración con todas las tablas del MVP aplicadas. Documento de relaciones en `docs/context/dominio/modelo-de-datos.md`. Contrato de auth de dominio definido (JIT, webhook diferido, `PUT /users/me`). Seed demo de Development con catálogo mínimo y dos vehículos.

## Alcance

### Modelo

- Entidades y configuraciones EF: catálogo, `users` (`clerk_user_id`), vehículos, ownerships, activities, `vehicle_field_changes`, gastos/mantenimiento/combustible, ingresos, recordatorios, adjuntos, `regulatory_rules`.
- Migración EF Core aplicada en PostgreSQL (esquema `core`); índices estratégicos (`CoreDomainIndexes`).
- Runtime con connection string pooler; migraciones con host directo (`CoreDbMigrations`).
- Seed demo Development (`DemoDataSeeder`): catálogo mínimo usable (Bogotá, Suzuki, Honda), usuario Clerk de prueba, dos vehículos con historial. Idempotente.

### Auth de dominio

- Alta JIT: en el primer request autenticado, upsert de `users` por `clerk_user_id` (subject del JWT) con email/nombre del token.
- `GET/PUT /api/v1/users/me` para ciudad, teléfono y consentimiento Ley 1581; la respuesta incluye `profileComplete`.
- Webhook Clerk firmado (Svix): **diferido** a [`docs/pendientes/backend.md`](../../../pendientes/backend.md). La sincronización del MVP es el formulario de onboarding + JIT.

## Fuera de alcance

- Endpoints de catálogo, vehículos, gastos, etc. (specs 03+). El seed demo no sustituye el API de lectura del catálogo.
- Ampliar el catálogo de ciudades más allá del seed mínimo (spec 03).
- Emisión de JWT.
- Pantallas de onboarding (web-ui / mobile-ui 02).

## Tecnologías

ASP.NET Core, EF Core, PostgreSQL (Npgsql), validación JWT Clerk (JWKS). Ver `docs/context/web-services/library-docs.md`.

## Contrato

Detalle de request/response: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta | Notas |
| --- | --- | --- |
| `GET` | `/users/me` | JWT Clerk; crea perfil JIT si no existe; incluye `profileComplete` |
| `PUT` | `/users/me` | Ciudad, teléfono, consentimiento |
| `POST` | `/webhooks/clerk` | Diferido — ver `docs/pendientes/backend.md` |

Modelo de tablas: [`docs/context/dominio/modelo-de-datos.md`](../../../context/dominio/modelo-de-datos.md).

## Interfaz y lógica

1. Tablas y migraciones según el documento de modelo.
2. `GET /users/me` resuelve o crea `User` local desde `sub` (JIT).
3. `PUT /users/me` valida `cityId` existente y registra consentimiento con timestamp en el servidor.
4. Helper de dominio `IsProfileComplete` (ciudad + consentimiento). El filtro `403` en rutas de dominio futuras queda en `docs/pendientes/backend.md` y se exige desde el spec 04.
5. Webhook Svix diferido (`docs/pendientes/backend.md`).
6. Seed demo solo en Development; no es el seed de producción del catálogo amplio.

## Validaciones

- `clerk_user_id` único.
- `PUT /users/me`: `cityId` debe existir si se envía; consentimiento true requiere fecha en servidor.
- Webhook con firma inválida → `401`/`400` (cuando se implemente).

## Estados

| Caso | Código |
| --- | --- |
| Perfil leído/actualizado | `200` |
| Validación de `PUT` | `400` |
| Sin JWT en rutas de usuario | `401` |

## Caché

No aplica.

## Seguridad

- No almacenar secretos de Clerk en `users`.
- `web-services` no emite tokens.
- Webhook secret (cuando se implemente): solo por configuración.

## Criterios de aceptación

- [x] Entidades de dominio y migración `CoreDomainSchema` aplicadas en Neon (`core`).
- [x] Entidades/configs agrupadas por contexto; índices estratégicos (`CoreDomainIndexes`).
- [x] Seed demo Development con usuario Clerk de prueba y dos vehículos (catálogo mínimo incluido).
- [x] Documento `docs/context/dominio/modelo-de-datos.md` publicado.
- [x] Alta JIT crea `users` en el primer request autenticado.
- [x] `GET`/`PUT /api/v1/users/me` funcionan con JWT válido y exponen `profileComplete`.
- [ ] Webhook Clerk — diferido (`docs/pendientes/backend.md`).

## Pruebas mínimas

- Migración sobre DB vacía / Neon.
- Request autenticado sin fila previa → se crea `users`.
- `PUT /users/me` con ciudad y consentimiento → `profileComplete` true.
- Webhook (diferido): ver pendientes de backend.
