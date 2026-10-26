# Spec: Autenticacion

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-01` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | Clerk; design system |

## Objetivo

Clerk sign-up/in; rutas protegidas; ApiContext JWT.

## Resultado esperado

Sesion usable; Appearance design system.

## Alcance

- proxy.ts; AppShell; ApiContext Bearer.

## Fuera de alcance

MFA (Fase 2).

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

JWT a web-services.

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

Login y rutas protegidas.

## Pruebas mínimas

Smoke browser del flujo.