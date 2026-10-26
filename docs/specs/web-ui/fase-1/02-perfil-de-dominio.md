# Spec: Perfil de dominio

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (falta C2)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-02` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-01; web-services-02,15 |

## Objetivo

Onboarding ciudad, telefono, C1 obligatorio, C2 opcional; toggle datos anonimos.

## Resultado esperado

Sin C1 no avanza; C2 desmarcada por defecto; interruptor sidebar.

## Alcance

- /onboarding; ProfileGate; textos F1-07.

## Fuera de alcance

Edicion avanzada cuenta.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

GET/PUT /users/me.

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

C1 bloquea; C2 toggleable.

## Pruebas mínimas

Smoke browser del flujo.