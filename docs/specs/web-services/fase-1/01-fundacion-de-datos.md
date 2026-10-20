# Spec: Fundación de datos

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-01` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | Instancia Clerk configurada (JWT validable vía JWKS) |

## Objetivo

Dejar el esquema `core` listo con convenciones de auditoría, soft delete, moneda y odómetro, y la base del proyecto ASP.NET Core + EF Core según la arquitectura de seis capas.

## Resultado esperado

Migraciones iniciales aplican; el servicio arranca, valida JWT y expone health/OpenAPI. Las entidades de dominio posteriores heredan las mismas convenciones. La solución sigue `docs/context/web-services/code-standards.md` y `library-docs.md`.

## Alcance

- Solución `CarLedger.WebServices.*` bajo `web-services/src/` con las seis capas: Common, Domain, Application, Persistence, Infrastructure, Web API.
- Target framework **.NET 8**.
- EF Core + PostgreSQL; esquema `core`.
- Migraciones EF Core desde el inicio (prohibido `EnsureCreated` como sustituto).
- Convenciones: `created_at`, `updated_at`, `deleted_at`; moneda COP por defecto; fecha y odómetro en eventos.
- Validación JWT de Clerk vía JWKS en Infrastructure; registro en Web API.
- Prefijo de rutas `/api/v1`; sobre de respuesta `{ data, messages, statusCode }`.
- Swagger / OpenAPI con Swashbuckle (UI en Development, esquema Bearer).
- Endpoint de salud.

## Fuera de alcance

- Tablas de negocio completas (van en specs siguientes).
- Emisión de tokens.
- Insights / esquema `insights`.
- Casos de uso de dominio (vehículos, gastos, etc.).

## Tecnologías

ASP.NET Core (.NET 8), EF Core, PostgreSQL (Npgsql), JwtBearer (JWKS Clerk), Swashbuckle, FluentValidation (base lista para specs siguientes). Paquetes solo los de `docs/context/web-services/library-docs.md`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

- Configuración de auth JWT (Clerk Issuer / JWKS).
- `GET /api/v1/health` → `200` con el sobre estándar.
- `GET /api/v1/secure` → stub protegido para probar JWT.
- Documento OpenAPI / Swagger disponible en Development.

## Interfaz y lógica

Solo infraestructura y composición:

1. Crear la solución y los seis proyectos con las dependencias entre capas documentadas en architecture / code-standards.
2. Definir base abstracta o convenciones de entidad, filtros de soft delete y naming del esquema `core`.
3. Registrar `AddPersistence`, autenticación JWT y Swagger en Web API (`Program.cs`).
4. Puertos de persistencia listos (`IReadOnlyRepository<T>`, `IRepository<T>`, `IUnitOfWork`) aunque aún no haya entidades de negocio completas.
5. Stub de ruta protegida para probar `401` / token válido.

## Validaciones

- Connection string obligatorio al arrancar.
- JWT mal formado o ausente → `401` en rutas protegidas de prueba.

## Estados

| Caso | Código |
| --- | --- |
| Health OK | `200` |
| Sin token en ruta protegida | `401` |

## Caché

No aplica en este spec (conexión Redis se registra en specs posteriores).

## Seguridad

- No emitir JWT; solo validar tokens de Clerk.
- Secretos solo por configuración.
- Esquema `core` aislado de escritura de Insights (futuro).

## Criterios de aceptación

- [x] Solución con seis proyectos `CarLedger.WebServices.*` y dependencias entre capas correctas.
- [x] Migración inicial aplica en PostgreSQL con esquema `core` (sin `EnsureCreated` como sustituto).
- [x] El servicio valida un access token emitido por Clerk (JWKS).
- [x] Soft delete y timestamps están documentados y listos para entidades.
- [x] Rutas bajo `/api/v1`; respuestas con sobre `{ data, messages, statusCode }`.
- [x] Swagger (Swashbuckle) y health responden en Development.

## Pruebas mínimas

- Arranque con DB vacía + migrate.
- Request con token válido e inválido a una ruta protegida stub.
