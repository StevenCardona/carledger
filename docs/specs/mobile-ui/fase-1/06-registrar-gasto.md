# Spec: Registrar gasto (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-06` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-05`, `web-services-09` |

## Objetivo

Captura rápida de gasto en menos de 15 segundos: monto, categoría, odómetro, foto opcional. Edición del gasto desde el detalle cuando aplique.

## Resultado esperado

Pantalla o sheet mínima con teclado numérico prioritario; cámara/galería vía `expo-image-picker`; éxito vuelve al detalle. Categorías desde `GET /catalog/expense-categories`.

## Alcance

- Formulario compacto (alta y edición vía `POST`/`PUT`).
- Foto opcional (image-picker → `POST /attachments` → `attachmentId` en el gasto).
- Prefill de odómetro con el odómetro actual del vehículo.

## Fuera de alcance

- OCR de factura.

## Tecnologías

Expo, expo-image-picker, design system, cliente API.

## Contrato

Categories, attachments, POST/PUT expenses. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

1. UI enfocada en velocidad (esqueleto + vacío, sin mock de categorías).
2. Prefill odómetro.
3. Foto opcional en un tap.
4. Submit e invalidar queries del detalle.

## Validaciones

Monto, categoría, odómetro; mensaje claro si `ODOMETER_REGRESSION`.

## Estados

Carga de submit/upload, error, éxito.

## Caché

No aplica en cliente.

## Seguridad

Tokens en SecureStore; solo vehículos propios.

## Criterios de aceptación

- [ ] Flujo completo medible en < 15 s en condiciones normales (usuario familiarizado).
- [ ] Prefill de odómetro.
- [ ] Foto opcional asociada.
- [ ] Error de odómetro comprensible.
- [ ] Edición desde detalle cuando se abra el mismo formulario.

## Pruebas mínimas

- Alta sin foto / con foto.
- Odómetro inválido.
