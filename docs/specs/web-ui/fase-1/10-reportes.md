# Spec: Home / dashboard de control (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-10` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-10` |

## Objetivo

Pantalla de entrada de la app: control de gastos, ingresos, utilidad, eficiencia y vencimientos — por flota o por un vehículo — con más detalle que el resumen móvil.

## Resultado esperado

Ruta **`/`** (Inicio): el usuario elige ámbito (toda la flota o un vehículo) y periodo (mes o año) y ve un dashboard consultivo. Feature en `features/home/`. Sin exportación aún. La antigua ruta `/reports` redirige a `/`.

## Alcance

- Selectores en una fila: ámbito, periodo, año, mes.
- KPIs (gastos, ingresos, utilidad, costo/km, consumo, km) con variación vs periodo anterior cuando aplica.
- Comparativo por vehículo en modo flota.
- Gráficas CSS por categoría / mes + ingresos vs gastos + participación.
- Vencimientos pendientes y listas densas de movimientos del periodo.
- Uso de `GET /vehicles/{id}/summary` y listados filtrados (agregación de flota en cliente).

## Fuera de alcance

- Exportar PDF/Excel (Fase 2).
- Rango de fechas libre (sigue mes/año).

## Tecnologías

Next.js, design system, cliente API.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md) — summary + expenses + incomes + reminders.

## Interfaz y lógica

Dashboard en Home → cablear → vacío si no hay vehículos o movimientos.

## Validaciones

Rango válido; vehículos del usuario.

## Estados

Carga, vacío (sin vehículos / sin periodo), error, éxito con datos.

## Caché

Summary cacheado 5 min en API (cuando Redis esté activo).

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [x] Vista mensual y anual funcionan.
- [x] Métricas coinciden con el summary del API (o agregación de flota).
- [x] Desglose por categoría visible cuando hay gastos.
- [x] Modo flota con tabla comparativa.
- [x] Sin exportación en este spec.
- [x] Ruta canónica `/`; sin ítem de menú “Reportes”.

## Pruebas mínimas

- Mes con datos (flota y un vehículo).
- Año vacío.
- Cambio de ámbito / periodo.
