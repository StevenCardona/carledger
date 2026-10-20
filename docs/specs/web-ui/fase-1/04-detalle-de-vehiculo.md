# Spec: Detalle de vehículo (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-04` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-03`, `web-services-04`, `web-services-05`, `web-services-06`, `web-services-07`, `web-services-08`, `web-services-09`, `web-services-10` |

## Objetivo

Página de detalle con resumen del periodo, pestañas por tipo de movimiento, línea de tiempo y próximos vencimientos. Todo desde el API; sin datos de ejemplo.

## Resultado esperado

Ruta `/vehicles/[id]`: el usuario ve métricas (utilidad, costo/km, consumo), historial mixto, pestañas con listados reales y recordatorios, con acciones para registrar gasto, tanqueo e ingreso (botones siempre arriba; abren diálogos). Puede eliminar el vehículo con confirmación (soft delete) y ver la foto real cuando existe `photoUrl`.

## Alcance

- Header del vehículo (foto/`photoUrl`, color, combustible, actividad, odómetro, placa, estado).
- Cards de métricas desde `GET /vehicles/{id}/summary` / `monthSummary`.
- Pestaña **Resumen**: historial filtrable + recordatorios + próximo servicio (desde reminders); icono de adjunto si el gasto tiene `attachmentId` (preview modal).
- Pestaña **Gastos**: todos los expenses que no son tanqueo (incluye mantenimiento); icono/color estables por categoría; filas de mantenimiento con tipo/notas/líneas; preview de factura/foto; editar/eliminar.
- Pestaña **Combustible**: `GET .../fuel-logs`; eliminar vía `DELETE /expenses/{expenseId}` (borra también el fuel_log).
- Pestaña **Ingresos**: listado; editar/eliminar.
- Baja desde portal: botón **Eliminar vehículo** → diálogo de confirmación → `DELETE /vehicles/{id}` → redirect a `/vehicles`.
- Atajos a formularios de captura (diálogos) y enlace a edición.
- Foto del vehículo en alta/edición (`POST /attachments` con `type: vehicle_photo`) — ver `web-ui-05` / formulario.

## Fuera de alcance

- Formulario completo de edición de ficha (spec `web-ui-05`).
- Edición de tanqueo (no hay `PUT /fuel-logs`).
- Pestaña Documentos suelta (los adjuntos se ven desde el gasto).
- Dashboard de flota / periodo (spec `web-ui-10` en Home `/`).

## Tecnologías

Next.js, design system, cliente `web-services`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

`GET /vehicles/{id}`, `GET /vehicles/{id}/summary`, expenses, fuel-logs, incomes, reminders; `GET /attachments/{id}` para preview; `PUT`/`DELETE` de expenses e incomes; `DELETE /vehicles/{id}` para baja.

## Interfaz y lógica

Secciones con estados vacíos reales → cablear cada pestaña al endpoint correspondiente. Sin modo `preview=sample` ni payloads mock en la UI.

## Validaciones

- Id inválido o 404 → página de no encontrado.
- Rango de summary por defecto: mes calendario actual.

## Estados

Carga (skeletons por sección), vacío por sección, error global o por sección, éxito.

## Caché

Confiar en invalidación del API; refrescar al volver de un alta.

## Seguridad

Ruta protegida; 404 si no es propietario.

## Criterios de aceptación

- [x] Resumen del mes visible desde el API.
- [x] Timeline muestra eventos ordenados por fecha.
- [x] Cada pestaña lista datos reales o vacío real.
- [x] Próximos recordatorios y próximo servicio desde reminders.
- [x] Atajos a gasto/tanqueo/ingreso arriba de las pestañas.
- [x] Design system aplicado (metric cards, badges).
- [x] Sin textos de ejemplo ni referencias a specs posteriores en la UI.
- [x] Baja de vehículo con confirmación y redirect a la lista.
- [x] Foto real cuando hay `photoUrl`; preview de adjunto en gasto.

## Pruebas mínimas

- Vehículo con datos mixtos en cada pestaña.
- Vehículo sin eventos.
- Id ajeno → 404.
- Editar/eliminar gasto e ingreso; eliminar tanqueo; preview de factura en gasto.
- Eliminar vehículo (confirmación → lista).
