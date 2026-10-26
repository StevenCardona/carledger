# Spec: Registrar tanqueo

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (falta edicion)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-08` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-ui-05; web-services-06 |

## Objetivo

UX-07 tanqueo; edicion; precio/galon readonly.

## Resultado esperado

2 campos escritos + Guardar; PUT edicion.

## Alcance

- Lleno default Si; avisos suaves km/gal.

## Fuera de alcance

Estacion provider (16).

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

fuel-logs POST/PUT.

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

AT-02, AT-16.

## Pruebas mínimas

Smoke browser del flujo.