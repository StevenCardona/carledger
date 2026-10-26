# Spec: Combustible estructurado

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-16` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-services-18; web-ui-08 |

## Objetivo

Estacion autocompletado fuel_station; tipo combustible en detalles.

## Resultado esperado

Guarda station + price/gal.

## Alcance

- B-04 UI.

## Fuera de alcance

Mapa precios Fase 3.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

fuel-logs.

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

AT-24 UI.

## Pruebas mínimas

Smoke browser del flujo.