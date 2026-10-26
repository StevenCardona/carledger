# Spec: Proveedores

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-17` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-16 |

## Objetivo

providers normalizados; rating privado; drop legacy reminders (B-03).

## Resultado esperado

Find-or-create por normalized_name+city+type.

## Alcance

- expenses.provider_id, rating; migrar provider_name.

## Fuera de alcance

Resenas publicas Fase 3.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

GET/POST /providers.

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

AT-23.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.