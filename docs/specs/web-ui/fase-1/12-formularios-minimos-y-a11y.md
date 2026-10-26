# Spec: Formularios minimos y a11y

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-12` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-06,07,08,09 |

## Objetivo

Refinar UX-07/11/12/13 en capturas y shell; nombre sidebar.

## Resultado esperado

a11y §6.8; sidebar nunca Usuario literal.

## Alcance

- Contraste; 44px; avisos suaves globales.

## Fuera de alcance

Nuevos formularios 1B-era.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

N/A.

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

AT-19, AT-20; UX-13.

## Pruebas mínimas

Smoke browser del flujo.