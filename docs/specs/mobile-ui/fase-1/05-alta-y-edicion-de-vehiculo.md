> **Fase 1 (única).** No implementar hasta cerrar web-services **16–18** (roles, proveedores, combustible estructurado). Fuente: diseño final §10.
# Spec: Alta y edicion (mobile-ui)

## Identificacion

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-05` |
| Fase | 1 |
| Proyecto | `mobile-ui` |
| Dependencias | mobile-ui-03; vehicles |

## Objetivo

Una pantalla UX-08.

## Resultado esperado

Alta <= 60 s.

## Alcance

5-6 campos; uso Personal/Trabajo.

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

- Alta <= 60 s.
- Diseno §10; AT-29 si aplica.

## Pruebas minimas

Smoke emulador.