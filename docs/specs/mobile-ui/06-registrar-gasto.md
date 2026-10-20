# Spec: Registrar gasto (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-06` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-04`, `web-services-05`, `web-services-09` |

## Objetivo

Captura rápida de gasto en menos de 15 segundos: monto, categoría, odómetro, foto opcional.

## Resultado esperado

Pantalla mínima con teclado numérico prioritario; cámara/galería vía `expo-image-picker`; éxito vuelve al detalle.

## Alcance

- Formulario compacto.
- Foto opcional (image-picker → attachments → expense).
- Prefill de odómetro con `odometro_actual` del vehículo.

## Fuera de alcance

- OCR de factura.

## Tecnologías

Expo, expo-image-picker, design system, cliente API.

## Contrato

Categories, attachments, POST expenses.

## Interfaz y lógica

1. UI mock enfocada en velocidad.
2. Prefill odómetro.
3. Foto opcional en paralelo mental del usuario (un tap).
4. Submit.

## Validaciones

Monto, categoría, odómetro; mensaje claro si regresión.

## Estados

Carga de submit/upload, error, éxito.

## Caché

No aplica.

## Seguridad

Tokens en SecureStore; solo vehículos propios.

## Criterios de aceptación

- [ ] Flujo completo medible en < 15 s en condiciones normales (usuario familiarizado).
- [ ] Prefill de odómetro.
- [ ] Foto opcional asociada.
- [ ] Error de odómetro comprensible.

## Pruebas mínimas

- Alta sin foto / con foto.
- Odómetro inválido.
