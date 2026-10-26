# Spec: Adjuntos

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-09` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-04 |

## Objetivo

Metadatos + S3 compatible.

## Resultado esperado

POST/GET/DELETE attachments; content stream.

## Alcance

- Vinculo a vehiculo/gasto/etc.
- is_public es Fase 2.

## Fuera de alcance

OCR Fase 3.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

attachments endpoints publicados.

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

Upload y preview funcionan.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.