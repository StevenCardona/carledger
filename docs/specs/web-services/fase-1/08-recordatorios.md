# Spec: Recordatorios

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-08` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-04` |

## Objetivo

Gestionar recordatorios por fecha y/o kilometraje, y costos recurrentes (SOAT, tecnomecánica, impuesto, seguro).

## Resultado esperado

El detalle del vehículo puede mostrar próximos vencimientos. El usuario crea y completa recordatorios. Las tarifas legales de referencia viven en el spec 11; aquí el usuario configura montos y fechas a mano.

## Alcance

- Tablas `reminders` y `recurring_costs` ya existen.
- CRUD de reminders y recurring-costs según `api.md`.
- Disparadores: `dueDate` y/o `dueOdometer`.

## Fuera de alcance

- Push notifications (Fase 2).
- SMS.
- Cálculo automático de tarifas legales (spec 11).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `GET` | `/vehicles/{id}/reminders` |
| `POST` | `/vehicles/{id}/reminders` |
| `PUT` | `/reminders/{id}` |
| `GET` / `POST` | `/vehicles/{id}/recurring-costs` |
| `PUT` | `/recurring-costs/{id}` |

## Interfaz y lógica

Al menos un disparador (fecha o km). Listar ordenados por proximidad (fecha o km restante según odómetro actual).

## Validaciones

- Tipo en catálogo cerrado (SOAT, tecnomecánica, impuesto, seguro, aceite, otro).
- Si hay `dueOdometer`, debe ser ≥ odómetro actual.
- Ownership + perfil completo.

## Estados

`200`/`201`; `400`; `401`/`403`; `404`.

## Caché

No aplica de forma obligatoria.

## Seguridad

Ownership + perfil completo.

## Criterios de aceptación

- [x] Recordatorio por fecha y por km se pueden crear.
- [x] Cambio de estado a completado funciona.
- [x] Costos recurrentes quedan asociados al vehículo.
- [x] Listado muestra próximos vencimientos relevantes.

## Pruebas mínimas

- Alta por fecha, por km, ambos.
- Km due menor al actual rechazado.
- Completar recordatorio.
