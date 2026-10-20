# Spec: Alta y edición de vehículo (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-05` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-03`, `web-services-03`, `web-services-04`, `web-services-09` |

## Objetivo

Formulario móvil para crear/editar vehículo con catálogo, tres ejes de clasificación y foto opcional.

## Resultado esperado

Flujo por pasos o pantalla larga con teclado cómodo; selects nativos/modales; foto vía image-picker → `POST /attachments` (`vehicle_photo`); guardado con feedback. Sin datos inventados en selects (solo catálogo API).

## Alcance

- Catálogo encadenado: makes → models → trims (trim opcional).
- Clase, servicio y actividad por separado; cambio de actividad con `POST .../activities` en edición.
- Alta y edición (`POST`/`PUT /vehicles`).
- Odómetro inicial, placa, color, combustible, ciudad de matrícula (campos alineados a `web-ui-05`).
- Foto opcional del vehículo.

## Fuera de alcance

- OCR (Fase 3).

## Tecnologías

Expo, expo-image-picker, design system, cliente API.

## Contrato

Catálogo + POST/PUT vehicles + attachments + activities. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

UI → cargar catálogo → submit → volver a lista/detalle. Empty de catálogo = error/reintento, no mock.

## Validaciones

Obligatorios, odómetro ≥ 0, errores de placa duplicada visibles.

## Estados

Carga catálogo, submit, error, éxito.

## Caché

Catálogo vía API (Redis en backend cuando esté activo).

## Seguridad

Sesión + perfil completo.

## Criterios de aceptación

- [ ] Alta completa en dispositivo.
- [ ] Tres ejes separados.
- [ ] Edición persiste; actividad cambia con el endpoint de activities.
- [ ] Foto opcional asociada cuando se elige.
- [ ] Design system en inputs/chips.

## Pruebas mínimas

- Alta, edición, validación vacía, placa duplicada.
