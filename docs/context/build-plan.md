# Build plan — secuencia de specs

Solo la secuencia. El detalle vive en cada archivo de `docs/specs/`. No mezclar proyectos en un mismo paso.

## Orden

### 1. web-services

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

### 2. web-ui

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
10. `10-reportes.md`

### 3. mobile-ui

Misma lista que `web-ui`, en su carpeta. Orientado a captura rápida (menos de 15 segundos por gasto o tanqueo). Auth con Clerk Expo.

## Reglas de secuencia

- El contrato del API vive en [`docs/context/dominio/api.md`](dominio/api.md); se implementa en `web-services` antes de cablear la UI.
- Modelo de tablas: [`docs/context/dominio/modelo-de-datos.md`](dominio/modelo-de-datos.md).
- Identidad y sesión: Clerk (no hay `auth-service`).
- Dentro de un spec de UI: esqueleto y datos de ejemplo primero; cableado después.
- `web-ui` y `mobile-ui` se implementan por separado; no compartir código entre ellos.
- Fase 2 y 3 no entran en esta secuencia; ver backlog en `docs/specs/README.md`.
