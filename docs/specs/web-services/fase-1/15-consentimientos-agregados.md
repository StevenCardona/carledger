# Spec: Consentimientos agregados

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-15` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-02 |

## Objetivo

Persistir C2 datos anonimos (F1-07 backend).

## Resultado esperado

consent_aggregate_at; PUT users/me.

## Alcance

- Columnas consent_version, consent_aggregate_at.

## Fuera de alcance

UI onboarding (web-ui-02/13).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

PUT /users/me.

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

C2 opcional; sin C1 no complete.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.