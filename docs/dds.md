# DDS: Plataforma de historial y rentabilidad vehicular

*Nombre: CarLedger. Versión 0.3 · alineado a [`carledger-diseno-final.md`](carledger-diseno-final.md).*

Este documento define el **alcance de producto** (qué construir y por qué). El detalle de implementación (textos de interfaz, cálculos, IDs de trabajo, gates) vive en el **diseño final**. Las decisiones técnicas vigentes —stack, capas, contrato HTTP publicado— viven en [`docs/context/`](context/).

**Jerarquía:** si hay conflicto, manda [`carledger-diseno-final.md`](carledger-diseno-final.md). Luego este DDS. Luego `docs/context/` (lo implementado hoy puede estar en “vigente” y lo pendiente en “objetivo”).

## 1. Qué es y por qué vale

**CarLedger es la hoja de vida y la contabilidad de los vehículos que una persona tiene o administra.** Responde: ¿cuánto me cuesta, cuánto debo reservar, qué me toca hacerle, es rentable, me está dando problemas, y qué historial puedo mostrar al venderlo? Con los datos de muchos usuarios se vuelve una red de costos reales de tenencia en Colombia y, al final, intermediario legal de la compraventa (Fase 4, con requisito jurídico).

### Valor por tipo de usuario

| Usuario | Valor |
| --- | --- |
| Dueño particular | Costo, pendientes, historial |
| Administrador / delegado | Operar vehículos ajenos con permiso (Fase 1 (acceso/ampliación)) |
| Dueño de flota | Costo vs ingreso por vehículo |
| Vendedor | Hoja de vida que justifica el precio (Fase 2) |
| Comprador | Historial verificable (Fases 2–3) |
| Aliados (talleres, estaciones, aseguradoras, tramitadores) | Clientes y reputación (Fases 3–4) |

### El activo estratégico

El diferenciador a largo plazo es la **base de datos de costos reales de tenencia por modelo** en Colombia. El diseño de datos pesa más que cualquier pantalla.

### Decisiones de producto (D-01 a D-17)

Resumen; el detalle vive en el diseño final, sección 5.

| ID | Decisión |
| --- | --- |
| D-01 | El tanqueo es la única forma de registrar combustible. |
| D-02 | Cuatro categorías de gasto y siete conceptos fijos. |
| D-03 | El ingreso pertenece al vehículo; la actividad es interna y opcional. |
| D-04 | Todo ingreso se registra “una sola vez” al inicio; la recurrencia posterior genera movimientos reales (spec ingresos repetidos). |
| D-05 | Recordatorios y costos recurrentes se reemplazan por `pending_items`. |
| D-06 | “Anual” y “Tenencia” migran a “Documentos e impuestos”. |
| D-07 | La lógica de resultados vive en el servidor (`GET /dashboard`, `summary`). |
| D-08 | Vehículo personal: nunca “Ganancia”; con ingresos muestra “Costo neto”. Trabajo: “Ganancia”. |
| D-09 | Comparaciones en pesos, no en porcentaje; solo con historial completo del periodo anterior. |
| D-10 | El paso “Legal” del wizard se elimina; sus campos pasan a la pestaña Ficha. |
| D-11 | Núcleo simplificado y contrato de acceso (roles/proveedores) antes del móvil. |
| D-12 | Invitaciones por enlace de un solo uso (7 días); sin correos. |
| D-13 | OCR en Fase 3; importación histórica en Fase 1 solo CSV/Excel. |
| D-14 | Calificaciones de proveedores privadas en Fase 1; públicas (opt-in) en Fase 3. |
| D-15 | La plataforma no custodia dinero en la compraventa. |
| D-16 | Gratis para particulares; suscripción por vehículo desde el cuarto activo, solo desde Fase 4. Hoja pública y comparador gratis. |
| D-17 | Fase 4 (ofertas, cierre, tramitación) no empieza sin concepto jurídico escrito. |

## 2. Alcance por fases

Secuencia y gates: [`docs/context/build-plan.md`](context/build-plan.md) y diseño final sección 15.

### Fase 1 (única — todo el trabajo hasta Gate Fase 1)

Secuencia en [`build-plan.md`](context/build-plan.md). Specs: `docs/specs/*/fase-1/`.

**Ya hay código (MVP antiguo a reemplazar/alinear):** login Clerk, perfil, vehículos, gastos/tanqueos/ingresos, reminders/recurring, summary, adjuntos.

**Incluye (IDs del diseño = trabajo interno, no subfases):**

1. **Núcleo:** conceptos/combustible; ingreso simple; `pending_items`; dashboard/movements; formularios mínimos; alta una pantalla; glosario; KPIs por uso.
2. **Plataforma:** referencia + Redis; webhook Clerk; JIT; reingreso; consentimientos C1/C2; estado reglamentario.
3. **Acceso (bloquea móvil):** roles/miembros; proveedores; combustible estructurado — specs ws 16–18.
4. **Móvil** tras ws 16–18.
5. **Ampliación:** flotas, pólizas, eventos, ingresos repetidos, reserva anual, plan, salud, importación, ficha compradores.

### Fase 2 — Decidir y mostrar

Hoja de vida pública con niveles de respaldo, comparador (muestra mínima 30), simulador, transferencia, proyección de combustible, exportación, ingesta de reglas, MFA (Clerk), push (móvil), esquema `insights` (agregados anónimos). **Sin servicio Insights en Express ni gateway/BFF:** cálculos en `web-services`.

### Fase 3 — Confianza y red de datos

Verificación de identidad y vehículo, verificado por taller, insignias, directorio con reseñas públicas, precios de combustible, buscador/bot, repuestos, OCR de facturas.

### Fase 4 — Transacción y servicios

Publicar para la venta, ofertas y mensajes, cierre acompañado, tramitadores, flotas avanzadas (conductores), aliados/comisiones, suscripciones (D-16). **F4-02 a F4-04 bloqueados por D-17.**

## 3. Arquitectura

### Organización del repositorio

Tres proyectos independientes. Sin monorepo ni paquete compartido entre web y móvil. Identidad: **Clerk**; no hay `auth-service`.

```text
carlegder/
  web-services/   # Dominio (.NET 8 + EF Core)
  web-ui/         # Next.js + Clerk
  mobile-ui/      # Expo + Clerk
  docs/
```

### Componentes

- **Clerk:** registro, login, sesión, confirmación de correo, recuperación. Emite el JWT. Única capa de identidad. MFA en Fase 2.
- **web-services (.NET 8 + EF Core):** fuente de verdad del dominio (vehículos, movimientos, pendientes, catálogo, adjuntos, dashboard/summary, referencia, y en Fase 1+ membresías, proveedores, etc.). Seis capas (Common, Domain, Application, Persistence, Infrastructure, Web API). Solo valida JWT de Clerk (JWKS).
- **web-ui / mobile-ui:** clientes HTTP propios; sin lógica de negocio del dominio.
- **PostgreSQL:** esquema `core` (MVP y Fase 1). Esquema `insights` en Fase 2 (F2-11), calculado/leído por `web-services`; no hay servicio Express separado.
- **Redis:** cache-aside; nunca fuente de verdad. Prefijo de entorno `cl:{entorno}:` delante de las claves de producto.
- **S3 compatible:** facturas y fotos; metadatos en `attachments`.
- **Sin gateway/BFF:** web y móvil llaman a Clerk y a `web-services`.

#### Contrato HTTP

- Prefijo `/api/v1`; sobre `{ data, messages, statusCode }`; JSON en `camelCase`.
- Detalle publicado vs objetivo: [`docs/context/dominio/api.md`](context/dominio/api.md).

### Redis (objetivo F1-02)

| Clave (tras prefijo de entorno) | TTL | Invalidación |
| --- | --- | --- |
| `catalog:{kind}` | 24 h | Al cambiar el seed |
| `summary:{vehicleId}:{periodKey}`, `dashboard:{userId}:{scopeKey}:{periodKey}` | 5 min | Escritura de movimiento, kilometraje o pendiente |
| `rules:{type}:{cityId}` | 24 h | Al aprobar reglas |

Si Redis falla: capturar, registrar y leer de PostgreSQL.

### Autenticación y acceso

- JWT de Clerk; un login para web y móvil.
- Consentimientos en onboarding de la app (no solo metadata de Clerk): C1 tratamiento (obligatorio), C2 datos anónimos opcionales (`consent_aggregate_at`).
- **Vigente:** acceso por propietario activo (`vehicle_ownerships`).
- **objetivo Fase 1 (B-01):** membresías `owner` / `admin` / `collaborator` / `viewer` vía `IVehicleAccessService`; ownership legal sigue en `vehicle_ownerships`.

### Separación auth / dominio

1. Clerk no conoce vehículos ni gastos; `web-services` no emite ni renueva tokens.
2. Los cálculos de producto (dashboard, comparador, etc.) viven en `web-services`; el esquema `insights` es lectura/agregados, no un segundo servicio de negocio.
3. Contrato con OpenAPI; cada frontend mantiene su cliente TypeScript.

## 4. Modelo de datos (alcance)

Principios: categorías tipificadas; catálogo normalizado; kilometraje y fecha en eventos; moneda y fecha en valores; propiedad como historial; consentimiento explícito (Ley 1581); soft delete y auditoría.

### Conceptos de producto (lo que ve el usuario)

| Concepto | Qué es |
| --- | --- |
| **Vehículo** | Con un **uso** (Personal o Trabajo), derivado de la actividad vigente |
| **Movimiento** | Gasto, tanqueo o ingreso ya ocurrido |
| **Pendiente** | Documento por vencer o mantenimiento por km/fecha (`pending_items`) |

### Categorías y conceptos de gasto (objetivo Fase 1)

Categorías: `fuel`, `maintenance`, `documents`, `other`. Siete conceptos (`oil_change`, `maintenance_general`, `soat`, `tecnomecanica`, `vehicle_tax`, `insurance`, `other`); el servidor deriva la categoría. Combustible solo vía tanqueo.

### Línea base vs objetivo

- **Hoy en `core`:** geografía, users, catálogo, vehicles/ownerships/activities/field_changes, expenses/maintenance, fuel_logs, incomes, **reminders**, **recurring_costs**, attachments, regulatory_rules.
- **Fase 1:** `pending_items` reemplaza reminders/recurring_costs; `concept_code`; ingresos con `activity_id` nullable; `custom_make`/`custom_model`; etc. (diseño final §14).
- **También en Fase 1:** `vehicle_members`, `providers`, pólizas, eventos, flotas, schedules, planes, imports, ficha comprador.
- **Fase 2+:** hoja pública, `insights`, verificaciones, directorio, listings/deals (Fase 4).

Detalle vivo: [`modelo-de-datos.md`](context/dominio/modelo-de-datos.md).

### Clasificación: tres ejes

Clase, tipo de servicio y actividad siguen separados. En la interfaz, “actividad” se presenta como **Uso** (Personal / Trabajo + subtipos).

### Datos de referencia (Colombia)

Tabla `regulatory_rules` versionada; carga/aprobación con API key (F1-01). Ingesta automática con aprobación humana en Fase 2 (F2-08). Fuentes oficiales curadas; scraping solo como detector de cambios.

## 5. Cálculos clave (servidor)

Reglas exactas: diseño final §6.6.

| Cálculo | Regla (resumen) |
| --- | --- |
| Km del periodo | Última lectura del periodo − lectura base |
| Costo por km (vehículo / agregado) | Gastos ÷ km; agregado solo con vehículos que tienen km > 0 |
| Km por galón | Entre tanques llenos; solo por vehículo; `suspect` fuera de rango |
| Promedio mensual | Últimos 3 meses completos, o año ÷ meses transcurridos |
| Resultado | `work` → Ganancia/Pérdida; `personal` con ingresos → Costo neto; sin ingresos → sin resultado |
| Comparación | Diferencia en pesos si hay historial completo del periodo anterior; nunca % |

Todo determinista (SQL + código). Sin IA en estas fases.

## 6. Endpoints (mapa de producto)

Contrato publicado vs objetivo: [`api.md`](context/dominio/api.md).

**Línea base publicada:** users/me, catálogo, vehículos + activities, expenses, fuel-logs, incomes, reminders, recurring-costs, attachments, summary.

**objetivo Fase 1 (entre otros):** `GET /catalog/expense-concepts`, `PUT /fuel-logs/{id}`, `pending-items` (+ complete), `GET /dashboard`, `GET /movements`, `PATCH /vehicles/{id}/odometer`; retiro de rutas reminders/recurring-costs.

**objetivo Fase 1:** members/invitations, providers, policies, fleets, annual-cost, imports, etc.

## 7. Pantallas (objetivo en Fase 1)

1. Login / registro (Clerk).
2. Onboarding (ciudad, teléfono, C1 + C2).
3. Inicio (dashboard según uso; “Lo que viene”; últimos movimientos).
4. Mis vehículos (tarjeta según uso + próximo pendiente).
5. Detalle: Resumen | Historial | Pendientes | Ficha.
6. Registrar gasto / tanqueo / ingreso (máx. 3 obligatorios).
7. Pendientes (`/pendientes` y pestaña).
8. Alta de vehículo en una pantalla.

**Móvil (tras cierre web-services 16–18):** pestañas Inicio / Vehículos / Pendientes; hoja “+ Registrar”; cola sin conexión con `Idempotency-Key`; tanqueo &lt; 15 s.

## 8. Plan de construcción

Orden: diseño final §15 y [`build-plan.md`](context/build-plan.md).

1. Núcleo simplificado (specs tempranos) + plataforma (11–15) en paralelo.
2. Acceso ws 16–18 → móvil.
3. Ampliación 19–27 en paralelo al móvil → **Gate Fase 1**.
4. Fase 2 → 3 → 4 (con D-17 para intermediación).

Un solo spec y un solo proyecto por paso.

## 9. Preparación para bot y buscador (Fase 3)

1. Primero respuestas deterministas sobre agregados (`insights`) con muestra mínima.
2. El bot traduce pregunta → consulta a API; no se entrena un modelo propio al inicio.
3. Solo usuarios con `consent_aggregate_at`.
4. Calidad: validaciones de kilometraje, montos y conceptos.

## 10. Riesgos y preguntas

**Abiertas**

- ¿Quién mantiene el catálogo más allá del seed Colombia?
- Nicho y ciudad de arranque comercial (ver `commercial-strategy.md`).
- Arranque en frío del comparador (mitigación: muestra mínima y mensaje vacío).
- Copy legal definitivo Ley 1581.

**Cerradas (diseño final)**

- Mercado inicial: Colombia (COP, DANE, SOAT / tecnomecánica / pico y placa).
- Modelo de cobro: D-16 (gratis hasta Fase 4; suscripción desde el 4.º vehículo activo).
- Ingresos: del vehículo; sin conductores hasta F4-05.
- Consentimiento: onboarding en app.
- Identidad: Clerk.
- Sin Insights Express ni BFF.

## 11. Verificación de identidad y de vehículo (Fase 3)

Puerto `IIdentityVerificationProvider` (adaptador reemplazable). Identidad: cédula + selfie. Vehículo: tarjeta de propiedad con OCR; cruce placa/nombre. Insignias y “verificado por taller” según diseño final §12. Datos biométricos: consentimiento expreso, cifrado, retención limitada; revisar con abogado antes de lanzar.
