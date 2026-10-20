# Spec: Registrar tanqueo (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-07` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-06` |

## Objetivo

Captura rápida de tanqueo (< 15 s): galones, precio, odómetro, switch tanque lleno.

## Resultado esperado

Total calculado en pantalla; prefill odómetro; submit a `POST /vehicles/{id}/fuel-logs`. Eliminar tanqueo desde el detalle vía `DELETE /expenses/{expenseId}` (el API limpia el `fuel_log`).

## Alcance

- Formulario compacto + switch tanque lleno.
- `POST /vehicles/{id}/fuel-logs`.
- Tipos de combustible del contrato cerrado del API.

## Fuera de alcance

- Proyecciones (Fase 2).
- `PUT /fuel-logs` (no existe en el contrato).

## Tecnologías

Expo, design system (switch), cliente API.

## Contrato

POST fuel-logs. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Prefill odómetro → calcular total → submit → detalle. Sin datos inventados.

## Validaciones

Galones/precio > 0; tipo combustible; odómetro.

## Estados

Carga, error, éxito.

## Caché

No aplica.

## Seguridad

Sesión + ownership vía API.

## Criterios de aceptación

- [ ] Alta en flujo corto (< 15 s objetivo).
- [ ] Tanque lleno se envía correctamente.
- [ ] Total visible antes de guardar.
- [ ] Error de odómetro visible.

## Pruebas mínimas

- Lleno / no lleno.
- Validaciones.
