# Spec: Alta y edicion de vehiculo

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **cerrado**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-06` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-04; web-services-04 |

## Objetivo

Una pantalla 5-6 campos; Completa tu ficha; sin wizard 4 pasos.

## Resultado esperado

Alta <=60s; SOAT/tecno crean pendientes.

## Alcance

- UX-08; custom make/model; uso Personal/Trabajo.

## Fuera de alcance

Paso Legal obligatorio.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

POST/PUT vehicles; pending-items.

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

AT-01.

## Pruebas mínimas

Smoke browser del flujo.