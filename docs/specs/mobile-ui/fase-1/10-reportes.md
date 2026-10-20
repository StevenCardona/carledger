# Spec: Resumen corto (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-10` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-10` |

## Objetivo

Ofrecer un resumen consultivo corto del periodo (mes o selector simple), sin el dashboard denso de web.

## Resultado esperado

Pantalla liviana: utilidad, gastos, ingresos, costo/km, consumo, km. Sin tablas densas ni exportación. Copy opcional “ver más en la web” apuntando al Home web (`/`), sin deep link obligatorio.

## Alcance

- Selector de mes (o from/to simple).
- Cards de métricas desde `GET /vehicles/{id}/summary`.
- Ámbito: un vehículo (flota completa queda en web `web-ui-10`).

## Fuera de alcance

- Dashboard de flota y gráficas densas de web (`web-ui-10` en `/`).
- Exportar PDF/Excel (Fase 2).
- Gráficas complejas.

## Tecnologías

Expo, design system (metric cards), cliente API.

## Contrato

`GET /vehicles/{id}/summary?from=&to=`. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Skeleton de métricas → fetch → vacío si todo en cero/null con mensaje claro. Sin payloads de ejemplo.

## Validaciones

Vehículo propio; rango válido.

## Estados

Carga, vacío, error, éxito.

## Caché

Summary 5 min en API (cuando Redis esté activo); pull-to-refresh en cliente.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Métricas del mes visibles desde el API.
- [ ] Cambio de mes actualiza datos.
- [ ] No hay exportación ni tabla contable completa.
- [ ] Design system para montos y tendencias.
- [ ] Sin datos inventados.

## Pruebas mínimas

- Mes con datos.
- Mes sin movimientos.
- Refresh.
