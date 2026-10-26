# Spec: Fundacion de datos

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (codigo existe)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-01` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | — |

## Objetivo

Solucion .NET 8 seis capas, esquema core, JWT Clerk, health.

## Resultado esperado

API arranca; GET /health; JWT validado.

## Alcance

- Capas Common/Domain/Application/Persistence/Infrastructure/Web API.
- PostgreSQL esquema core; soft delete; America/Bogota.
- Swagger Development.

## Fuera de alcance

Dominio de negocio de vehiculos.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

GET /health, GET /secure.

Publicar/actualizar en `docs/context/dominio/api.md` y `modelo-de-datos.md` al implementar.

## Interfaz y lógica

Solo dominio Application / Persistence / Infrastructure según el caso. Sin UI.

## Validaciones

Según diseño final citado en Objetivo/Alcance. Mensajes 422 en español del diseño cuando aplique.

## Estados

`200` / `201` / `400` / `401` / `403` / `404` / `422` según operación.

## Caché

Invalidar summary/dashboard/catalog/rules según mutaciones (claves F1-02 / diseño §7). Sin Redis: PostgreSQL.

## Seguridad

JWT Clerk. Acceso por propietario hasta spec 16; desde 16 `IVehicleAccessService`.

## Criterios de aceptación

Health 200; JWT invalido 401.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.