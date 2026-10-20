# Architecture — CarLedger

## Stack

| Capa | Tecnología | Rol |
| --- | --- | --- |
| Identidad | Clerk | Registro, login, sesión, autorización de usuario; emite JWT |
| Dominio | `web-services` (ASP.NET Core + EF Core) | Vehículos, gastos, ingresos, recordatorios, adjuntos, resúmenes |
| Web | `web-ui` (Next.js App Router; features + Axios + TanStack Query + Clerk) | Consulta y reportes |
| Móvil | `mobile-ui` (Expo; features + Axios + TanStack Query + Clerk) | Captura rápida |
| Base de datos | PostgreSQL (esquema `core`) | Fuente de verdad del dominio |
| Caché | Redis | Cache-aside y contadores; nunca fuente de verdad |
| Archivos | Almacenamiento S3 compatible | Facturas y fotos |
| Contrato | Swagger / OpenAPI (`web-services`, Swashbuckle) | Cada frontend genera o mantiene su propio cliente |

No hay proyecto `auth-service`. Target de `web-services`: **.NET 8**. Insights (Express) y el gateway quedan para la Fase 2.

## Proyectos y límites

| Proyecto | Posee | No posee |
| --- | --- | --- |
| `web-services` | Vehículos, propiedad, catálogo, gastos, combustible, ingresos, recordatorios, adjuntos, resúmenes, caché de dominio; validación JWT de Clerk | Emisión de sesión, pantallas, UI de login |
| `web-ui` | Pantallas web, Clerk, cliente HTTP propio | Lógica de negocio del dominio |
| `mobile-ui` | Pantallas móviles, Clerk Expo, cliente HTTP propio | Lógica de negocio del dominio |

## Capas internas (web-services)

`web-services` es una solución propia con Clean Architecture en seis capas.

| Capa | Misión |
| --- | --- |
| **Common** | Base compartida dentro del servicio: `Result<T>`, mensajes y el estado que la Web API traduce a HTTP. Sin ASP.NET ni EF. Sin reglas de negocio. |
| **Domain** | Entidades, constantes y puertos: `IRepository<T>`, `IReadOnlyRepository<T>`, `IUnitOfWork`, y puertos de servicios externos. Sin EF, sin HTTP, sin SDKs de Redis o S3. |
| **Application** | Casos de uso por feature: lógica, cálculos, validación y orquestación de puertos. Expone `ExecuteAsync` con `{Nombre}Input` / `{Nombre}Output`. Inyecta repositorios/UoW en el constructor; no abre `DbContext` ni llama un SDK. |
| **Persistence** | Adaptadores de base de datos: `DbContext`, mapeo (esquema `core`), `Repository<T>`, `UnitOfWork`, migraciones EF Core (siempre). |
| **Infrastructure** | Adaptadores de librerías externas: Redis, S3, validación JWT (JWKS de Clerk). |
| **Web API** | Composición (DI), rutas versionadas, Swagger UI, códigos HTTP y el sobre JSON. Sin reglas de negocio. Presenters opcionales por feature. |

### Persistencia: Repository + Unit of Work

```text
Use case (lectura)  → IReadOnlyRepository<T>
Use case (escritura) → IRepository<T> + IUnitOfWork.SaveChangesAsync
Implementaciones     → Persistence (EF Core); registro open-generic en AddPersistence
```

Application nunca inyecta `DbContext`. Todo cambio de esquema va por migración EF Core; no usar `EnsureCreated` como sustituto.

### Dependencias entre capas

```text
WebApi → Application, Persistence, Infrastructure, Common
Application → Domain, Common
Persistence → Domain, Common
Infrastructure → Domain, Common
Domain → Common
```

Web API referencia Persistence e Infrastructure solo para registrar dependencias. Los controladores dependen de la interfaz del caso de uso. Quien llama `ExecuteAsync` es la Web API; `web-ui` y `mobile-ui` solo consumen HTTP.

Detalle de carpetas, nombres, NuGet y Swagger: `docs/context/web-services/code-standards.md` y `library-docs.md`.

## Contrato HTTP de web-services

Detalle de endpoints (request/response y estado publicado/previsto): [`docs/context/dominio/api.md`](dominio/api.md). Modelo de tablas: [`docs/context/dominio/modelo-de-datos.md`](dominio/modelo-de-datos.md).

- Prefijo `/api/v1` delante de la ruta del spec. Ejemplo: `GET /vehicles` se publica como `GET /api/v1/vehicles`.
- Todo endpoint responde el mismo JSON y el mismo código en la respuesta HTTP:

```json
{
  "data": {},
  "messages": [{ "code": "EMAIL_NOT_VERIFIED", "text": "Email is not verified." }],
  "statusCode": 403
}
```

- `data` es `null` cuando no hay carga útil. `messages` es siempre un arreglo (vacío si no hay nada que decir).
- Códigos de estado: los que fija cada spec (`200`, `201`, `400`, `401`, `403`, `404`, `409`, `429`, `500`).

## Modelo de almacenamiento

- **PostgreSQL (`core`):** metadatos de dominio, auditoría y soft delete. Fuente de verdad del dominio. La identidad de usuario vive en Clerk; el dominio asocia datos al `user_id` / subject del JWT de Clerk.
- **Redis:** catálogo, reglas, precios, resumen de dashboard, contadores de límites de dominio. Claves: `cl:{entorno}:{dominio}:{id}`.
- **S3 compatible:** archivos de facturas y fotos. Metadatos en `attachments`; el binario no vive en PostgreSQL.

## Auth y acceso

1. El usuario se autentica con **Clerk** (web: `@clerk/nextjs`; móvil: `@clerk/clerk-expo`).
2. `web-ui` y `mobile-ui` obtienen el token de sesión de Clerk y lo envían a `web-services` vía Axios (`Authorization: Bearer`).
3. `web-services` valida el JWT con el JWKS de Clerk; no emite ni renueva tokens.
4. Toda consulta de dominio se filtra por el usuario autenticado (subject de Clerk) y por la propiedad activa del vehículo.
5. Un vehículo tiene un solo propietario activo a la vez (`vehicle_ownerships`).

## Flujo de datos (MVP)

```text
Usuario
  → web-ui / mobile-ui
    → Clerk (login / sesión)
    → web-services (CRUD dominio + summary)  [Bearer = JWT Clerk]
      → PostgreSQL
      → Redis (cache-aside)
      → S3 (adjuntos)
```

## Invariantes

1. Redis nunca es la fuente de verdad. Si se vacía, el sistema sigue desde PostgreSQL.
2. El odómetro de un evento no puede ser menor que el último odómetro registrado del vehículo (salvo corrección explícita documentada en el spec).
3. Un vehículo tiene un solo propietario activo (`hasta` null) a la vez.
4. `web-services` no emite ni renueva JWT; solo valida tokens de Clerk.
5. No existe `auth-service`; Clerk es la única capa de identidad y sesión.
6. Categorías tipificadas; no texto libre para clasificación crítica.
7. Todo valor monetario lleva moneda (COP por defecto) y fecha.
8. Soft delete y auditoría (`created_at`, `updated_at`, `deleted_at`) en entidades de dominio.
9. Clase, tipo de servicio y actividad son tres ejes separados.
10. Insights (cuando exista) solo lee de `core`; nunca escribe.
11. Cada frontend mantiene su propio cliente de API; no hay paquete compartido entre `web-ui` y `mobile-ui`.
12. La UI reutiliza `docs/design/design-system.md`; no introduce una segunda paleta o tipografía. Clerk Appearance usa esos mismos tokens.
13. `web-services` sigue la arquitectura por capas (Common, Domain, Application, Persistence, Infrastructure, Web API).
14. Las respuestas HTTP de `web-services` usan el sobre `{ data, messages, statusCode }`.
15. Persistencia con `IReadOnlyRepository<T>` (lectura), `IRepository<T>` (mutaciones) e `IUnitOfWork`; sin inyectar `DbContext` en Application.
16. Cambios de esquema solo con migraciones EF Core; Swagger (Swashbuckle) documenta la API.
