# Spec: Lista de vehiculos

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-04` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-03; web-services-04 |

## Objetivo

Tarjetas VL-01: metricas por uso + nextPending.

## Resultado esperado

personal=gasto mes; work=gasto+ganancia; chip pendiente.

## Alcance

- Agregar vehiculo; empty §6.7; badge myRole tras 14.

## Fuera de alcance

Agrupar flota (17).

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

GET /vehicles.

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

VL-01.

## Pruebas mínimas

Smoke browser del flujo.