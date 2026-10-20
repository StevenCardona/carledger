# Spec: Vehículos y propiedad

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-04` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-03` |

## Objetivo

Permitir al usuario autenticado con perfil completo crear, listar, actualizar y archivar vehículos, con un solo propietario activo e historial en `vehicle_ownerships`, y gestionar el cambio de actividad.

## Resultado esperado

CRUD de vehículos filtrado por ownership. Alta crea ownership activo + actividad inicial. Baja = soft delete (`deleted_at`) + `status = inactive`. Cambio de actividad cierra la vigente y abre otra. Rutas de dominio responden `403` si el perfil está incompleto.

## Alcance

- Tablas `vehicles`, `vehicle_ownerships`, `vehicle_activities` y `vehicle_field_changes` ya existen. No crear esquema nuevo.
- Endpoints según [`docs/context/dominio/api.md`](../../../context/dominio/api.md).
- `GET /vehicles` incluye resumen del mes en curso embebido (`monthSummary`), más `color`, `fuelType`, `currentActivity` y `upcomingReminderCount` para la tarjeta de lista.
- Filtro de perfil incompleto (`PROFILE_INCOMPLETE`) en rutas de dominio; excepciones: health, `users/me`, webhook.

## Fuera de alcance

- Transferencia de propiedad entre usuarios (Fase 2).
- Verificación con foto (Fase 3).
- Hoja de vida pública.
- Fórmulas definitivas de summary (spec 10); este spec solo embebe el campo.

## Tecnologías

ASP.NET Core, EF Core, JWT validation, OpenAPI.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta | Notas |
| --- | --- | --- |
| `GET` | `/vehicles` | Solo del usuario; incluye `monthSummary` |
| `POST` | `/vehicles` | Vehículo + ownership + actividad inicial |
| `GET` | `/vehicles/{id}` | 404 si no es propietario activo |
| `PUT` | `/vehicles/{id}` | Actualiza + `vehicle_field_changes` |
| `DELETE` | `/vehicles/{id}` | Soft delete + `status = inactive` |
| `GET` | `/vehicles/{id}/activities` | Historial |
| `POST` | `/vehicles/{id}/activities` | Cierra vigente y abre nueva |

## Interfaz y lógica

1. Validar JWT y perfil completo.
2. Al crear: insertar vehículo, ownership (`ended_on` null), actividad inicial.
3. Listado excluye soft-deleted.
4. DELETE marca `deleted_at` y `status = inactive`.
5. PUT escribe filas append-only en `vehicle_field_changes`.
6. POST activities: poner `ended_on` en la vigente y crear la nueva.

## Validaciones

- JWT obligatorio; perfil incompleto → `403`.
- Placa: normalizar mayúsculas; unicidad entre activos.
- Odómetro inicial ≥ 0.
- `trimId`, `vehicleClassId`, `serviceTypeId` deben existir.
- Actividad inicial obligatoria en el alta.

## Estados

`200`/`201`; `400`; `401`/`403`; `404`; `409` placa duplicada.

## Caché

Invalidar `vehicle-summary` del vehículo si la clave ya existiera al mutar. El listado no cachea de forma obligatoria en este spec.

## Seguridad

Propietario activo obligatorio. Acceso ajeno → `404`. Perfil incompleto → `403`.

## Criterios de aceptación

- [x] Usuario A crea un vehículo y lo ve en su listado.
- [x] Usuario B no puede leer ni editar el vehículo de A (`404`).
- [x] Solo un ownership activo por vehículo.
- [x] Soft delete + `inactive` oculta el vehículo del listado activo.
- [x] Actividad inicial queda registrada; cambio de actividad cierra la anterior.
- [x] Perfil incompleto recibe `403` en estas rutas.
- [x] `PUT` genera filas en `vehicle_field_changes`.

## Pruebas mínimas

- CRUD feliz.
- Acceso cruzado entre usuarios.
- Placa duplicada.
- Odómetro negativo.
- Perfil incompleto → 403.
- Cambio de actividad.
