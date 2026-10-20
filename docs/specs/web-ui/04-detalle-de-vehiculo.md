# Spec: Detalle de vehículo (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-04` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-03`, `web-services-04`, `web-services-08`, `web-services-10` |

## Objetivo

Página de detalle con resumen del periodo, línea de tiempo de eventos y próximos vencimientos.

## Resultado esperado

Ruta `/vehicles/[id]`: el usuario ve métricas (utilidad, costo/km, consumo), eventos recientes y recordatorios, con acciones para registrar gasto, tanqueo e ingreso.

## Alcance

- Header del vehículo (design system vehicle card).
- Cards de métricas.
- Timeline (gastos, tanqueos, ingresos).
- Sección de recordatorios próximos.
- Atajos a formularios de captura.
- Enlace a edición (`/vehicles/[id]/edit`).

## Fuera de alcance

- Formulario completo de edición (spec `web-ui-05`).
- Reportes anuales (spec `web-ui-10`).

## Tecnologías

Next.js, design system, cliente `web-services`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../context/dominio/api.md).

`GET /vehicles/{id}`, `GET /vehicles/{id}/summary`, listados de expenses/fuel-logs/incomes, reminders.

## Interfaz y lógica

Esqueleto de secciones → cablear → estados vacíos por sección (sin eventos, sin recordatorios).

## Validaciones

- Id inválido o 404 → página de no encontrado.
- Rango de summary por defecto: mes calendario actual.

## Estados

Carga (skeletons por sección), vacío por sección, error global o por sección, éxito.

## Caché

Confiar en invalidación del API; refrescar al volver de un alta.

## Seguridad

Ruta protegida; 404 si no es propietario.

## Criterios de aceptación

- [x] Resumen del mes visible.
- [x] Timeline muestra eventos ordenados por fecha.
- [x] Próximos recordatorios visibles.
- [x] Atajos a gasto/tanqueo/ingreso.
- [x] Design system aplicado (metric cards, badges).

## Pruebas mínimas

- Vehículo con datos mixtos.
- Vehículo sin eventos.
- Id ajeno → 404.
