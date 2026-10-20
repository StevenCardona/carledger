# Spec: Resumen y cálculos

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-10` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-05`, `web-services-06`, `web-services-07` |

## Objetivo

Exponer el resumen determinista del vehículo: utilidad, costo por km y consumo real en un rango de fechas.

## Resultado esperado

`GET /vehicles/{id}/summary?from=&to=` calcula desde PostgreSQL (con caché corta) sin IA. El listado de vehículos (`GET /vehicles`) usa las mismas fórmulas para `monthSummary` del mes en curso.

## Alcance

Fórmulas del DDS:

- Utilidad del periodo = ingresos − gastos (incluidos tanqueos vía expenses).
- Costo por km = gastos del periodo ÷ km recorridos (diferencia de odómetro en el periodo).
- Consumo real = km entre dos tanques llenos ÷ galones del segundo tanque (si hay al menos dos llenados; documentar ventana en implementación).

Cálculo desde PostgreSQL. Cache-aside Redis 5 min diferido (`docs/pendientes/backend.md`); invalidación de clave ya disparada desde specs 05–07 (no-op sin Redis).

## Fuera de alcance

- Proyecciones, comparador, simulador (Fase 2).
- Depreciación compleja.

## Tecnologías

ASP.NET Core, SQL/EF, Redis cache-aside.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

`GET /vehicles/{id}/summary?from=&to=`

`data` incluye `totalExpenses`, `totalIncomes`, `profit`, `currency`, `kmDriven`, `costPerKm`, `fuelConsumptionKmPerGallon`. Campos numéricos opcionales en `null` cuando no hay datos suficientes.

## Interfaz y lógica

Auth + ownership + perfil completo → calcular desde DB. Redis get/set diferido.

## Validaciones

- `from` ≤ `to`.
- Rango máximo 366 días.
- Ownership obligatorio.

## Estados

`200`; `400` rango inválido; `401`/`403`; `404`.

## Caché

| Clave | TTL | Invalidación |
| --- | --- | --- |
| `cl:{env}:vehicle-summary:{vehicleId}:{from}:{to}` (o hash del rango) | 5 min | Alta/edición/borrado de gasto, tanqueo o ingreso |

## Seguridad

Ownership + perfil completo.

## Criterios de aceptación

- [x] Con ingresos y gastos en el mes, `profit` = ingresos − gastos.
- [x] Con odómetros crecientes, `costPerKm` se calcula.
- [x] Con dos tanques llenos, se calcula consumo real (km/galón).
- [x] Sin datos suficientes, campos numéricos opcionales vienen `null`, no error.
- [ ] Tras un gasto nuevo, el resumen deja de servir el valor viejo en caché. *(Redis cache-aside diferido — `docs/pendientes/backend.md`.)*
- [x] `monthSummary` de `GET /vehicles` usa las mismas fórmulas para el mes en curso.

## Pruebas mínimas

- Periodo con datos mixtos.
- Periodo vacío.
- Un solo tanque lleno → consumo null.
- Invalidación de caché tras POST expense.
