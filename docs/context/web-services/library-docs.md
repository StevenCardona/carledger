# Library docs — web-services

Patrones de este proyecto. Orden de autoridad: documentación oficial → este archivo → conocimiento general.

Target framework: **.NET 8** (LTS).

## Antes de usar una librería

1. Confirmar que está en la lista aprobada abajo.
2. Leer la documentación oficial de la versión instalada.
3. Aplicar las reglas de este archivo.

## Librerías aprobadas

| Librería / pieza | Uso en CarLedger |
| --- | --- |
| ASP.NET Core | Host HTTP, autenticación JWT (validación vía JWKS de Clerk) |
| EF Core + Npgsql | Esquema `core`, repositorios, migraciones |
| Redis (`StackExchange.Redis`) | Cache-aside de catálogo, reglas, resumen |
| SDK S3 compatible (`AWSSDK.S3`) | Proveedor `aws` de adjuntos |
| Azure Blob Storage (`Azure.Storage.Blobs`) | Proveedor `azure` de adjuntos |
| Disco local (BCL) | Proveedor `local` de adjuntos (`C:\car-ledger` por defecto) |
| Swashbuckle.AspNetCore | Swagger UI + documento OpenAPI |
| FluentValidation | Validación de los `Input` de cada caso de uso |
| JwtBearer | Validación del JWT de Clerk |

No instalar otros paquetes sin actualizar esta lista.

## Paquetes NuGet por proyecto

Versiones: las estables alineadas a .NET 8 al instalar. El doc fija el **id** del paquete, no el número de versión.

| Proyecto | Paquetes NuGet |
| --- | --- |
| `CarLedger.WebServices.Common` | Ninguno |
| `CarLedger.WebServices.Domain` | Ninguno (solo BCL; define `IRepository<T>`, `IReadOnlyRepository<T>`, `IUnitOfWork`) |
| `CarLedger.WebServices.Application` | `FluentValidation`, `FluentValidation.DependencyInjectionExtensions`, `Microsoft.Extensions.DependencyInjection.Abstractions` |
| `CarLedger.WebServices.Persistence` | `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design` (`PrivateAssets=all`), `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Configuration.Abstractions`, `Microsoft.Extensions.Configuration.Json`, `Microsoft.Extensions.Configuration.EnvironmentVariables` (design-time factory) |
| `CarLedger.WebServices.Infrastructure` | `StackExchange.Redis`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `AWSSDK.S3`, `Azure.Storage.Blobs` |
| `CarLedger.WebServices.WebApi` | SDK `Microsoft.NET.Sdk.Web`; `Swashbuckle.AspNetCore`; `Microsoft.AspNetCore.Authentication.JwtBearer`; `Microsoft.EntityFrameworkCore.Design` (`PrivateAssets=all`, solo para `dotnet ef` con startup WebApi); project refs a Application, Persistence, Infrastructure |

Herramienta CLI (no es dependencia de runtime): `dotnet-ef` como **local tool** preferible, para crear y aplicar migraciones.

## Capas y librerías

- FluentValidation vive en Application (validadores de `Input`).
- EF Core, repositorios genéricos y Unit of Work viven en Persistence.
- Redis, object storage (local / Azure / AWS) y la configuración de validación JWT viven en Infrastructure, detrás de puertos de Domain.
- ASP.NET Core y Swashbuckle viven en Web API.

## Swagger (Swashbuckle)

- Paquete en Web API: `Swashbuckle.AspNetCore`.
- En Development: `UseSwagger` + `UseSwaggerUI` (ruta típica `/swagger`).
- Documentar esquema **Bearer JWT** (token de sesión de Clerk) para probar endpoints protegidos.
- El contrato público es el documento OpenAPI generado; no usar solo el OpenAPI nativo de .NET sin UI.

## JWT (solo validación — Clerk)

- Configurar `Authority` / JWKS de Clerk (Issuer de la instancia).
- Validar audience / authorized parties según la guía de Clerk para backends .NET.
- No configurar firma con llave privada en este servicio.
- Paquete: `Microsoft.AspNetCore.Authentication.JwtBearer` (Infrastructure y/o Web API según el registro de auth).

## EF Core y migraciones (siempre)

- Un `CoreDbContext` del dominio; esquema PostgreSQL `core`.
- Acceso a datos desde Application solo vía `IReadOnlyRepository<T>`, `IRepository<T>` e `IUnitOfWork`.
- **Todo** cambio de esquema → migración versionada en `Persistence/Migrations/`.
- Prohibido usar `EnsureCreated` como sustituto de migraciones.
- No editar migraciones ya aplicadas.
- Filtros globales de soft delete cuando aplique.
- Consultas siempre con `user_id` / ownership activo.

Comandos (desde la raíz de `web-services/`):

```text
dotnet ef migrations add <Name> --project src/CarLedger.WebServices.Persistence --startup-project src/CarLedger.WebServices.WebApi
dotnet ef database update --project src/CarLedger.WebServices.Persistence --startup-project src/CarLedger.WebServices.WebApi
```

## Redis — dominios (F1-02)

Puerto: `ICachePort` (Redis o no-op). Prefijo `cl:{entorno}:`.

| Clave de producto | TTL |
| --- | --- |
| `catalog:{kind}` | 24 h |
| `summary:{vehicleId}:{periodKey}` | 5 min |
| `dashboard:{userId}:{scopeKey}:{periodKey}` | 5 min |
| `rules:{type}:{cityId}` | 24 h |

Invalidar al escribir el dato fuente. Sin Redis: fall-open a PostgreSQL.

## Object storage (adjuntos)

- Puerto de dominio: `IObjectStorage`. Infrastructure elige la implementación con `Storage:Provider` (`local` \| `azure` \| `aws`) al arrancar.
- Subir el archivo; guardar en `attachments` la `storage_key` y metadatos. El binario no vive en PostgreSQL.
- Acceso restringido al propietario del vehículo.
- `local` (defecto): disco en `Storage:Local:Root` (`C:\car-ledger`). La `url` apunta a `GET /api/v1/attachments/{id}/content?token=…`.
- `azure`: `Azure.Storage.Blobs` + SAS de lectura.
- `aws`: `AWSSDK.S3` (o endpoint S3 compatible) + URL firmada.

## Variables de entorno (nombres orientativos)

| Variable | Uso |
| --- | --- |
| `ConnectionStrings__CoreDb` | PostgreSQL (runtime; Neon pooler) |
| `ConnectionStrings__CoreDbMigrations` | PostgreSQL directo sin pooler (solo `dotnet ef` / DDL) |
| `Redis__Connection` | Redis |
| `Reference__ApiKey` | Clave `X-Api-Key` para `POST /admin/reference/rules` |
| `Clerk__WebhookSecret` / `CLERK_WEBHOOK_SECRET` | Secreto Svix del webhook Clerk (`whsec_…`) |
| `Jwt__Authority` (Clerk Issuer / JWKS) | Validación del JWT de Clerk |
| `Storage__Provider` | `local` \| `azure` \| `aws` |
| `Storage__Local__Root` / `ContentBaseUrl` | Disco local y base URL del API |
| `Storage__Azure__*` / `Storage__Aws__*` | Credenciales del proveedor cloud |

Nunca hardcodear secretos.
