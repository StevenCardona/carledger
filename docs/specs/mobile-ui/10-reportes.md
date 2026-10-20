# Spec: Reportes / resumen corto (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-10` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-10` |

## Objetivo

Ofrecer un resumen consultivo corto del periodo (mes o personalizado simple), sin el reporte contable completo de web.

## Resultado esperado

Pantalla liviana: utilidad, gastos, ingresos, costo/km, consumo. Sin tablas densas ni exportación.

## Alcance

- Selector de mes (o from/to simple).
- Cards de métricas desde `GET /vehicles/{id}/summary`.
- Link opcional “ver más en la web” (copy), sin deep link obligatorio.

## Fuera de alcance

- Desglose anual detallado (web-ui-09).
- Exportar PDF/Excel.
- Gráficas complejas.

## Tecnologías

Expo, design system (metric cards), cliente API.

## Contrato

`GET /vehicles/{id}/summary?from=&to=`.

## Interfaz y lógica

Skeleton de métricas → fetch → vacío si todo en cero/null con mensaje claro.

## Validaciones

Vehículo propio; rango válido.

## Estados

Carga, vacío, error, éxito.

## Caché

Summary 5 min en API; pull-to-refresh en cliente.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Métricas del mes visibles.
- [ ] Cambio de mes actualiza datos.
- [ ] No hay exportación ni tabla contable completa.
- [ ] Design system para montos y tendencias.

## Pruebas mínimas

- Mes con datos.
- Mes sin movimientos.
- Refresh.
