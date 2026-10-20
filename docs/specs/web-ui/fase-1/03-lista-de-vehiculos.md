# Spec: Lista de vehículos (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-03` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-01`, `web-ui-02`, `web-services-04`, `web-services-10` |

## Objetivo

Mostrar las tarjetas de vehículos del usuario con utilidad o costo del mes, y acceso al detalle o al alta.

## Resultado esperado

Página autenticada en `/vehicles` con grid/lista de tarjetas según design system (foto/placeholder, nombre, año/marca/modelo, color, combustible, actividad, métricas). Esqueleto al cargar; vacío con CTA para agregar vehículo. Sin datos de ejemplo en pantalla.

## Alcance

- `GET /vehicles` con `monthSummary`, `color`, `fuelType`, `currentActivity` y `upcomingReminderCount` (contrato en `api.md`).
- KPI de flota: suma de gastos/ingresos/utilidad del mes + total de vencimientos próximos.
- Navegación a detalle (`/vehicles/[id]`) y a alta (`/vehicles/new`).
- Esqueleto, vacío, error, éxito desde la respuesta real del API.

## Fuera de alcance

- Comparador entre vehículos (Fase 2).
- Filtros avanzados de flota.

## Tecnologías

Next.js, TypeScript, Tailwind + design system, cliente a `web-services`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md) — `GET /vehicles`.

## Interfaz y lógica

1. Fetch autenticado a `GET /vehicles`.
2. CTA “Agregar vehículo” → `/vehicles/new`.
3. Click en tarjeta → `/vehicles/[id]`.
4. Filtros por clase y orden por utilidad en cliente.

## Validaciones

- Sesión y perfil completo (guards existentes).
- Manejar `monthSummary` con métricas `null` (mostrar “—” o costo 0 según diseño).

## Estados

- Carga: skeleton de tarjetas.
- Vacío: mensaje + botón alta.
- Error: reintento automático y luego recarga manual.
- Éxito: tarjetas con métricas (verde utilidad / rojo costo según design system).

## Caché

Usa la del API (summary 5 min). En cliente, revalidar al volver a la página.

## Seguridad

Bearer token. Sin datos de otros usuarios (el API filtra).

## Criterios de aceptación

- [x] Con 0 vehículos se ve estado vacío y CTA.
- [x] Con N vehículos se ven N tarjetas con métrica del mes, modelo, color, combustible y actividad.
- [x] KPI de flota suman `monthSummary` y vencimientos usan `upcomingReminderCount`.
- [x] Esqueleto visible durante la carga.
- [x] Error de red permite reintentar.
- [x] Cumple design system (cards, tipografía Number para montos).
- [x] No se muestran textos ni payloads de ejemplo.

## Pruebas mínimas

- Vacío, con datos, error de red.
- Navegación a detalle y a alta.
