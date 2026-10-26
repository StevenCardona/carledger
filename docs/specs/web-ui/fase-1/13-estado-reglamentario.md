# Spec: Estado reglamentario

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-13` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-05; web-services-11 |

## Objetivo

Ficha: pico y placa + vencimientos pendientes (F1-06).

## Resultado esperado

Chip Hoy circula/no; sin regla no chip.

## Alcance

- GET /reference/rules; pending soat/tecno.

## Fuera de alcance

Admin reglas.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

reference/rules.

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

F1-06 aceptacion.

## Pruebas mínimas

Smoke browser del flujo.