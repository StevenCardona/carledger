# Spec: Detalle de vehículo (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-04` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-03`, `web-services-04`, `web-services-08`, `web-services-10` |

## Objetivo

Detalle móvil con resumen, timeline corta y vencimientos, priorizando acciones de captura.

## Resultado esperado

Botones grandes / accesibles para gasto, tanqueo e ingreso. Métricas del mes. Próximos recordatorios.

## Alcance

- Summary del mes.
- Últimos N eventos.
- Recordatorios próximos.
- Navegación a formularios de captura.

## Fuera de alcance

- Reportes anuales detallados (ver spec 09 móvil: resumen corto).

## Tecnologías

Expo, design system, cliente API.

## Contrato

Mismos GET de detalle/summary/listados que web.

## Interfaz y lógica

Skeleton por bloque → cablear → CTAs de captura siempre visibles (sticky o header).

## Validaciones

404 → pantalla no encontrado.

## Estados

Carga, vacío por sección, error, éxito.

## Caché

Refrescar al volver de un alta.

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [ ] Métricas visibles.
- [ ] Timeline corta.
- [ ] CTAs a gasto/tanqueo/ingreso.
- [ ] Recordatorios próximos.

## Pruebas mínimas

- Con datos y sin eventos.
- Navegación a captura.
