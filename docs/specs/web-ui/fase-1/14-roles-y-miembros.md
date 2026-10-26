# Spec: Roles y miembros

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-14` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-services-16 |

## Objetivo

Personas con acceso; invitar copiar/WhatsApp; badges lista.

## Resultado esperado

Admin registra; viewer no.

## Alcance

- Ficha miembros; accept token route.

## Fuera de alcance

Transferencia Fase 2.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

members/invitations.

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

AT-21/22 UI.

## Pruebas mínimas

Smoke browser del flujo.