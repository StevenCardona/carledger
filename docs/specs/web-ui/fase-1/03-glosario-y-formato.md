# Spec: Glosario y formato

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-03` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-01 |

## Objetivo

Glosario §6.2; formatCop §6.4; etiquetas ES.

## Resultado esperado

Sin Utilidad/Odometro/daily crudo; importes -$ / +$ correctos.

## Alcance

- formatCop unico; archivo etiquetas; Ganancia/Perdida con palabra+color.

## Fuera de alcance

Cambios de contrato API.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

Solo presentacion.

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

UX-09, UX-10 aceptacion.

## Pruebas mínimas

Smoke browser del flujo.