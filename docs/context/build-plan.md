# Build plan — secuencia de specs

Solo la secuencia. Detalle en `docs/specs/` y en [`docs/carledger-diseno-final.md`](../carledger-diseno-final.md). Un proyecto por paso.

**Fases de producto:** 1 → 2 → 3 → 4. No hay subfases 1A/1B; los IDs del diseño (UX-xx, B-xx, F1-xx) son trabajo dentro de Fase 1.

## Fase 1

### Hitos (orden)

1. Núcleo simplificado (specs tempranos web + UI)
2. Cierre plataforma (referencia, Redis, webhook, JIT, consentimientos)
3. Acceso estructurado (roles, proveedores, combustible estación) — **bloquea móvil**
4. Móvil `mobile-ui/fase-1` 01→10
5. Ampliación dominio (flotas…ficha) en paralelo al móvil si aplica

**Gate Fase 1:** hitos 1–4 + criterios diseño §16.3 → luego Fase 2.

### web-services (`fase-1/` 01→27)

| # | Spec |
| --- | --- |
| 01 | Fundación de datos |
| 02 | Modelo de datos y usuario |
| 03 | Catálogo y clasificación (+ conceptos) |
| 04 | Vehículos y propiedad |
| 05 | Gastos y conceptos |
| 06 | Combustible (+ PUT) |
| 07 | Ingresos |
| 08 | Pendientes |
| 09 | Adjuntos |
| 10 | Dashboard y cálculos |
| 11 | Datos de referencia y caché |
| 12 | Webhook Clerk |
| 13 | Alta JIT sin carrera |
| 14 | Reingreso soft delete |
| 15 | Consentimientos agregados |
| 16 | Roles y miembros |
| 17 | Proveedores |
| 18 | Combustible estructurado |
| 19–27 | Flotas, pólizas, eventos, ingresos repetidos, reserva, plan, salud, import, ficha |

### web-ui (`fase-1/` 01→25)

Orden sugerido tras el contrato del par de servicios:

01 Auth → 02 Perfil → 03 Glosario/formato → 04 Lista → 05 Detalle → 06 Alta → 07 Gasto → 08 Tanqueo → 09 Ingreso → 10 Pendientes → 11 Inicio → 12 Formularios/a11y → 13 Estado reglamentario → 14–16 Roles/proveedores/combustible → 17–25 ampliación.

### mobile-ui (`fase-1/` 01→10)

Tras **web-services 16–18** cerrados. Misma funcionalidad post-núcleo; captura rápida; offline + `Idempotency-Key`.

## Fase 2

Specs en `fase-2/` (reglas del diseño §11). Servicios luego UI. MFA solo Clerk. Push: móvil.

## Fases 3 y 4

Índices en `fase-3/` y `fase-4/`. F4-02…F4-04 bloqueados por D-17.

## Reglas

- Contrato: [`dominio/api.md`](dominio/api.md); modelo: [`modelo-de-datos.md`](dominio/modelo-de-datos.md).
- Identidad: Clerk.
- UI: esqueleto → vacíos → API; sin samples.
- web-ui y mobile-ui por separado.
