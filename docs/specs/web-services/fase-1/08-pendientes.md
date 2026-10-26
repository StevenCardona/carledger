# Spec: Pendientes

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-08` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-05 |

## Objetivo

pending_items unificados; complete crea gasto y siguiente.

## Resultado esperado

CRUD pending-items; POST complete; upcoming; rutas reminders/recurring 404.

## Alcance

- Tabla pending_items (diseno UX-05).
- Migracion reminders/recurring a pending; legacy hasta 17.
- Urgencia ok/due_soon/overdue.

## Fuera de alcance

UI; plan mantenimiento (24).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

pending-items + complete + upcoming.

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

Complete aceite 5000 km con 48010 crea next a 53010; rutas antiguas 404.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.