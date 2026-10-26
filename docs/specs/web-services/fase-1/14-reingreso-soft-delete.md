# Spec: Reingreso soft delete

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-14` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-13 |

## Objetivo

Reactivar usuario soft-deleted; onboarding de nuevo; sin restaurar vehiculos (F1-05).

## Resultado esperado

deleted_at null; profile_complete false.

## Alcance

- Lookup incluye soft-deleted por clerk id.

## Fuera de alcance

Restaurar ownerships.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

JIT ensure-user.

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

Reingreso ve onboarding; lista sin vehiculos previos.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.