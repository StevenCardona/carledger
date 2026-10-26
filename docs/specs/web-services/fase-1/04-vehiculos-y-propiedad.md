# Spec: Vehiculos y propiedad

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-04` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-03 |

## Objetivo

CRUD vehiculos; alta simplificada; odometro; quitar con motivo; uso Personal/Trabajo.

## Resultado esperado

POST 5 campos; custom_make/model; PATCH /vehicles/{id}/odometer; DELETE ?reason=.

## Alcance

- vehicle_ownerships; activities (uso derivado).
- profile_card_dismissed_at, removal_reason.
- make_id/model_id nullable con custom_*.

## Fuera de alcance

Roles miembros (16).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

CRUD vehicles; activities; PATCH odometer; DELETE reason.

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

Alta sin foto/legales; odometer no regresion 422; quitar exige reason.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.