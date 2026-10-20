# Spec: Combustible

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-06` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-05` |

## Objetivo

Registrar tanqueos con galones, precio, odómetro y bandera de tanque lleno para calcular consumo real entre dos llenados.

## Resultado esperado

Endpoints de fuel logs; cada tanqueo genera un `expense` de categoría combustible. El summary (`web-services-10`) usa tanques llenos para consumo.

## Alcance

- Tabla `fuel_logs` ya existe.
- `GET/POST /vehicles/{id}/fuel-logs`.
- Crear gasto asociado automáticamente (misma transacción).
- Invalidar caché de summary.

## Fuera de alcance

- Proyección de combustible (Fase 2).
- Precios oficiales por ciudad (spec 11).
- Cálculo de km/galón (spec 10).

## Tecnologías

ASP.NET Core, EF Core, OpenAPI, invalidación de resumen.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `GET` | `/vehicles/{id}/fuel-logs` |
| `POST` | `/vehicles/{id}/fuel-logs` |

Monto del gasto = galones × precio_por_galón (redondeo a 2 decimales COP).

## Interfaz y lógica

Validar ownership, perfil y odómetro → crear expense combustible + fuel_log → actualizar odómetro → invalidar summary.

## Validaciones

- Galones > 0; precio_por_galón > 0.
- Odómetro ≥ último del vehículo.
- Tipo de combustible en catálogo cerrado (corriente, extra, diésel, gas).

## Estados

`200`/`201`; `400`; `401`/`403`; `404`.

## Caché

Invalidar `cl:{env}:vehicle-summary:{vehicleId}:*`.

## Seguridad

Ownership + perfil completo.

## Criterios de aceptación

- [x] Tanqueo crea log y gasto asociado.
- [x] Tanque lleno queda marcado para el cálculo de consumo.
- [x] Odómetro no retrocede.
- [x] Monto del gasto = galones × precio (2 decimales COP).

## Pruebas mínimas

- Alta con tanque lleno y sin lleno.
- Regresión de odómetro.
- Cálculo de monto.
