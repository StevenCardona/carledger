# Spec: Ingresos que se repiten

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-22` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-07 |

## Objetivo

income_schedules; job 02:00 Bogota (diseno B-07).

## Resultado esperado

Cumplir aceptacion diseno B-07.

## Alcance

- Implementar tablas/contrato/comportamiento diseno §9 B-07.

## Fuera de alcance

UI (par web-ui); fases 2+.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

Diseno §9 B-07.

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

Criterios diseno B-07.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.