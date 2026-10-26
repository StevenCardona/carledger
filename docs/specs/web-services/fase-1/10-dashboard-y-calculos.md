# Spec: Dashboard y calculos

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (falta /dashboard)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-10` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-05,08 |

## Objetivo

Motor resultados servidor: dashboard, movements, summary §6.6.

## Resultado esperado

GET /dashboard; GET /movements; summary con use, resultKind, comparison pesos, costPerKm agregado.

## Alcance

- displayMode personal|withIncome|work.
- DB-03/04 calculos.
- Redis keys en 11.

## Fuera de alcance

UI Home.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

Diseno §8.2 payloads.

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

costPerKm agregado 165 con datos captura; comparison.available correcto.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.