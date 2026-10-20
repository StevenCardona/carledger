# Spec: Gastos y mantenimiento

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-05` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-04` |

## Objetivo

Registrar gastos tipificados por categoría, con odómetro y fecha, e ítems de mantenimiento opcionales para detalle.

## Resultado esperado

CRUD de gastos del vehículo del propietario. Categorías del seed (ya presentes en demo). Odómetro no retrocede respecto al último evento del vehículo. Invalidación de caché de summary.

## Alcance

- Tablas `expense_categories`, `expenses`, `maintenance_records`, `maintenance_items` ya existen.
- Endpoints bajo `/vehicles/{id}/expenses` y mutaciones por `/expenses/{id}`.
- `GET /catalog/expense-categories`.
- Actualizar `current_odometer` cuando el odómetro del gasto sea mayor.
- Campo `paymentMethod` opcional (ya en esquema).

## Fuera de alcance

- OCR de factura.
- Catálogo de `parts` (Fase 3).
- Tanqueos (spec 06; crean su propio expense de combustible).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI. Invalidación de caché de resumen (Redis del spec 03).

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `GET` | `/vehicles/{id}/expenses?from=&to=` |
| `POST` | `/vehicles/{id}/expenses` |
| `PUT` | `/expenses/{id}` |
| `DELETE` | `/expenses/{id}` |
| `GET` | `/catalog/expense-categories` |

## Interfaz y lógica

Validar ownership y perfil completo → validar odómetro → persistir (maintenance opcional) → actualizar odómetro del vehículo si aplica → invalidar `cl:{env}:vehicle-summary:{vehicleId}:*`.

## Validaciones

- Monto > 0.
- Categoría existente.
- Fecha no futura más allá de un margen razonable (fin del día local).
- Odómetro ≥ último odómetro del vehículo.
- Solo propietario activo.

## Estados

`200`/`201`; `400` (incl. `ODOMETER_REGRESSION`); `401`/`403`; `404`; soft delete en DELETE.

## Caché

Invalidar `vehicle-summary` del vehículo al crear/editar/borrar gasto.

## Seguridad

Ownership + perfil completo. No filtrar datos de otros usuarios.

## Criterios de aceptación

- [x] Categorías del seed disponibles vía `GET /catalog/expense-categories`.
- [x] Alta de gasto actualiza listado y odómetro del vehículo.
- [x] Odómetro menor al último se rechaza (`ODOMETER_REGRESSION`).
- [x] Soft delete excluye el gasto de totales posteriores.
- [x] Soft delete de un gasto de tanqueo también retira el `fuel_log` ligado.
- [x] Caché de resumen se invalida (o no-op seguro si aún no hay summary).

## Pruebas mínimas

- Alta/edición/borrado.
- Regresión de odómetro.
- Usuario no propietario.
