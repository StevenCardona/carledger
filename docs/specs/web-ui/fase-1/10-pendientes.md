# Spec: Pendientes

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-10` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-05; web-services-08 |

## Objetivo

/pendientes; menu NAV-01; Hecho; redirect reminders.

## Resultado esperado

Un formulario y lista; complete cycle.

## Alcance

- UX-05/06; VD-01; filas urgencia.

## Fuera de alcance

Push Fase 2.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

pending-items.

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

AT-09, AT-10, AT-11.

## Pruebas mínimas

Smoke browser del flujo.