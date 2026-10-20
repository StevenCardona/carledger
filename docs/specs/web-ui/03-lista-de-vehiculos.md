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

Página autenticada en `/vehicles` con grid/lista de tarjetas según design system (foto/placeholder, nombre, año/marca/modelo, métricas). Esqueleto al cargar; vacío con CTA para agregar vehículo.

## Alcance

- `GET /vehicles` con `monthSummary` embebido (contrato en `api.md`).
- Navegación a detalle (`/vehicles/[id]`) y a alta (`/vehicles/new`).
- Esqueleto, vacío, error, éxito.
- Reemplazar el placeholder actual de `app/(app)/vehicles/page.tsx`.

## Fuera de alcance

- Comparador entre vehículos (Fase 2).
- Filtros avanzados de flota.

## Tecnologías

Next.js, TypeScript, Tailwind + design system, cliente a `web-services`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../context/dominio/api.md) — `GET /vehicles`.

## Interfaz y lógica

1. UI con esqueleto de tarjetas (mock).
2. Cablear fetch autenticado.
3. CTA “Agregar vehículo” → `/vehicles/new`.
4. Click en tarjeta → `/vehicles/[id]`.

## Validaciones

- Sesión y perfil completo (guards existentes).
- Manejar `monthSummary` con métricas `null` (mostrar “—” o costo 0 según diseño).

## Estados

- Carga: skeleton de tarjetas.
- Vacío: mensaje + botón alta.
- Error: reintento.
- Éxito: tarjetas con métricas (verde utilidad / rojo costo según design system).

## Caché

Usa la del API (summary 5 min). En cliente, revalidar al volver a la página.

## Seguridad

Bearer token. Sin datos de otros usuarios (el API filtra).

## Criterios de aceptación

- [ ] Con 0 vehículos se ve estado vacío y CTA.
- [ ] Con N vehículos se ven N tarjetas con métrica del mes.
- [ ] Esqueleto visible durante la carga.
- [ ] Error de red permite reintentar.
- [ ] Cumple design system (cards, tipografía Number para montos).

## Pruebas mínimas

- Vacío, con datos, error simulado.
- Navegación a detalle y a alta.
