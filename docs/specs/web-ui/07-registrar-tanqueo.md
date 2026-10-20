# Spec: Registrar tanqueo (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-07` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-06` |

## Objetivo

Formulario de tanqueo: galones, precio por galón, odómetro, tanque lleno, tipo de combustible.

## Resultado esperado

Ruta `/vehicles/[id]/fuel/new`. Alta rápida; muestra total calculado (galones × precio) antes de enviar.

## Alcance

- Formulario + switch “tanque lleno”.
- `POST /vehicles/{id}/fuel-logs`.

## Fuera de alcance

- Proyección de combustible (Fase 2).

## Tecnologías

Next.js, design system (switch, inputs).

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../context/dominio/api.md) — `POST` fuel-logs.

## Interfaz y lógica

Calcular total en cliente como ayuda visual; el servidor confirma el monto.

## Validaciones

Galones y precio > 0; odómetro; tipo en lista cerrada.

## Estados

Carga, error, éxito + redirect al detalle.

## Caché

No aplica en cliente.

## Seguridad

Ruta protegida.

## Criterios de aceptación

- [ ] Tanqueo con tanque lleno se guarda.
- [ ] Total mostrado coincide con lo persistido (salvo redondeo documentado).
- [ ] Error de odómetro visible.

## Pruebas mínimas

- Alta lleno / no lleno.
- Validación de campos.
