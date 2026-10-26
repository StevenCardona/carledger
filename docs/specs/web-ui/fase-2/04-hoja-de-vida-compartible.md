> **Reglas que prevalecen** (diseño final §11): F2-01 + F2-02 — Interruptores placa/montos/proveedores; texto factura en gasto; página pública /h/{slug}.

# Spec: Hoja de vida compartible (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-04` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-04`, `web-services-f2-04` |

## Objetivo

Permitir al dueño crear, copiar y revocar un enlace público de historial del vehículo.

## Resultado esperado

Desde el detalle: acción “Compartir historial” → crea link → copia URL; lista de links activos con revocar. Ruta pública de solo lectura que renderiza la hoja sin shell autenticado completo (o layout mínimo).

## Alcance

- UI autenticada: crear / copiar / revocar.
- Página pública `/h/[token]` (o similar) que consume el GET público.
- Sin insignias de verificación (Fase 3).

## Fuera de alcance

- Transferencia de propiedad.
- Edición del historial desde el link público.

## Tecnologías

Next.js, design system, cliente API (público sin Bearer).

## Contrato

Share-links de `web-services-f2-04`.

## Interfaz y lógica

Detalle → diálogo → API → clipboard. Página pública: skeleton → datos o 410. Sin inventar historial.

## Validaciones

Mensajes de expirado/revocado.

## Estados

Carga, éxito, expirado, error.

## Caché

Página pública: no cachear PII; revalidate corto.

## Seguridad

No pedir login en la vista pública; no filtrar datos del dueño.

## Criterios de aceptación

- [ ] Crear y copiar enlace.
- [ ] Vista pública muestra historial del API.
- [ ] Revocar deja de servir datos.
- [ ] Sin insignias de Fase 3.

## Pruebas mínimas

- Flujo crear → abrir en incógnito → revocar.
