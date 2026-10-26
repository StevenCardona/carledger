> **Reglas que prevalecen** (diseño final §11): F2-06 — Misma regla que servicios; UI oculta bloque si faltan datos.

# Spec: Proyección de combustible (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-01` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-f2-01` |

## Objetivo

Mostrar en el portal la proyección de gasto en combustible del vehículo con datos del API.

## Resultado esperado

Bloque o sección en el detalle (y opcionalmente en Home al filtrar un vehículo) con costo proyectado mensual/anual, insumos (km/mes, consumo, precio) y estado “datos insuficientes” cuando aplique. Sin cifras inventadas.

## Alcance

- Consumir `GET` de proyección del spec `web-services-f2-01`.
- UI según design system (metric cards / callout).
- Empty/insufficient claros.

## Fuera de alcance

- Simulador de cambio (`web-ui-f2-03`).
- Edición manual de precio oficial (admin API).

## Tecnologías

Next.js, TanStack Query, design system, cliente API.

## Contrato

Endpoint de `web-services-f2-01` en [`api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Skeleton → fetch → mostrar métricas o mensaje de insuficiencia. Sin samples.

## Validaciones

Vehículo del usuario (404/403 del API).

## Estados

Carga, insuficiente, error, éxito.

## Caché

Respetar staleTime alineado al TTL del API.

## Seguridad

Ruta autenticada.

## Criterios de aceptación

- [ ] Con datos, se muestra la proyección del API.
- [ ] Sin datos, mensaje de insuficiencia (no ceros inventados).
- [ ] Design system aplicado.

## Pruebas mínimas

- Vehículo con proyección.
- Vehículo sin tanques llenos.
