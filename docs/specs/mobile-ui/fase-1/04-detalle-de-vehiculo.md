# Spec: Detalle de vehículo (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-04` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-03`, `web-services-04`, `web-services-05`, `web-services-06`, `web-services-07`, `web-services-08`, `web-services-09`, `web-services-10` |

## Objetivo

Detalle móvil con resumen, secciones por tipo de movimiento, timeline corta y vencimientos, priorizando acciones de captura.

## Resultado esperado

Botones grandes / accesibles para gasto, tanqueo e ingreso. Métricas del mes desde el API. Próximos recordatorios. Foto real cuando hay `photoUrl`. Baja de vehículo con confirmación. Sin datos inventados.

## Alcance

- Header: foto/`photoUrl`, placa, odómetro, color, combustible, actividad.
- Summary del mes (`GET /vehicles/{id}/summary` / `monthSummary`).
- Secciones o tabs: resumen (timeline mixta), gastos, combustible, ingresos — datos de los listados del API.
- Recordatorios próximos; enlace a pantalla de recordatorios.
- CTAs de captura; enlace a edición.
- Baja: `DELETE /vehicles/{id}` con confirmación → volver a lista.
- Editar/eliminar gasto e ingreso; eliminar tanqueo vía `DELETE /expenses/{expenseId}`.
- Preview de adjunto de gasto cuando exista `attachmentId`.

## Fuera de alcance

- Dashboard anual denso de web (`web-ui-10` en `/`).
- Edición de galones de tanqueo (no hay `PUT /fuel-logs`).
- Estado reglamentario desde reglas de referencia (tras `web-services-11`).

## Tecnologías

Expo, design system, cliente API.

## Contrato

`GET /vehicles/{id}`, summary, expenses, fuel-logs, incomes, reminders, attachments; `PUT`/`DELETE` expenses e incomes; `DELETE /vehicles/{id}`. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Skeleton por bloque → cablear cada sección → CTAs de captura siempre visibles (sticky o header). Empty real por sección.

## Validaciones

404 → pantalla no encontrado.

## Estados

Carga, vacío por sección, error, éxito.

## Caché

Refrescar al volver de un alta o edición.

## Seguridad

Ruta protegida; ownership vía API.

## Criterios de aceptación

- [ ] Métricas visibles desde el API.
- [ ] Timeline / secciones con datos reales o vacío real.
- [ ] CTAs a gasto/tanqueo/ingreso.
- [ ] Recordatorios próximos desde reminders.
- [ ] Baja con confirmación.
- [ ] Sin payloads de ejemplo.

## Pruebas mínimas

- Con datos y sin eventos.
- Navegación a captura.
- Eliminar gasto / ingreso.
