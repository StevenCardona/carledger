# Spec: Inicio dashboard

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto (codigo dashboard viejo)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-11` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-03,10; web-services-10 |

## Objetivo

Home segun wireframe §8.2; KPIs displayMode; Lo que viene; movimientos.

## Resultado esperado

Sin % vs periodo; sin Utilidad en personal puro; URL filtros.

## Alcance

- DB-01..10; GET /dashboard, movements, upcoming.

## Fuera de alcance

fleetId hasta UI flotas.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

/dashboard.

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

AT-06,07,08,17,18.

## Pruebas mínimas

Smoke browser del flujo.