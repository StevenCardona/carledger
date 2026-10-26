# Architecture — CarLedger

Fuente de producto: [`docs/carledger-diseno-final.md`](../carledger-diseno-final.md). Este archivo describe **cómo** está (o estará) construido el sistema.

Las secciones marcan **Vigente** (lo que el código hace hoy) frente a **Objetivo** (diseño final aún no implementado).

## Stack

| Capa | Tecnología | Rol |
| --- | --- | --- |
| Identidad | Clerk | Registro, login, sesión; emite JWT |
| Dominio | `web-services` (ASP.NET Core + EF Core, **.NET 8**) | Vehículos, movimientos, pendientes (objetivo), catálogo, adjuntos, dashboard/summary, referencia |
| Web | `web-ui` (Next.js; features + Axios + TanStack Query + Clerk) | Consulta, captura, reportes |
| Móvil | `mobile-ui` (Expo; features + Axios + TanStack Query + Clerk) | Captura rápida (tras cierre web-services 16–18) |
| Base de datos | PostgreSQL esquema `core` | Fuente de verdad del dominio |
| Agregados | Esquema `insights` (**objetivo Fase 2**, F2-11) | Percentiles anónimos; calculados/leídos por `web-services` |
| Caché | Redis | Cache-aside; nunca fuente de verdad |
| Archivos | S3 compatible | Facturas y fotos |
| Contrato | Swagger / OpenAPI (Swashbuckle) | Cada frontend mantiene su cliente |

No hay `auth-service`. **No hay** servicio Insights en Express ni gateway/BFF: los cálculos de producto viven en `web-services`.

## Proyectos y límites

| Proyecto | Posee | No posee |
| --- | --- | --- |
| `web-services` | Dominio, JWT validation Clerk, caché, adjuntos, referencia | Emisión de sesión, pantallas |
| `web-ui` | Pantallas web, Clerk, cliente HTTP | Lógica de negocio del dominio |
| `mobile-ui` | Pantallas móviles, Clerk Expo, cliente HTTP | Lógica de negocio del dominio |

## Capas internas (web-services)

Clean Architecture en seis capas.

| Capa | Misión |
| --- | --- |
| **Common** | `Result<T>`, mensajes; sin ASP.NET ni EF; sin reglas de negocio |
| **Domain** | Entidades, constantes, puertos (`IRepository<T>`, `IReadOnlyRepository<T>`, `IUnitOfWork`, puertos externos) |
| **Application** | Casos de uso: `ExecuteAsync`, `{Nombre}Input` / `{Nombre}Output` |
| **Persistence** | `DbContext`, mapeo esquema `core`, repositorios, UoW, migraciones EF Core |
| **Infrastructure** | Redis, S3, JWKS Clerk, webhooks, etc. |
| **Web API** | DI, rutas `/api/v1`, Swagger, sobre JSON |

### Persistencia

```text
Use case (lectura)  → IReadOnlyRepository<T>
Use case (escritura) → IRepository<T> + IUnitOfWork.SaveChangesAsync
```

Application nunca inyecta `DbContext`. Cambios de esquema solo por migración EF Core.

### Dependencias entre capas

```text
WebApi → Application, Persistence, Infrastructure, Common
Application → Domain, Common
Persistence → Domain, Common
Infrastructure → Domain, Common
Domain → Common
```

Detalle: `docs/context/web-services/code-standards.md` y `library-docs.md`.

## Contrato HTTP

Detalle publicado vs objetivo: [`dominio/api.md`](dominio/api.md). Modelo: [`dominio/modelo-de-datos.md`](dominio/modelo-de-datos.md).

- Prefijo `/api/v1`.
- Sobre fijo:

```json
{
  "data": {},
  "messages": [{ "code": "EMAIL_NOT_VERIFIED", "text": "Email is not verified." }],
  "statusCode": 403
}
```

- JSON en `camelCase`. Zona horaria de negocio: **America/Bogota**. Dinero: `numeric(14,2)`, moneda COP; en UI sin decimales.
- Soft delete (`deleted_at`) en entidades de dominio nuevas y existentes.

## Modelo de almacenamiento

- **PostgreSQL (`core`):** fuente de verdad. Identidad de usuario en Clerk; dominio asocia por `clerk_user_id` / subject JWT.
- **PostgreSQL (`insights`):** objetivo Fase 2; agregados anónimos; `web-services` escribe agregados y lee; no escribe en `core` desde jobs de insights de forma que viole la frontera (core es dominio transaccional).
- **Redis:** cache-aside. Prefijo de entorno **`cl:{entorno}:`** delante del nombre de clave de producto (p. ej. `cl:dev:catalog:makes`). Claves de producto (F1-02): `catalog:{kind}` (24 h), `summary:…` / `dashboard:…` (5 min), `rules:…` (24 h). Si Redis falla → PostgreSQL.
- **S3 compatible:** binarios; metadatos en `attachments`.

## Auth y acceso

### Vigente

1. Auth con Clerk (web / Expo).
2. Bearer JWT → `web-services` valida JWKS; no emite tokens.
3. Consultas filtradas por usuario autenticado y **propiedad activa** (`vehicle_ownerships`).
4. Un vehículo tiene un solo propietario activo a la vez.

### Objetivo (B-01)

1. `vehicle_ownerships` sigue indicando el propietario legal.
2. Acceso operativo vía `vehicle_members` (`owner`, `admin`, `collaborator`, `viewer`) y `IVehicleAccessService`.
3. Invitaciones por enlace de un solo uso (7 días); sin correo.
4. Autoría: `created_by_user_id` en movimientos y pendientes.

## Flujo de datos

```text
Usuario
  → web-ui / mobile-ui
    → Clerk (login / sesión)
    → web-services (CRUD + dashboard/summary + referencia)  [Bearer JWT]
      → PostgreSQL (core; insights en Fase 2)
      → Redis (cache-aside)
      → S3 (adjuntos)
```

## Invariantes

1. Redis nunca es la fuente de verdad.
2. El kilometraje de un evento no puede ser menor que el último registrado del vehículo (salvo corrección documentada en el spec).
3. Un vehículo tiene un solo propietario legal activo (`vehicle_ownerships`).
4. `web-services` no emite ni renueva JWT; solo valida Clerk.
5. No existe `auth-service`.
6. Categorías tipificadas; conceptos de gasto tipificados (objetivo Fase 1).
7. Todo valor monetario lleva moneda (COP) y fecha.
8. Soft delete y auditoría (`created_at`, `updated_at`, `deleted_at`).
9. Clase, tipo de servicio y actividad son tres ejes; en UI la actividad se presenta como **Uso**.
10. Agregados anónimos (esquema `insights`) solo con consentimiento C2; nunca escriben datos personales en `core` ajenos.
11. Cada frontend mantiene su propio cliente de API.
12. UI: única fuente visual [`docs/design/design-system.md`](../design/design-system.md); Clerk Appearance con esos tokens.
13. Seis capas en `web-services`; sobre `{ data, messages, statusCode }`.
14. Persistencia con repositorios + UoW; sin `DbContext` en Application.
15. Migraciones EF Core; Swagger en Development.
16. No hay gateway/BFF ni servicio Express de Insights.
