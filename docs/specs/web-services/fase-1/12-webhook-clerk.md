# Spec: Webhook Clerk

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-12` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-02 |

## Objetivo

Sync users via Svix (F1-03).

## Resultado esperado

created/updated/deleted reflejados; firma invalida 400; idempotente.

## Alcance

- POST /webhooks/clerk.
- Soft delete + anonimizacion 30d documentada.

## Fuera de alcance

UI.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

POST /webhooks/clerk.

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

AT-27.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.