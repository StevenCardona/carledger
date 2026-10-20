# Spec: Alta y edición de vehículo (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-05` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-03`, `web-services-03`, `web-services-04` |

## Objetivo

Formulario móvil para crear/editar vehículo con catálogo y tres ejes de clasificación.

## Resultado esperado

Flujo por pasos o pantalla larga con teclado cómodo; selects nativos/modales; guardado con feedback.

## Alcance

- Catálogo encadenado.
- Alta y edición.
- Odómetro inicial y placa.

## Fuera de alcance

- OCR.

## Tecnologías

Expo, design system, cliente API.

## Contrato

Catálogo + POST/PUT vehicles.

## Interfaz y lógica

UI → cargar catálogo → submit → volver a lista/detalle.

## Validaciones

Obligatorios, odómetro ≥ 0, errores de placa.

## Estados

Carga catálogo, submit, error, éxito.

## Caché

Catálogo vía API.

## Seguridad

Sesión requerida.

## Criterios de aceptación

- [ ] Alta completa en dispositivo.
- [ ] Tres ejes separados.
- [ ] Edición persiste.
- [ ] Design system en inputs/chips.

## Pruebas mínimas

- Alta, edición, validación vacía.
