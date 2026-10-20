# Estado actual — CarLedger

*Foto de producto a la fecha del [`progress-tracker`](context/progress-tracker.md). Complementa el DDS; no lo reemplaza.*

## 1. Cómo leer este documento

| Documento | Rol |
| --- | --- |
| [`docs/dds.md`](dds.md) | Alcance de producto original (qué construir y por qué). Versión 0.2. |
| **Este archivo** | Qué está implementado hoy, qué queda para cerrar la Fase 1 y qué sigue en Fase 2 y 3. |
| [`docs/context/`](context/) | Decisiones de implementación vigentes (stack, contrato, secuencia). |

Si hay conflicto entre el DDS y el contexto o este estado, mandan el contexto y este archivo hasta que se alinee el DDS.

Detalle de tablas, request/response y specs: no se vuelca aquí. Ver [`modelo-de-datos.md`](context/dominio/modelo-de-datos.md), [`api.md`](context/dominio/api.md) y [`docs/specs/`](specs/).

## 2. Qué es el producto

App (móvil + web) para la contabilidad de uno o varios vehículos: mantenimientos, combustible, gastos anuales, ingresos (taxi, plataformas, contratos) y recordatorios. Responde dos preguntas: **¿cuánto me cuesta o me genera este carro al mes?** y **¿qué historial real tiene si lo voy a comprar o vender?**

El diferenciador a largo plazo es la **base de costos reales de tenencia por modelo** en Colombia. Hoy el producto captura y resume esos datos en el portal web; los agregados comparativos y la hoja de vida pública aún no existen.

| Usuario | Valor prometido | Estado a hoy |
| --- | --- | --- |
| Dueño particular | Costo del mes, costo/km, recordatorios | Disponible en **web** |
| Flota / carros productivos | Rentabilidad e ingresos por vehículo | Disponible en **web** (sin conductores ni repartos) |
| Comprador de usado | Historial verificable compartible | Fase 2 (hoja de vida) + Fase 3 (insignias) |
| Vendedor | Historial que justifica precio | Fase 2+ |
| Futuro bot / buscador | Datos normalizados | Fase 3; depende de volumen y consentimiento |

## 3. Foto de hoy

**Fase 1 (MVP) — incompleta.**

| Área | Estado |
| --- | --- |
| `web-services` Fase 1 | Specs **01–10 cerrados**. Abierto: **11** (datos de referencia y caché). Redis de catálogo/summary y webhook Clerk **diferidos**. |
| `web-ui` Fase 1 | Specs **01–10 cerrados**. Portal autenticado lee **solo datos reales** (sin samples). |
| `mobile-ui` Fase 1 | Specs **01–10 abiertos**; ninguno implementado. |
| Fase 2 | Specs redactados (web-services + web-ui); **cero código**. Móvil: solo índice de títulos. |
| Fase 3 | Backlog en [`specs/README.md`](specs/README.md); sin specs de implementación. |

**Siguiente paso técnico:** `web-services-11` → activar Redis diferido → webhook Clerk → `mobile-ui` 01 → 10. Secuencia: [`build-plan.md`](context/build-plan.md).

## 4. Alcance por fases (con estado)

Leyenda: **hecho** · **parcial** · **pendiente**.

### Fase 1 — MVP

| Capacidad (DDS) | Estado | Notas |
| --- | --- | --- |
| Registro / login / confirmación de correo | **Hecho** (web) | Clerk. Móvil pendiente. |
| Perfil de dominio (ciudad + consentimiento Ley 1581) | **Hecho** (web) | Gate post-login → `/onboarding`. Sin pantalla de cuenta posterior. |
| N vehículos; un propietario activo | **Hecho** | `vehicle_ownerships`; baja = soft delete + `inactive`. |
| Catálogo marca / modelo / versión | **Hecho** | Seed Colombia + DIVIPOLA. Redis cache-aside **diferido**. |
| Tres ejes: clase, servicio, actividad | **Hecho** | Clasificación tipificada; actividades con vigencia. |
| Gastos (mantenimiento, anual, otros) | **Hecho** (web + API) | Incluye `maintenance_records` / `maintenance_items`. |
| Combustible (tanqueos) | **Hecho** | Alta vía fuel-logs; baja vía `DELETE /expenses/{id}`. |
| Ingresos ligados a actividad | **Hecho** | Sin conductores ni repartos. |
| Odómetro en eventos | **Hecho** | Invariante de no regresión en API. |
| Recordatorios (fecha y/o km) | **Hecho** (web) | Completar vía PUT. |
| Costos recurrentes (SOAT, etc.) | **Parcial** | Listar y alta en UI; `PUT /recurring-costs/{id}` **sin pantalla**. |
| Dashboard / summary | **Hecho** (web) | Home `/` + detalle; utilidad, costo/km, consumo. Redis summary **diferido**. |
| Adjuntos (factura / foto) | **Hecho** | Metadatos + S3 compatible / proveedor local. |
| Datos de referencia (pico y placa, tarifas…) | **Pendiente** | Spec 11; tabla `regulatory_rules` ya en esquema. |
| Redis cache-aside | **Parcial** | Puertos e invalidación de summary listos; get/set aún no-op. |
| App móvil (captura rápida) | **Pendiente** | Misma lista funcional que web. |
| Estado reglamentario en detalle | **Parcial** | Componente UI existe; depende de `GET /reference/rules`. |

### Fase 2 — Mejoras (specs listos, sin implementar)

| Capacidad | Specs | Dependencia clave |
| --- | --- | --- |
| Proyección de combustible | f2-01 servicios + UI | Summary + precio de referencia (spec 11) |
| Comparador de costos (mismo modelo/generación) | f2-02 | Volumen + consentimiento; benchmarks |
| Simulador de cambio de vehículo | f2-03 | Benchmarks / tarifas |
| Hoja de vida pública (enlace) | f2-04 | Solo lectura, revocable |
| Transferencia de propiedad | f2-05 | Historial viaja con el carro |
| Exportación (movimientos / PDF·Excel) | f2-06 | Dataset del periodo en API; UI genera o descarga |
| Ingesta programada de reglas | f2-07 (solo servicios) | Tras carga manual del 11 |
| MFA (TOTP / SMS) vía Clerk | f2-07 UI | Activable en Clerk; sin backend propio |
| Notificaciones push | Índice móvil Fase 2 | Solo móvil; sin par web |

En esta secuencia, **no hay servicio Insights/Express ni gateway/BFF**: los cálculos de Fase 2 viven en `web-services` y las pantallas en `web-ui` (decisión del tracker; el DDS aún nombra Insights Express).

### Fase 3 — Datos, IA y confianza

Pendiente de especificar en detalle:

- Verificación de identidad (cédula) y de vehículo (tarjeta de propiedad), con OCR/proveedor.
- Insignias en la hoja de vida pública.
- Buscador de costos reales y bot.
- Catálogo de repuestos y talleres con precios de referencia.

Estrategia comercial (suscripciones, directorio de talleres, flotas con conductores): [`commercial-strategy.md`](commercial-strategy.md). Fuera de los specs técnicos actuales.

## 5. Arquitectura vigente

```text
Usuario
  → web-ui (Next.js) / mobile-ui (Expo, pendiente)
    → Clerk (identidad y JWT)
    → web-services (.NET 8, seis capas)  [Bearer JWT]
      → PostgreSQL esquema core (Neon)
      → Redis (cache-aside; hoy opcional / diferido)
      → Almacenamiento S3 compatible (adjuntos)
```

| Pieza | Hoy |
| --- | --- |
| Tres proyectos independientes | Sí (`web-services`, `web-ui`, `mobile-ui`) |
| Identidad | Clerk; no hay `auth-service` |
| Dominio | Clean Architecture: Common, Domain, Application, Persistence, Infrastructure, Web API |
| Contrato HTTP | `/api/v1` + sobre `{ data, messages, statusCode }` |
| Persistencia | Repositorios + UoW; migraciones EF Core; Swagger en Development |
| Frontends | Features + Axios + TanStack Query + RHF/Zod; design system único |
| Insights Express / gateway | **No en la secuencia actual** |

Detalle: [`architecture.md`](context/architecture.md).

## 6. Modelo de datos (lo que hay en `core`)

Esquema PostgreSQL `core` implementado. Resumen de lo persistido:

- **Geografía:** `departments`, `cities` (DIVIPOLA / DANE).
- **Usuario de dominio:** `users` (`clerk_user_id`, ciudad, consentimiento Ley 1581). Sesión solo en Clerk.
- **Catálogo:** makes → models → trims; `vehicle_classes`; `vehicle_service_types`; `expense_categories`.
- **Vehículo:** `vehicles` (marca/modelo/trim, clase, servicio, placa, odómetro, status, `verification_status` = unverified en MVP), `vehicle_ownerships`, `vehicle_activities`, `vehicle_field_changes` (append-only).
- **Movimientos:** `expenses`, `maintenance_records`, `maintenance_items`, `fuel_logs`, `incomes` (ligados a actividad).
- **Operación:** `reminders`, `recurring_costs`, `attachments` (metadatos; binario fuera de PG).
- **Referencia:** `regulatory_rules` (filas versionadas; API de lectura/escritura en spec 11).

**Aún fuera de este esquema:** esquema `insights` (benchmarks, precios agregados) — Fase 2; `parts`, `workshops`, tablas de verificación — Fase 3.

**Ajustes reales frente al borrador del DDS** (el modelo vivo manda):

- Placa única entre vehículos activos no borrados.
- Baja de vehículo: soft delete + `status = inactive`.
- Proveedor de gasto como texto opcional (`provider_name`), no FK a talleres.
- Ingresos sin tabla de categorías aparte: van a la actividad vigente.
- Borrado de tanqueo en portal: `DELETE /expenses/{id}` (el API limpia el `fuel_log`).

Columnas e índices: [`modelo-de-datos.md`](context/dominio/modelo-de-datos.md).

## 7. Cálculos

| Cálculo | Estado |
| --- | --- |
| Utilidad del periodo (ingresos − gastos) | **En vivo** — `GET /vehicles/{id}/summary` y `monthSummary` en listado |
| Km recorridos (max − min odómetro con lecturas) | **En vivo** |
| Costo por km | **En vivo** (`null` si no hay km) |
| Consumo real (km entre tanques llenos ÷ galones) | **En vivo** (`null` si datos insuficientes) |
| Proyección de combustible | Fase 2 |
| Costo anual de tenencia + depreciación | No implementado (DDS); no hay spec Fase 1 |
| Simulador de cambio / benchmarks p25–p75 | Fase 2 |

Todo lo implementado es determinista (SQL + código). Sin IA.

## 8. API y pantallas

Prefijo real: `/api/v1/...`. Contrato completo: [`api.md`](context/dominio/api.md).

### Grupos publicados (API) ↔ portal web

| Grupo | Estado API | Portal |
| --- | --- | --- |
| Health / secure | Publicado | Operativo, sin UI de producto |
| `GET`/`PUT /users/me` | Publicado | Onboarding |
| Catálogo (makes…cities, expense-categories) | Publicado | Wizard + onboarding + formularios |
| Vehículos CRUD + activities | Publicado | Lista, detalle, alta/edición, actividad |
| Expenses / incomes CRUD | Publicado | Captura y edición en detalle |
| Fuel-logs GET/POST | Publicado | Alta; baja vía expense |
| Reminders + completar | Publicado | Pantalla + detalle |
| Recurring-costs GET/POST/PUT | Publicado | Listar y alta; **PUT sin UI** |
| Attachments | Publicado | Foto vehículo/gasto + preview |
| Summary | Publicado | Home + detalle |
| Webhook Clerk | Diferido | N/A |
| `GET /reference/rules` + admin approve | Previsto (spec 11) | Sin panel admin (correcto); chips de detalle tras 11 |

### Rutas del portal (`web-ui`)

1. Login / registro (Clerk, temizado).
2. `/onboarding` — ciudad, teléfono, consentimiento.
3. Home `/` — dashboard de control (KPIs, comparativo de flota, vencimientos, movimientos).
4. Lista de vehículos (tarjeta con métricas del mes).
5. Detalle — resumen, pestañas gastos / combustible / ingresos, foto, baja.
6. Wizard de alta/edición (Tipo → Ficha → Actividad → Legal).
7. Diálogos de captura: gasto, tanqueo, ingreso.
8. Recordatorios y costos recurrentes (`/vehicles/[id]/reminders`).

Componentes reutilizables: [`ui-registry.md`](context/web-ui/ui-registry.md).

**Principio de UX (sigue vigente):** un tanqueo o gasto debería registrarse en menos de 15 segundos; la app móvil de Fase 1 es la superficie pensada para esa captura.

## 9. Qué falta para cerrar la Fase 1

Orden práctico (alineado al tracker y a [`pendientes/`](pendientes/)):

1. **`web-services-11`** — `GET /reference/rules`; escritura y aprobación con **API key de carga** (no rol en `users`); invalidación de caché de reglas.
2. **Redis cache-aside** — catálogo (24 h), vehicle-summary (5 min), reglas/tarifas. Sin Redis, el sistema ya lee PostgreSQL.
3. **Webhook Clerk (Svix)** — `user.created` / `updated` / `deleted` → sync de `users`. Hoy solo JIT + `PUT /users/me`.
4. **Decisiones abiertas de backend** — carrera en alta JIT; reingreso tras soft-delete del mismo `sub` ([`pendientes/backend.md`](pendientes/backend.md)).
5. **Huecos de UI Fase 1** — editar costo recurrente; cablear estado reglamentario cuando exista el 11; copy legal definitivo Ley 1581 ([`pendientes/frontend.md`](pendientes/frontend.md)).
6. **`mobile-ui` 01 → 10** — misma funcionalidad que web, orientada a captura a una mano; candado `profileComplete` idéntico.

La Fase 1 del DDS **no cierra** sin móvil + spec 11 (y los diferidos de Redis/webhook que el plan de build asocia al cierre del MVP).

## 10. Fase 2 y 3 (mapa corto)

### Fase 2 — un párrafo por capacidad

- **Proyección de combustible:** estima gasto mensual/anual con km promedio, consumo real y precio de referencia del galón (`GET …/fuel-projection`).
- **Comparador:** rangos (p. ej. p25–mediana–p75) de mantenimiento para el mismo modelo/generación, solo con muestra suficiente y usuarios con consentimiento.
- **Simulador de cambio:** delta de costo mensual/anual al pasar a otro trim del catálogo, usando el uso de km del usuario.
- **Hoja de vida compartible:** enlace de solo lectura (crear, copiar, revocar) para compra/venta.
- **Transferencia:** nuevo dueño en CarLedger; historial permanece en el vehículo.
- **Exportación:** dataset del periodo desde API; CSV/Excel/JSON y PDF en cliente o descarga tabular.
- **Ingesta programada:** jobs que detectan cambios en fuentes y proponen reglas; aprobación humana antes de publicar.
- **MFA Clerk:** segundo factor TOTP/SMS en el flujo web (y biometría/MFA en el índice móvil).
- **Push (móvil):** recordatorios y vencimientos; spec aún no redactado.

Orden sugerido: servicios f2-01 → f2-07, luego UI f2-01 → f2-07 (MFA es solo Clerk). No empezar hasta cerrar Fase 1, salvo pedido explícito.

### Fase 3 — backlog

Verificación con documentos, insignias, buscador, bot, repuestos/talleres. El DDS detalla el flujo de verificación; aún no hay specs de implementación en `docs/specs/`.

## 11. Riesgos y preguntas

### Siguen abiertos

- ¿Quién mantiene el catálogo más allá del seed Colombia (trims / versiones)?
- ¿Modelo de negocio: gratis con datos como activo, suscripción para flotas, o ambos? (no bloquea el MVP técnico)
- Arranque en frío del comparador sin volumen de usuarios.
- Adopción: registrar gastos es un hábito; la móvil y la captura rápida importan.
- Privacidad / copy legal Ley 1581 definitivo.
- Confianza en historial autodeclarado (facturas y verificación en Fase 2–3 mitigan).

### Ya decidido (tracker)

- Mercado inicial: **Colombia** (COP, DANE, SOAT / tecnomecánica / pico y placa).
- Ingresos: registro simple ligado a actividad; sin conductores ni repartos en Fase 1.
- Consentimiento: pantalla de onboarding, no metadata de Clerk.
- Identidad: **Clerk**; sin `auth-service`.
- Fase 2 técnica en `web-services` + `web-ui`, sin Insights Express ni BFF en esta secuencia.

---

*Actualizar este archivo cuando cambie el estado global del MVP (cierre de 11, Redis, webhook, móvil o arranque de Fase 2). El detalle fino de cada cierre sigue en el [`progress-tracker`](context/progress-tracker.md).*
