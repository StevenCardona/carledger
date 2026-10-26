> **Reglas que prevalecen** (diseño final §11): F2-06 — Proyección solo con km promedio, km/galón y precio referencia (F1-01); si falta alguno, no mostrar.

# Spec: Proyección de combustible

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-01` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-06`, `web-services-10`, `web-services-11` |

## Objetivo

Calcular la proyección de gasto en combustible del vehículo a partir del km promedio, el consumo real y el precio de referencia del galón.

## Resultado esperado

Endpoint autenticado que devuelve proyección mensual (y opcionalmente anual) en COP, con los insumos usados (km/mes, km/galón, precio/galón, fuente del precio).

## Alcance

- `GET /vehicles/{id}/fuel-projection` (nombre final en `api.md` al implementar).
- Fórmula DDS: km mensuales promedio ÷ consumo real × precio actual del galón.
- Km promedio: derivado de odómetros/eventos recientes (ventana documentada, p. ej. 90 días) o parámetro opcional.
- Consumo: mismo criterio que `fuelConsumptionKmPerGallon` del summary; `null` si insuficiente.
- Precio: regla aprobada de referencia (`fuel-price`) por ciudad de residencia del usuario o ciudad del vehículo (documentar prioridad).

## Fuera de alcance

- Simulador de cambio de vehículo (`web-services-f2-03`).
- UI (par `web-ui-f2-01`).
- Scraping de precios (ingesta: `web-services-f2-07`).

## Tecnologías

ASP.NET Core, EF Core, Redis (cache-aside opcional, TTL corto).

## Contrato

Publicar en [`docs/context/dominio/api.md`](../../../context/dominio/api.md) al implementar. Respuesta en sobre `{ data, messages, statusCode }`.

Campos mínimos de `data`: `projectedMonthlyFuelCost`, `currency`, `kmPerMonth`, `kmPerGallon`, `pricePerGallon`, `priceSource`, `insufficientData` (bool).

## Interfaz y lógica

Caso de uso de lectura: ownership del vehículo; leer eventos + regla de precio; calcular; no persistir.

## Validaciones

- Vehículo del usuario; perfil completo.
- Si faltan consumo o precio: `200` con `insufficientData: true` y montos `null` (o `400` documentado — elegir uno y fijarlo en `api.md`).

## Estados

`200`; `401`/`403`; `404`.

## Caché

Opcional: `cl:{env}:fuel-projection:{vehicleId}` TTL 5–15 min; invalidar con gastos/tanqueos o precio nuevo.

## Seguridad

JWT Clerk; ownership.

## Criterios de aceptación

- [ ] Con datos suficientes, la proyección coincide con la fórmula documentada.
- [ ] Sin consumo o sin precio, la respuesta indica datos insuficientes sin inventar cifras.
- [ ] Solo el dueño del vehículo obtiene el resultado.
- [ ] Contrato publicado en `api.md`.

## Pruebas mínimas

- Vehículo con dos tanques llenos + precio de referencia.
- Vehículo sin tanques llenos.
- Usuario ajeno → 404/403.
