# Spec: Registrar gasto

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto (codigo categorias viejas)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-07` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-05; web-services-05 |

## Objetivo

Siete conceptos; UX-07; sin Combustible/Anual/Tenencia.

## Resultado esperado

conceptCode al API; prompt vinculacion pendiente.

## Alcance

- Botones §6.3; detalles plegados.

## Fuera de alcance

OCR.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

expense-concepts; expenses; complete.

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

AT-03 UI; sin categoria combustible.

## Pruebas mínimas

Smoke browser del flujo.