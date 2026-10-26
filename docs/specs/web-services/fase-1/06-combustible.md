# Spec: Combustible

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (falta PUT)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-06` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-05 |

## Objetivo

Tanqueos; edicion; gasto fuel automatico.

## Resultado esperado

POST fuel-logs crea expense fuel; PUT /fuel-logs/{id}; delete via expense.

## Alcance

- Campos galones, fullTank, odometer, amount.
- Estacion texto hasta spec 18.

## Fuera de alcance

station_provider_id (18).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

GET/POST fuel-logs; PUT /fuel-logs/{id}.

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

Editar tanqueo actualiza expense ligado.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.