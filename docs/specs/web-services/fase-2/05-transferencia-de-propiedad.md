> **Reglas que prevalecen** (diseño final §11): F2-05 — Código 7 días; historial en vehículo; dueño anterior pierde acceso; membresías revocadas; calificaciones privadas no se transfieren.

# Spec: Transferencia de propiedad

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-05` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-04`, `web-services-02` |

## Objetivo

Transferir un vehículo a otro usuario de CarLedger de forma que el historial (gastos, tanqueos, ingresos, reminders, adjuntos) viaje con el carro.

## Resultado esperado

Flujo de transferencia (invitar / aceptar) que cambia el propietario activo sin borrar el historial ni recrear el vehículo.

## Alcance

- Modelo: historial de ownership (tabla `vehicle_ownerships` o campos `owner_user_id` + eventos append-only — decidir en implementación y documentar en `modelo-de-datos.md`).
- Endpoints: iniciar transferencia (dueño actual + identificador del destinatario: email Clerk o user id), aceptar/rechazar (destinatario), cancelar (dueño).
- Tras aceptar: el dueño anterior pierde acceso de escritura; el nuevo es el único propietario activo.
- Soft-delete y listados respetan el dueño actual.

## Fuera de alcance

- Notarización legal o RUNT.
- Hoja de vida pública (puede coexistir; spec f2-04).
- Conductores / permisos de flota.

## Tecnologías

ASP.NET Core, EF Core, migraciones, transacciones.

## Contrato

Publicar en `api.md`. Forma sugerida bajo `/vehicles/{id}/ownership-transfers`.

## Interfaz y lógica

Transacción: cerrar ownership actual → abrir ownership nuevo → invalidar caches del vehículo.

## Validaciones

- Solo dueño actual inicia.
- Destinatario existe en `users` (o se crea JIT tras aceptar con Clerk).
- No transferir vehículo soft-deleted.
- Un solo transfer pendiente a la vez.

## Estados

`201`/`200`; `400`; `401`/`403`; `404`; `409` conflicto.

## Caché

Invalidar `vehicle-summary` y listados afectados.

## Seguridad

JWT; no filtrar historial a no-dueños; auditar quién inició/aceptó.

## Criterios de aceptación

- [ ] Tras aceptar, el nuevo dueño ve el historial completo.
- [ ] El dueño anterior ya no lista ni muta el vehículo.
- [ ] Gastos/tanqueos previos siguen ligados al mismo `vehicleId`.
- [ ] Modelo y contrato documentados.

## Pruebas mínimas

- Transfer feliz A→B.
- Rechazo / cancelación.
- Intento de transfer concurrente → 409.
