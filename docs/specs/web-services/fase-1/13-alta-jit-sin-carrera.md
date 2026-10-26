# Spec: Alta JIT sin carrera

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-13` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-02 |

## Objetivo

Un solo users por clerk_user_id bajo concurrencia (F1-04).

## Resultado esperado

ON CONFLICT DO NOTHING + SELECT.

## Alcance

- Indice unico clerk_user_id.

## Fuera de alcance

Webhook.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

Comportamiento GET/PUT users/me.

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

AT-28.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.