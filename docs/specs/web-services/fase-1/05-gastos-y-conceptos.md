# Spec: Gastos y conceptos

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-05` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-04 |

## Objetivo

Gastos con conceptCode; combustible solo por tanqueo.

## Resultado esperado

POST/PUT expenses con conceptCode; category derivada; 422 si combustible.

## Alcance

- expenses.concept_code; maintenance opcional.
- Migracion totales invariantes (UX-02).
- Mensaje: El combustible se registra con Registrar tanqueo.

## Fuera de alcance

UI formularios.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

POST/PUT/DELETE expenses; GET por vehiculo.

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

422 combustible; suma gastos inalterada tras migracion.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.