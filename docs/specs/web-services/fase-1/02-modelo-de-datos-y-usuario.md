# Spec: Modelo de datos y usuario

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (falta C2)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-02` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-01 |

## Objetivo

Perfil users (clerk_user_id), onboarding fields, consentimientos C1/C2.

## Resultado esperado

GET/PUT /users/me con profileComplete; consent_at, consent_version, consent_aggregate_at.

## Alcance

- Tabla users; JIT basico (carrera/reingreso en 13-14).
- C1 obligatorio para profileComplete; C2 opcional.
- Webhook detallado en 12.

## Fuera de alcance

Panel admin usuarios.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

GET/PUT /users/me.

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

Sin C1 no profileComplete; C2 null o timestamp.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.