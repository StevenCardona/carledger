# Spec: Reportes (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-10` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-10` |

## Objetivo

Vista de reportes mensuales y anuales con más detalle que el móvil: totales, utilidad, costo por km, consumo y desglose por categoría.

## Resultado esperado

Ruta `/reports` (o `/vehicles/[id]/reports`): el usuario elige vehículo y periodo (mes o año) y ve un informe consultivo. Sin exportación aún.

## Alcance

- Selector de vehículo y rango.
- Cards de métricas + tabla o lista de gastos/ingresos del periodo.
- Uso de `GET /vehicles/{id}/summary` y listados filtrados.

## Fuera de alcance

- Exportar PDF/Excel (Fase 2).
- Comparador entre vehículos.

## Tecnologías

Next.js, design system, cliente API.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../context/dominio/api.md) — summary + expenses + incomes + fuel-logs por rango.

## Interfaz y lógica

Esqueleto del reporte → cablear → vacío si no hay movimientos.

## Validaciones

Rango válido; vehículo del usuario.

## Estados

Carga, vacío, error, éxito con datos.

## Caché

Summary cacheado 5 min en API.

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [ ] Vista mensual y anual funcionan.
- [ ] Métricas coinciden con el summary del API.
- [ ] Desglose por categoría visible cuando hay gastos.
- [ ] Sin exportación en este spec.

## Pruebas mínimas

- Mes con datos.
- Año vacío.
- Cambio de vehículo.
