# Spec: Combustible estructurado

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-18` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-17,06 |

## Objetivo

station_provider_id, fuel_type, price_per_gallon (B-04).

## Resultado esperado

Tanqueo guarda estacion y precio/galon.

## Alcance

- Migracion backfill price_per_gallon.

## Fuera de alcance

Mapa precios Fase 3.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

fuel-logs extendido.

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

AT-24.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.