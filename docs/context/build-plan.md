# Build plan — secuencia de specs

Solo la secuencia. El detalle vive en cada archivo de `docs/specs/`. No mezclar proyectos en un mismo paso.

Los specs viven en carpetas por fase: `docs/specs/<proyecto>/fase-1/` y `docs/specs/<proyecto>/fase-2/`.

## Fase 1 (MVP)

En el DDS, Fase 1 = MVP. Cierra cuando estén: `web-services` 01–11 (incluye Redis diferido / referencia), `web-ui` 01–10 cableado a datos reales, y `mobile-ui` 01–10.

### 1. web-services (`fase-1/`)

1. `01-fundacion-de-datos.md` (incluye validación JWT de Clerk)
2. `02-modelo-de-datos-y-usuario.md` (esquema `core` + sync Clerk → `users`; seed demo)
3. `03-catalogo-y-clasificacion.md` (API de lectura + Redis; tablas ya existen)
4. `04-vehiculos-y-propiedad.md`
5. `05-gastos-y-mantenimiento.md`
6. `06-combustible.md`
7. `07-ingresos.md`
8. `08-recordatorios.md`
9. `09-adjuntos.md`
10. `10-resumen-y-calculos.md`
11. `11-datos-de-referencia-y-cache.md`

Estado: 01–10 cerrados. Abierto: **11**. Redis de catálogo (03) y summary (10) diferidos en `docs/pendientes/backend.md`.

### 2. web-ui (`fase-1/`)

Tras el contrato del dominio que cada pantalla consume (Clerk ya configurado en el frontend):

1. `01-autenticacion.md` (Clerk)
2. `02-perfil-de-dominio.md` (onboarding ciudad / consentimiento)
3. `03-lista-de-vehiculos.md`
4. `04-detalle-de-vehiculo.md`
5. `05-alta-y-edicion-de-vehiculo.md`
6. `06-registrar-gasto.md`
7. `07-registrar-tanqueo.md`
8. `08-registrar-ingreso.md`
9. `09-recordatorios.md`
10. `10-reportes.md` (Home `/`)

Estado: **01–10 cerrados**. Portal autenticado lee solo datos del API. No hay `web-ui-11`.

### 3. mobile-ui (`fase-1/`)

Misma lista que `web-ui`, en su carpeta. Orientado a captura rápida (menos de 15 segundos por gasto o tanqueo). Auth con Clerk Expo.

Estado: **01–10 abiertos** (ninguno implementado).

### Nota sobre el 11

`web-services-11` (referencia/Redis) cierra la secuencia de backend de la Fase 1. No hay pantalla web asociada; no crear `web-ui-11`.

## Fase 2

Specs en `docs/specs/web-services/fase-2/` y `docs/specs/web-ui/fase-2/`. Cálculos y exportaciones viven en `web-services` (sin proyecto Insights/Express ni gateway en esta secuencia). `mobile-ui/fase-2/` solo tiene un índice de títulos; no se redactan ni implementan specs móviles de Fase 2 hasta cerrar Fase 1 móvil.

Orden sugerido (un proyecto por paso):

1. `web-services` f2-01 → f2-07
2. `web-ui` f2-01 → f2-07 (cada uno tras el contrato del par de servicios, salvo f2-07 MFA que es solo Clerk)

## Reglas de secuencia

- El contrato del API vive en [`docs/context/dominio/api.md`](dominio/api.md); se implementa en `web-services` antes de cablear la UI.
- Modelo de tablas: [`docs/context/dominio/modelo-de-datos.md`](dominio/modelo-de-datos.md).
- Identidad y sesión: Clerk (no hay `auth-service`).
- Dentro de un spec de UI: esqueleto y estados vacíos primero; **ningún payload de ejemplo en pantalla**; luego cableado al API.
- `web-ui` y `mobile-ui` se implementan por separado; no compartir código entre ellos.
- Fase 3 no entra en esta secuencia; ver backlog en `docs/specs/README.md`.
