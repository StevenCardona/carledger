# Spec: Registrar gasto (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-06` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-05`, `web-services-09` |

## Objetivo

Formulario rápido de gasto: monto, categoría, odómetro, fecha, foto opcional.

## Resultado esperado

Diálogo sobre el detalle del vehículo con URL `/vehicles/[id]?action=add-expense` (estado vía `nuqs`). Captura usable en pocos campos; éxito cierra el modal y refresca el timeline. La ruta legacy `/vehicles/[id]/expenses/new` redirige a esa query. Flujo corto (mismo objetivo UX que móvil: pocos segundos).

## Alcance

- Formulario con categorías del API (`GET /catalog/expense-categories`).
- Adjunto opcional (`POST /attachments`).
- `POST /vehicles/{id}/expenses`.

## Fuera de alcance

- Detalle profundo de `maintenance_items` (sección colapsable mínima o diferida).

## Tecnologías

Next.js, design system, upload a attachments si hay foto.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

Categorías, `POST` expenses, `POST` attachments.

## Interfaz y lógica

UI mock → cablear → opcional: subir foto primero → enviar gasto con `attachmentId`.

## Validaciones

- Monto > 0, categoría, odómetro, fecha.
- Mostrar error `ODOMETER_REGRESSION` en lenguaje claro.

## Estados

Carga submit, error, éxito (toast + redirect).

## Caché

No aplica en cliente; el API invalida summary.

## Seguridad

Ruta protegida; `vehicleId` del usuario.

## Criterios de aceptación

- [x] Gasto se crea y aparece en el detalle.
- [x] Foto opcional se asocia (`POST /attachments` + `attachmentId` en el gasto).
- [x] Odómetro inválido muestra mensaje claro.
- [x] Controles según design system.

## Pruebas mínimas

- Alta sin foto y con foto.
- Error de odómetro.
