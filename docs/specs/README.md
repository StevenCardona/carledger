# Specs del MVP — CarLedger

Cada archivo es una unidad de construcción. Misma estructura en todos. Implementar en el orden de `docs/context/build-plan.md`.

## Plantilla (obligatoria)

1. **Identificación** — id, fase, proyecto, dependencias
2. **Objetivo**
3. **Resultado esperado**
4. **Alcance** y **fuera de alcance**
5. **Tecnologías**
6. **Contrato** — endpoints, pantallas o datos
7. **Interfaz y lógica** — UI: esqueleto primero; servicios: solo lógica
8. **Validaciones**
9. **Estados** — carga, vacío, error, éxito (o códigos HTTP)
10. **Caché** — clave/TTL/invalidación, o “no aplica”
11. **Seguridad**
12. **Criterios de aceptación**
13. **Pruebas mínimas**

La apariencia de UI se resuelve con `docs/design/design-system.md`; el spec no redefine colores ni tipografía.

Identidad y sesión: **Clerk**. No hay proyecto `auth-service`.

Dominio compartido (modelo + contrato HTTP): [`docs/context/dominio/`](../context/dominio/).

## Reglas heredadas (si el spec calla)

El spec describe la unidad de comportamiento. Lo que ya fija el contexto se aplica aunque el archivo del spec no lo repita:

| Tema | Fuente |
| --- | --- |
| Stack, capas, invariantes, auth | `docs/context/architecture.md` |
| Modelo de tablas y contrato HTTP | `docs/context/dominio/` |
| Convenciones y carpetas del proyecto | `docs/context/<proyecto>/code-standards.md` |
| Librerías aprobadas | `docs/context/<proyecto>/library-docs.md` |
| Tokens, tipografía, componentes visuales | `docs/design/design-system.md` (solo UI) |

Reglas transversales que siempre aplican:

- Rutas de `web-services` bajo `/api/v1`; respuestas con el sobre `{ data, messages, statusCode }`.
- En UI: esqueleto primero, luego cableado; estados carga → reintento automático → recarga manual → error.
- Un solo spec y un solo proyecto por paso de implementación.

## Orden de construcción

1. `web-services/` 01 → 11
2. `web-ui/` 01 → 10
3. `mobile-ui/` 01 → 10

## Índice Fase 1

### web-services

| Spec | Archivo |
| --- | --- |
| Fundación de datos | [web-services/01-fundacion-de-datos.md](web-services/01-fundacion-de-datos.md) |
| Modelo de datos y usuario | [web-services/02-modelo-de-datos-y-usuario.md](web-services/02-modelo-de-datos-y-usuario.md) |
| Catálogo y clasificación | [web-services/03-catalogo-y-clasificacion.md](web-services/03-catalogo-y-clasificacion.md) |
| Vehículos y propiedad | [web-services/04-vehiculos-y-propiedad.md](web-services/04-vehiculos-y-propiedad.md) |
| Gastos y mantenimiento | [web-services/05-gastos-y-mantenimiento.md](web-services/05-gastos-y-mantenimiento.md) |
| Combustible | [web-services/06-combustible.md](web-services/06-combustible.md) |
| Ingresos | [web-services/07-ingresos.md](web-services/07-ingresos.md) |
| Recordatorios | [web-services/08-recordatorios.md](web-services/08-recordatorios.md) |
| Adjuntos | [web-services/09-adjuntos.md](web-services/09-adjuntos.md) |
| Resumen y cálculos | [web-services/10-resumen-y-calculos.md](web-services/10-resumen-y-calculos.md) |
| Datos de referencia y caché | [web-services/11-datos-de-referencia-y-cache.md](web-services/11-datos-de-referencia-y-cache.md) |

### web-ui

| Spec | Archivo |
| --- | --- |
| Autenticación | [web-ui/01-autenticacion.md](web-ui/01-autenticacion.md) |
| Perfil de dominio | [web-ui/02-perfil-de-dominio.md](web-ui/02-perfil-de-dominio.md) |
| Lista de vehículos | [web-ui/03-lista-de-vehiculos.md](web-ui/03-lista-de-vehiculos.md) |
| Detalle de vehículo | [web-ui/04-detalle-de-vehiculo.md](web-ui/04-detalle-de-vehiculo.md) |
| Alta y edición | [web-ui/05-alta-y-edicion-de-vehiculo.md](web-ui/05-alta-y-edicion-de-vehiculo.md) |
| Registrar gasto | [web-ui/06-registrar-gasto.md](web-ui/06-registrar-gasto.md) |
| Registrar tanqueo | [web-ui/07-registrar-tanqueo.md](web-ui/07-registrar-tanqueo.md) |
| Registrar ingreso | [web-ui/08-registrar-ingreso.md](web-ui/08-registrar-ingreso.md) |
| Recordatorios | [web-ui/09-recordatorios.md](web-ui/09-recordatorios.md) |
| Reportes | [web-ui/10-reportes.md](web-ui/10-reportes.md) |

### mobile-ui

Misma lista en [mobile-ui/](mobile-ui/), orientada a captura rápida (incluye `02-perfil-de-dominio`).

## Backlog (sin spec completo)

### Fase 2

- MFA (TOTP y SMS) vía Clerk si el producto lo activa
- Insights (comparador, proyecciones, simulador)
- Hoja de vida pública compartible
- Transferencia de propiedad
- Exportación PDF/Excel
- Notificaciones push
- Gateway / BFF
- Ingesta automática de fuentes oficiales

### Fase 3

- Verificación de identidad con foto de cédula
- Verificación de vehículo con tarjeta de propiedad
- Insignias en hoja de vida pública
- Buscador de costos reales y bot
