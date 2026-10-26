> **Fase 1 (única).** No implementar hasta cerrar web-services **16–18** (roles, proveedores, combustible estructurado). Fuente: diseño final §10.
# Spec: Registrar gasto (mobile-ui)

## Identificacion

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-06` |
| Fase | 1 |
| Proyecto | `mobile-ui` |
| Dependencias | expenses |

## Objetivo

UX-07; offline Idempotency-Key.

## Resultado esperado

<15 s; sin combustible categoria.

## Alcance

Siete conceptos; foto; cola.

Tabs **Inicio**, **Vehiculos**, **Pendientes**; hoja **+ Registrar**. Formularios UX-07. Offline + `Idempotency-Key`. `profileComplete` igual que web. Sin samples.

## Fuera de alcance

Push (Fase 2); OCR (Fase 3); cobro.

## Tecnologias

Expo, Clerk Expo, NativeWind, Axios, TanStack Query, RHF+Zod, Lucide.

## Contrato

`docs/context/dominio/api.md`.

## Interfaz y logica

Esqueleto y vacios primero; textos del diseno; boton primario abajo.

## Validaciones

§6.5 / UX-11.

## Estados

Carga, error, cola offline.

## Cache

TanStack Query; cola offline.

## Seguridad

Clerk; Bearer; profileComplete; roles tras ws-16.

## Criterios de aceptacion

- <15 s; sin combustible categoria.
- Diseno §10; AT-29 si aplica.

## Pruebas minimas

Smoke emulador.