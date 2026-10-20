# Spec: Recordatorios (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-09` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-08` |

## Objetivo

Ver y gestionar recordatorios en móvil, con filas de vencimiento del design system; costos recurrentes básicos.

## Resultado esperado

Lista de próximos vencimientos; alta simple; completar con un tap (`PUT /reminders/{id}`). Recurring costs: listado + alta (`GET`/`POST .../recurring-costs`). Edición de recurring cost (`PUT`) opcional si cabe en el sheet; si no, documentar como pendiente alineado a web.

## Alcance

- Listado + alta + completar reminders.
- Recurring costs: lectura + alta simple.
- Semántica de color por proximidad (design system).

## Fuera de alcance

- Push notifications (Fase 2 móvil).
- Ingesta automática de reglas de pico y placa (Fase 2 backend).

## Tecnologías

Expo, design system (reminder rows), cliente API.

## Contrato

Reminders y recurring-costs. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Lista → sheet/modal de alta → completar. Empty real con CTA.

## Validaciones

Fecha o km; km ≥ odómetro actual.

## Estados

Skeleton, vacío, error, éxito.

## Caché

No aplica.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Lista con días restantes / semántica de color.
- [ ] Alta y completar funcionan.
- [ ] Vacío con CTA.
- [ ] Recurring costs listables y creables.

## Pruebas mínimas

- Vacío, alta, completar.
