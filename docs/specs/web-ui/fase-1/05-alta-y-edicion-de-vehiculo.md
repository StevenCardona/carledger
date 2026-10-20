# Spec: Alta y edición de vehículo (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-05` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-03`, `web-services-03`, `web-services-04` |

## Objetivo

Formulario para crear y editar un vehículo con catálogo y los tres ejes de clasificación.

## Resultado esperado

Rutas `/vehicles/new` y `/vehicles/[id]/edit`: wizard o formulario único (marca/modelo/versión, clase, servicio, actividad, placa, odómetro). Tras guardar, redirect al detalle o lista.

## Alcance

- Selects encadenados del catálogo.
- Campos de identificación y odómetro inicial.
- Crear (`POST /vehicles`) y editar (`PUT /vehicles/{id}`).
- Actividad inicial en el alta; cambio de actividad vía `POST /vehicles/{id}/activities` cuando el producto lo permita en edición.
- Validación de cliente + errores del API.

## Fuera de alcance

- OCR de tarjeta.
- Transferencia de propiedad.

## Tecnologías

Next.js, design system (inputs, selects, chips), cliente API.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

Catálogo GET + `POST`/`PUT /vehicles` (+ activities si aplica).

## Interfaz y lógica

UI con mock → cablear catálogo → submit. Chips/selects según design system.

## Validaciones

- Campos obligatorios marcados.
- Odómetro ≥ 0.
- Consentimiento de datos del vehículo ya cubierto por la cuenta; no pedir de nuevo.

## Estados

Carga de catálogo (skeleton), error de submit, éxito con redirect.

## Caché

Catálogo puede beneficiarse del caché del API.

## Seguridad

Ruta protegida; perfil completo.

## Criterios de aceptación

- [x] Alta crea el vehículo y aparece en la lista.
- [x] Selects marca → modelo → trim funcionan.
- [x] Clase, servicio y actividad se capturan por separado.
- [x] Edición persiste cambios.
- [x] Errores de placa duplicada se muestran.

## Pruebas mínimas

- Alta feliz.
- Cadena de selects.
- Placa duplicada.
