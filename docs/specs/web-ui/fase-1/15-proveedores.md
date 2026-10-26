# Spec: Proveedores

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **abierto**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-15` |
| Fase | 1 |
| Proyecto | `web-ui` |
| Dependencias | web-services-17 |

## Objetivo

Autocompletado proveedor; rating privado post-mantenimiento.

## Resultado esperado

No duplicar normalizados; rating solo autor.

## Alcance

- B-03 UI.

## Fuera de alcance

Resenas publicas Fase 3.

## Tecnologías

Next.js, TanStack Query, RHF+Zod, design system, Axios, Clerk.

## Contrato

/providers.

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

AT-23 UI.

## Pruebas mínimas

Smoke browser del flujo.