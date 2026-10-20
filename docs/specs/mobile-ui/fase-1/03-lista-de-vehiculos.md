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

Tarjetas según design system (foto/`photoUrl` o placeholder, marca/modelo, color, combustible, actividad, `monthSummary`); skeleton al cargar; vacío real con CTA. FAB o botón para agregar. Sin payloads de ejemplo.

## Alcance

- `GET /vehicles` (incluye `monthSummary` y `upcomingReminderCount`).
- Pull-to-refresh.
- Navegación a detalle y alta.
- Filtros/sort ligeros en cliente si no sobrecargan el uso a una mano.

## Fuera de alcance

- Comparador de flota (Fase 2).
- Dashboard denso de Home web (`web-ui-10`).

## Tecnologías

Expo, expo-router, design system, cliente API propio.

## Contrato

`GET /vehicles`. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

Skeleton → fetch → tarjetas. Acciones rápidas opcionales (gasto/tanqueo) desde la tarjeta si no sobrecarga la UI. Empty = cero vehículos del usuario.

## Validaciones

Sesión + perfil completo requeridos.

## Estados

Skeleton, vacío, error con reintento, éxito.

## Caché

Revalidar en focus/refresh; no cache local stale agresivo.

## Seguridad

Bearer desde SecureStore.

## Criterios de aceptación

- [ ] Vacío y con datos correctos desde el API.
- [ ] Pull-to-refresh actualiza métricas.
- [ ] Tap abre detalle.
- [ ] Design system (cards, Number style).
- [ ] Sin textos ni payloads de ejemplo.

## Pruebas mínimas

- Vacío, con datos, error de red.
