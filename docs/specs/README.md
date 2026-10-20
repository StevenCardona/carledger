# Specs — CarLedger

Cada archivo es una unidad de construcción. Misma estructura en todos. Implementar en el orden de `docs/context/build-plan.md`.

Los specs están agrupados por proyecto y fase:

```text
docs/specs/
  web-services/fase-1/   … fase-2/
  web-ui/fase-1/         … fase-2/
  mobile-ui/fase-1/      … fase-2/README.md (índice; sin specs redactados)
```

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
- En UI: esqueleto y estados vacíos primero; **ningún dato inventado en pantalla**; luego cableado al API.
- Un solo spec y un solo proyecto por paso de implementación.

## Orden de construcción

### Fase 1 (MVP)

1. `web-services/fase-1/` 01 → 11
2. `web-ui/fase-1/` 01 → 10
3. `mobile-ui/fase-1/` 01 → 10

El spec `web-services-11` (datos de referencia y caché) **no tiene par** `web-ui-11`: la escritura de reglas es por API key de carga, sin panel de administración en la Fase 1. Los números de UI y servicios coinciden del 01 al 10; el 11 es solo backend.

### Fase 2

1. `web-services/fase-2/` f2-01 → f2-07
2. `web-ui/fase-2/` f2-01 → f2-07
3. `mobile-ui/fase-2/` — solo índice; specs cuando se abra trabajo móvil de Fase 2

## Índice Fase 1

### web-services

| Spec | Archivo | Estado |
| --- | --- | --- |
| Fundación de datos | [fase-1/01-fundacion-de-datos.md](web-services/fase-1/01-fundacion-de-datos.md) | Cerrado |
| Modelo de datos y usuario | [fase-1/02-modelo-de-datos-y-usuario.md](web-services/fase-1/02-modelo-de-datos-y-usuario.md) | Cerrado (webhook diferido) |
| Catálogo y clasificación | [fase-1/03-catalogo-y-clasificacion.md](web-services/fase-1/03-catalogo-y-clasificacion.md) | Cerrado (Redis diferido) |
| Vehículos y propiedad | [fase-1/04-vehiculos-y-propiedad.md](web-services/fase-1/04-vehiculos-y-propiedad.md) | Cerrado |
| Gastos y mantenimiento | [fase-1/05-gastos-y-mantenimiento.md](web-services/fase-1/05-gastos-y-mantenimiento.md) | Cerrado |
| Combustible | [fase-1/06-combustible.md](web-services/fase-1/06-combustible.md) | Cerrado |
| Ingresos | [fase-1/07-ingresos.md](web-services/fase-1/07-ingresos.md) | Cerrado |
| Recordatorios | [fase-1/08-recordatorios.md](web-services/fase-1/08-recordatorios.md) | Cerrado |
| Adjuntos | [fase-1/09-adjuntos.md](web-services/fase-1/09-adjuntos.md) | Cerrado |
| Resumen y cálculos | [fase-1/10-resumen-y-calculos.md](web-services/fase-1/10-resumen-y-calculos.md) | Cerrado (Redis summary diferido) |
| Datos de referencia y caché | [fase-1/11-datos-de-referencia-y-cache.md](web-services/fase-1/11-datos-de-referencia-y-cache.md) | Abierto |

### web-ui

| Spec | Archivo | Estado |
| --- | --- | --- |
| Autenticación | [fase-1/01-autenticacion.md](web-ui/fase-1/01-autenticacion.md) | Cerrado |
| Perfil de dominio | [fase-1/02-perfil-de-dominio.md](web-ui/fase-1/02-perfil-de-dominio.md) | Cerrado |
| Lista de vehículos | [fase-1/03-lista-de-vehiculos.md](web-ui/fase-1/03-lista-de-vehiculos.md) | Cerrado |
| Detalle de vehículo | [fase-1/04-detalle-de-vehiculo.md](web-ui/fase-1/04-detalle-de-vehiculo.md) | Cerrado |
| Alta y edición | [fase-1/05-alta-y-edicion-de-vehiculo.md](web-ui/fase-1/05-alta-y-edicion-de-vehiculo.md) | Cerrado |
| Registrar gasto | [fase-1/06-registrar-gasto.md](web-ui/fase-1/06-registrar-gasto.md) | Cerrado |
| Registrar tanqueo | [fase-1/07-registrar-tanqueo.md](web-ui/fase-1/07-registrar-tanqueo.md) | Cerrado |
| Registrar ingreso | [fase-1/08-registrar-ingreso.md](web-ui/fase-1/08-registrar-ingreso.md) | Cerrado |
| Recordatorios | [fase-1/09-recordatorios.md](web-ui/fase-1/09-recordatorios.md) | Cerrado |
| Reportes (Home) | [fase-1/10-reportes.md](web-ui/fase-1/10-reportes.md) | Cerrado |

### mobile-ui

Misma lista en [mobile-ui/fase-1/](mobile-ui/fase-1/), orientada a captura rápida. **Ninguno implementado.**

## Índice Fase 2

### web-services

| Spec | Archivo |
| --- | --- |
| Proyección de combustible | [fase-2/01-proyeccion-de-combustible.md](web-services/fase-2/01-proyeccion-de-combustible.md) |
| Comparador de costos | [fase-2/02-comparador-de-costos.md](web-services/fase-2/02-comparador-de-costos.md) |
| Simulador de cambio | [fase-2/03-simulador-de-cambio.md](web-services/fase-2/03-simulador-de-cambio.md) |
| Hoja de vida compartible | [fase-2/04-hoja-de-vida-compartible.md](web-services/fase-2/04-hoja-de-vida-compartible.md) |
| Transferencia de propiedad | [fase-2/05-transferencia-de-propiedad.md](web-services/fase-2/05-transferencia-de-propiedad.md) |
| Exportación de movimientos | [fase-2/06-exportacion-de-movimientos.md](web-services/fase-2/06-exportacion-de-movimientos.md) |
| Ingesta programada de reglas | [fase-2/07-ingesta-programada-de-reglas.md](web-services/fase-2/07-ingesta-programada-de-reglas.md) |

### web-ui

| Spec | Archivo |
| --- | --- |
| Proyección de combustible | [fase-2/01-proyeccion-de-combustible.md](web-ui/fase-2/01-proyeccion-de-combustible.md) |
| Comparador de costos | [fase-2/02-comparador-de-costos.md](web-ui/fase-2/02-comparador-de-costos.md) |
| Simulador de cambio | [fase-2/03-simulador-de-cambio.md](web-ui/fase-2/03-simulador-de-cambio.md) |
| Hoja de vida compartible | [fase-2/04-hoja-de-vida-compartible.md](web-ui/fase-2/04-hoja-de-vida-compartible.md) |
| Transferencia de propiedad | [fase-2/05-transferencia-de-propiedad.md](web-ui/fase-2/05-transferencia-de-propiedad.md) |
| Exportación | [fase-2/06-exportacion.md](web-ui/fase-2/06-exportacion.md) |
| MFA (Clerk) | [fase-2/07-mfa-clerk.md](web-ui/fase-2/07-mfa-clerk.md) |

### mobile-ui

Índice de títulos (sin specs redactados): [mobile-ui/fase-2/README.md](mobile-ui/fase-2/README.md).

## Backlog (sin spec completo)

### Fase 3

- Verificación de identidad con foto de cédula
- Verificación de vehículo con tarjeta de propiedad
- Insignias en hoja de vida pública
- Buscador de costos reales y bot
- Catálogo de repuestos y talleres con precios de referencia

### Fuera de specs técnicos (estrategia comercial)

Suscripciones, directorio de talleres, flotas con conductores y gateway/BFF no tienen spec aquí; ver `docs/commercial-strategy.md` y el DDS.
