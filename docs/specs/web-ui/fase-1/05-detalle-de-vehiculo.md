# Spec: Detalle de vehiculo

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-05` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-04; web-services-10,08,04 |

## Objetivo

Pestanas Resumen|Historial|Pendientes|Ficha; KPIs por uso; actualizar km; quitar via menu.

## Resultado esperado

Sin Utilidad en personal; Costo neto si ingresos; Hecho pendientes.

## Alcance

- VD-01..07; GET movements; PATCH odometer; DELETE reason.

## Fuera de alcance

Ficha compradores (25).

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

summary, movements, pending-items, vehicles.

Detalle: `docs/context/dominio/api.md`.

## Interfaz y lógica

Esqueleto y estados vacíos primero; **sin payloads de ejemplo**; textos literales del diseño; luego cableado al API.

## Validaciones

Cliente alineado al API; mensajes §6.5 / UX-11 (suaves ámbar + Guardar de todos modos).

## Estados

Carga → reintento → error; vacíos §6.7 cuando aplique.

## Caché

TanStack Query; invalidar tras mutaciones.

## Seguridad

Sesión Clerk + profileComplete.

## Criterios de aceptación

AT-05, AT-13, AT-15 aplicables UI.

## Pruebas mínimas

Smoke browser del flujo.