> **Reglas que prevalecen** (diseño final §11): F2-05 — UI generar/aceptar código; sin transferir notas privadas.

# Spec: Transferencia de propiedad (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-05` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-f2-05` |

## Objetivo

Flujo web para iniciar, cancelar, aceptar o rechazar la transferencia de un vehículo a otro usuario.

## Resultado esperado

Desde el detalle (dueño): iniciar transferencia con email/identificador del destinatario. Bandeja o sección “Transferencias pendientes” para aceptar/rechazar. Tras aceptar, el vehículo desaparece de la lista del emisor y aparece en la del receptor con el historial intacto.

## Alcance

- UI de iniciar / cancelar (dueño).
- UI de aceptar / rechazar (destinatario).
- Feedback claro de estados (pending, accepted, rejected, cancelled).

## Fuera de alcance

- Notaría / RUNT.
- Permisos de conductor.

## Tecnologías

Next.js, RHF+Zod, design system, cliente API.

## Contrato

Ownership-transfers de `web-services-f2-05`.

## Interfaz y lógica

Diálogos de confirmación; invalidar queries de lista/detalle tras cambio. Sin datos inventados.

## Validaciones

Email/id requerido; errores 409 visibles.

## Estados

Carga, pending, success, error.

## Caché

Invalidar `vehicles` y detalle al aceptar.

## Seguridad

Rutas autenticadas; no mostrar historial a quien no es dueño.

## Criterios de aceptación

- [ ] Dueño inicia y puede cancelar.
- [ ] Destinatario acepta y ve el vehículo con historial.
- [ ] Emisor deja de ver el vehículo en su lista.
- [ ] Design system en confirmaciones destructivas/críticas.

## Pruebas mínimas

- Transfer feliz.
- Rechazo.
- Cancelación.
