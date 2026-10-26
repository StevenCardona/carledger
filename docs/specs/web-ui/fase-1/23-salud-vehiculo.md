# Spec: Salud del vehiculo

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-23` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-services-25 |

## Objetivo

UI de Salud del vehiculo segun diseno B-10.

## Resultado esperado

Pantallas/controles diseno §9 B-10.

## Alcance

- Cablear contrato web-services-25; textos literales.

## Fuera de alcance

Logica de calculo en cliente.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

Par web-services-25.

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

UI cumple B-10.

## Pruebas mínimas

Smoke browser del flujo.