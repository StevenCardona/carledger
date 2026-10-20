# Spec: Recordatorios (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-09` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-08` |

## Objetivo

Listar, crear y completar recordatorios y ver costos recurrentes del vehículo.

## Resultado esperado

Ruta `/vehicles/[id]/reminders` (o sección dedicada en el detalle) con filas de vencimiento (SOAT, tecnomecánica, etc.) según design system (días restantes, warning/error).

## Alcance

- Listado + alta de reminder.
- Marcar completado.
- Listado/alta básica de recurring costs.

## Fuera de alcance

- Push notifications (Fase 2).

## Tecnologías

Next.js, design system (reminder rows).

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md) — reminders y recurring-costs.

## Interfaz y lógica

Esqueleto → cablear → formulario modal o página.

## Validaciones

Al menos un disparador (fecha o km); km ≥ odómetro actual.

## Estados

Carga, vacío (“sin recordatorios”), error, éxito.

## Caché

No aplica en cliente.

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [x] Se listan recordatorios próximos.
- [x] Alta por fecha y por km.
- [x] Completar cambia el estado.
- [x] Colores semánticos según proximidad (design system).

## Pruebas mínimas

- Vacío y con datos.
- Completar.
