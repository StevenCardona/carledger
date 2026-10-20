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

Total calculado en pantalla; prefill odómetro; submit a fuel-logs.

## Alcance

- Formulario compacto + switch.
- `POST /vehicles/{id}/fuel-logs`.

## Fuera de alcance

- Proyecciones.

## Tecnologías

Expo, design system (switch), cliente API.

## Contrato

POST fuel-logs.

## Interfaz y lógica

Prefill odómetro → calcular total → submit → detalle.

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

## Pruebas mínimas

- Lleno / no lleno.
- Validaciones.
