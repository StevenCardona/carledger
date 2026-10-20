# Spec: Ingresos

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-07` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-04` |

## Objetivo

Registrar ingresos por vehículo ligados a la actividad vigente (taxi, plataforma, contrato, particular).

## Resultado esperado

CRUD de ingresos; la utilidad del summary (spec 10) incluye estos montos. Un ingreso = un registro; sin conductores ni repartos en Fase 1.

## Alcance

- Tabla `incomes` ya existe.
- `GET/POST /vehicles/{id}/incomes`; `PUT`/`DELETE /incomes/{id}`.
- Asociación a `activityId` (actividad del vehículo); si no se envía, usar la vigente.
- Odómetro opcional con la misma regla de no regresión si se envía.

## Fuera de alcance

- Conductores y repartos de ganancia.
- Liquidaciones complejas de flota.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `GET` | `/vehicles/{id}/incomes?from=&to=` |
| `POST` | `/vehicles/{id}/incomes` |
| `PUT` | `/incomes/{id}` |
| `DELETE` | `/incomes/{id}` |

## Interfaz y lógica

Asociar a la actividad vigente si no se envía otra del mismo vehículo. Soft delete. Invalidar resumen.

## Validaciones

- Monto > 0.
- Periodo en enum cerrado (`daily`, `weekly`, `monthly`, `contract`).
- Ownership + perfil completo.
- Actividad debe pertenecer al vehículo.

## Estados

`200`/`201`; `400`; `401`/`403`; `404`.

## Caché

Invalidar `cl:{env}:vehicle-summary:{vehicleId}:*`.

## Seguridad

Ownership + perfil completo.

## Criterios de aceptación

- [x] Alta de ingreso aparece en listado del periodo.
- [x] Soft delete lo excluye del summary posterior.
- [x] Ingreso queda ligado a actividad del vehículo (explícita o vigente).

## Pruebas mínimas

- CRUD feliz.
- Actividad inválida.
- Usuario no propietario.
