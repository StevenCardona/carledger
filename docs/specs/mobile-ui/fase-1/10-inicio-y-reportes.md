> **Fase 1 (única).** No implementar hasta cerrar web-services **16–18** (roles, proveedores, combustible estructurado). Fuente: diseño final §10.
# Spec: Inicio (mobile-ui)

## Identificacion

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-10` |
| Fase | 1 |
| Proyecto | `mobile-ui` |
| Dependencias | GET /dashboard |

## Objetivo

Tab Inicio; dashboard; FAB.

## Resultado esperado

displayMode; sin Utilidad personal.

## Alcance

DB compacto; upcoming.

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

- displayMode; sin Utilidad personal.
- Diseno §10; AT-29 si aplica.

## Pruebas minimas

Smoke emulador.