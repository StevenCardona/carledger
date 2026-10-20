# Spec: Registrar ingreso (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-08` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-07` |

## Objetivo

Captura rápida de ingreso: monto, periodo, actividad, fecha.

## Resultado esperado

Formulario corto; éxito al detalle; utilidad del mes se actualiza al volver.

## Alcance

- Formulario móvil.
- `POST /vehicles/{id}/incomes`.

## Fuera de alcance

- Repartos / conductores.

## Tecnologías

Expo, design system, cliente API.

## Contrato

POST incomes + actividades del vehículo.

## Interfaz y lógica

UI → cablear → redirect detalle.

## Validaciones

Monto > 0; periodo; actividad.

## Estados

Carga, error, éxito.

## Caché

No aplica.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Ingreso guardado y visible al volver.
- [ ] Actividad seleccionable.

## Pruebas mínimas

- Alta válida.
- Validación monto.
