# Spec: Roles y miembros

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-16` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-04,08 |

## Objetivo

vehicle_members; invitaciones enlace 7 dias; IVehicleAccessService (B-01).

## Resultado esperado

Matriz owner/admin/collaborator/viewer; myRole en listado.

## Alcance

- Invitations accept; created_by_user_id backfill.
- Bloquea movil hasta cerrar 16-18.

## Fuera de alcance

Correo (D-12 no).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

Diseno §9 B-01.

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

AT-21, AT-22.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.