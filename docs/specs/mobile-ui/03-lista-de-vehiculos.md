# Spec: Lista de vehículos (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-03` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-01`, `mobile-ui-02`, `web-services-04`, `web-services-10` |

## Objetivo

Lista táctil de vehículos con utilidad/costo del mes y acceso rápido al detalle y a captura.

## Resultado esperado

Tarjetas según design system; skeleton al cargar; vacío con CTA. FAB o botón para agregar.

## Alcance

- `GET /vehicles` + summary del mes.
- Pull-to-refresh.
- Navegación a detalle y alta.

## Fuera de alcance

- Comparador de flota.

## Tecnologías

Expo, expo-router, design system, cliente API propio.

## Contrato

Igual que web-ui contra `web-services` (cliente independiente).

## Interfaz y lógica

Skeleton → fetch → tarjetas. Acciones rápidas opcionales (gasto/tanqueo) desde la tarjeta si no sobrecarga la UI.

## Validaciones

Sesión requerida.

## Estados

Skeleton, vacío, error con reintento, éxito.

## Caché

Revalidar en focus/refresh; no cache local stale agresivo.

## Seguridad

Bearer desde SecureStore.

## Criterios de aceptación

- [ ] Vacío y con datos correctos.
- [ ] Pull-to-refresh actualiza métricas.
- [ ] Tap abre detalle.
- [ ] Design system (cards, Number style).

## Pruebas mínimas

- Vacío, con datos, error de red.
