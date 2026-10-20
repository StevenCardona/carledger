# Spec: Registrar ingreso (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-08` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-07` |

## Objetivo

Formulario de ingreso por vehículo: monto, fecha, periodo, descripción, actividad.

## Resultado esperado

Ruta `/vehicles/[id]/incomes/new`. Ingreso creado y reflejado en el summary del detalle.

## Alcance

- Formulario simple.
- `POST /vehicles/{id}/incomes`.
- Selector de actividad del vehículo (`GET /vehicles/{id}/activities`).

## Fuera de alcance

- Repartos entre conductores (fuera de Fase 1).

## Tecnologías

Next.js, design system.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md) — `POST` incomes; actividades del vehículo.

## Interfaz y lógica

UI → cablear → redirect detalle.

## Validaciones

Monto > 0; periodo enum; actividad del vehículo.

## Estados

Carga, error, éxito.

## Caché

No aplica en cliente.

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [x] Ingreso aparece en timeline y afecta utilidad.
- [x] Periodo y actividad se capturan.

## Pruebas mínimas

- Alta válida.
- Validación monto vacío.
