# Spec: Recordatorios (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-09` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-08` |

## Objetivo

Ver y gestionar recordatorios en móvil, con filas de vencimiento del design system.

## Resultado esperado

Lista de próximos vencimientos; alta simple; completar con un tap.

## Alcance

- Listado + alta + completar.
- Recurring costs en vista básica (lectura + alta simple).

## Fuera de alcance

- Push notifications.

## Tecnologías

Expo, design system (reminder rows), cliente API.

## Contrato

Reminders y recurring-costs.

## Interfaz y lógica

Lista → sheet/modal de alta → completar.

## Validaciones

Fecha o km; km ≥ actual.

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

## Pruebas mínimas

- Vacío, alta, completar.
