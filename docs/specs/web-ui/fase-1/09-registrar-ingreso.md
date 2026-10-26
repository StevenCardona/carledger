# Spec: Registrar ingreso

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto (codigo pide actividad)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-09` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-05; web-services-07 |

## Objetivo

Sin actividad ni periodo; descripcion sugerida; todos los vehiculos.

## Resultado esperado

Ingreso personal ok; historial muestra descripcion.

## Alcance

- UX-03/04/07.

## Fuera de alcance

Se repite (22 servicios / UI 22).

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

incomes.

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

AT-04.

## Pruebas mínimas

Smoke browser del flujo.