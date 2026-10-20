# Spec: Registrar ingreso (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-08` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-07` |

## Objetivo

Captura rápida de ingreso: monto, periodo, actividad, fecha. Edición desde el detalle cuando aplique.

## Resultado esperado

Formulario corto; selector de actividad desde `GET /vehicles/{id}/activities`; éxito al detalle; utilidad del mes se actualiza al volver.

## Alcance

- Formulario móvil (alta y edición vía `POST`/`PUT`).
- `POST /vehicles/{id}/incomes` y `PUT /incomes/{id}`.
- Actividades del vehículo.

## Fuera de alcance

- Repartos / conductores.

## Tecnologías

Expo, design system, cliente API.

## Contrato

POST/PUT incomes + GET activities. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

UI → cablear → redirect detalle. Sin actividades mock.

## Validaciones

Monto > 0; periodo; actividad vigente o explícita.

## Estados

Carga, error, éxito.

## Caché

No aplica.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Ingreso guardado y visible al volver.
- [ ] Actividad seleccionable desde el API.
- [ ] Edición desde detalle cuando se abra el mismo formulario.

## Pruebas mínimas

- Alta válida.
- Validación monto.
