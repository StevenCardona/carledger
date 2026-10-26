# Spec: Datos de referencia y cache

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-11` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-03,10 |

## Objetivo

Reglas referencia + Redis cache-aside (F1-01, F1-02).

## Resultado esperado

GET /reference/rules; admin X-Api-Key; Redis catalog/summary/dashboard/rules.

## Alcance

- Tipos pico_y_placa, soat_rate, etc.
- Fail-open a PostgreSQL.

## Fuera de alcance

Panel admin UI.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

api.md F1-01/02.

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

AT-25, AT-26 diseno.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.