# Spec: Ingresos que se repiten

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-20` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-services-22 |

## Objetivo

UI de Ingresos que se repiten segun diseno B-07.

## Resultado esperado

Pantallas/controles diseno §9 B-07.

## Alcance

- Cablear contrato web-services-22; textos literales.

## Fuera de alcance

Logica de calculo en cliente.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

Par web-services-22.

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

UI cumple B-07.

## Pruebas mínimas

Smoke browser del flujo.