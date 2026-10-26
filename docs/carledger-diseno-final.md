# CarLedger — Documento de diseño final para desarrollo

*Versión 2.0 · 20 de octubre de 2026 · Reemplaza a `vision-y-roadmap.md` y a `carledger-documento-de-diseno.md`.*

Este documento define **qué se quita, qué se cambia y qué se agrega** en CarLedger, y **cómo se hace**. No contiene preguntas abiertas: cada decisión ya está tomada y escrita en imperativo. Está escrito para que lo ejecute una persona o una IA sin necesidad de interpretar.

---

## 0. Cómo usar este documento

### 0.1 Reglas para quien implemente

1. **Fuente de verdad.** Si este documento contradice al DDS 0.2, a `estado-actual.md` o a `docs/context/`, **manda este documento**. Al terminar cada ID, actualizar `context/`, `specs/` y `api.md`.
2. **Un ID = una unidad de trabajo.** Cada cambio tiene un ID (`UX-01`, `DB-05`, `B-03`…). Cada ID se implementa completo (UI + API + migración + pruebas) y se entrega con su sección **Aceptación** cumplida.
3. **No agregar nada que no esté escrito.** Ni campos, ni pantallas, ni textos. Los textos de interfaz se copian **literalmente** de este documento.
4. **Si algo no está especificado**, implementar la opción más simple que cumpla las reglas globales de la sección 6 y anotarlo en el `progress-tracker`. No se detiene el trabajo.
5. **Orden.** Se respeta el orden de la sección 15. Nada de Fase 1B se empieza antes de pasar el Gate 1A; nada de móvil antes del Gate 1B-contrato.

### 0.2 Convenciones técnicas

| Tema | Regla |
| --- | --- |
| Backend | .NET 8, seis capas (Common, Domain, Application, Persistence, Infrastructure, Web API), EF Core con migraciones, esquema PostgreSQL `core`, columnas en `snake_case` |
| Frontend | Next.js, TanStack Query, React Hook Form + Zod, design system existente, Axios |
| Contrato HTTP | Prefijo `/api/v1`, JSON en `camelCase`, sobre `{ "data", "messages", "statusCode" }`, Bearer JWT de Clerk |
| Rutas | Se listan como `MÉTODO recurso`. La anidación exacta (`/vehicles/{vehicleId}/…` o plana) sigue la convención ya publicada en `api.md`; los recursos nuevos van planos con `vehicleId` en la ruta de creación y listado |
| Borrado | Soft delete (`deleted_at`) en todo lo nuevo |
| Zona horaria | Todas las fechas de negocio en `America/Bogota`; fechas sin hora como `date` |
| Dinero | `numeric(14,2)`, moneda COP, sin decimales en la interfaz |
| Prioridad | **P0** = bloquea adopción o muestra números engañosos; **P1** = mejora clara; **P2** = pulido |

---

## 1. Visión: lo que queremos

**CarLedger es la hoja de vida y la contabilidad de los vehículos que una persona tiene o administra.** Responde: ¿cuánto me cuesta, cuánto debo reservar, qué me toca hacerle, es rentable, me está dando problemas, y qué historial puedo mostrar al venderlo? Con los datos de muchos usuarios se vuelve una red de costos reales de tenencia en Colombia (talleres, estaciones, seguros, grúas, lavaderos) y, al final, el intermediario legal de la compraventa, con tramitadores a domicilio o virtuales.

### 1.1 Requerimientos del dueño del producto y su resolución

| ID | Lo que queremos | Estado hoy | Qué se hace | Fase / IDs |
| --- | --- | --- | --- | --- |
| V-01 | Hoja de vida de los vehículos que **tengo o administro**, aunque no sea el dueño | Historial sí; administrar vehículos ajenos **no** | Agregar roles (propietario, administrador, colaborador, lector) y flotas | 1B · B-01, B-02 |
| V-02 | Saber cuánto se me va al mes en mantener cada vehículo (moto y carro) | Hecho en web | Mantener; agregar promedio mensual | 1A · DB-10 |
| V-03 | Saber cuánto debería reservar al año | No existe | Costo anual y reserva mensual sugerida | 1B · B-08 |
| V-04 | Saber cuándo hacer cambios y mantenimientos | Recordatorios manuales | Pendientes unificados + plan de mantenimiento por clase/modelo | 1A · UX-05, UX-06 · 1B · B-09 |
| V-05 | Cuánto va realmente en gasolina | Hecho | Mantener; estación y precio por galón estructurados | 1B · B-04 |
| V-06 | Si es rentable tenerlo | Hecho, pero engañoso en vehículos personales | Resultado según uso (Ganancia o Costo neto) | 1A · DB-02, VD-03 |
| V-07 | Si el carro da muchos problemas / se va mucha plata en taller | No existe | Indicador de salud del vehículo | 1B · B-10 |
| V-08 | Historial para vender; mostrar al comprador lo que se le hizo y justificar el precio | Datos sí; hoja pública no | Hoja de vida pública con niveles de respaldo | 2 · F2-01 |
| V-09 | Flotas (taxis, camiones, plataformas, motos): costo vs ingreso por vehículo | Hecho en web (sin conductores) | Mantener; ingresos repetidos; conductores en Fase 4 | 1A · DB-08 · 1B · B-07 · 4 · F4-05 |
| V-10 | Ficha técnica útil para quien compra (no lo que está en internet) | Ficha básica | Ficha ampliada + eventos de historia | 1B · B-06, B-12 |
| V-11 | Comparar con otros usuarios del mismo modelo; decidir si cambio de carro | No existe | Comparador y simulador | 2 · F2-03, F2-04 |
| V-12 | Ver cuánto gastan realmente al mes muchos carros | No existe | Benchmarks agregados | 2 · F2-03 |
| V-13 | Seguros y pólizas: cuánto al mes, pago único o cuotas | Costo recurrente genérico | Entidad Póliza | 1B · B-05 |
| V-14 | Tecnomecánica y SOAT | Parcial | Pendientes + datos de referencia | 1 · F1-01 · 1A · UX-05 |
| V-15 | En qué taller se hizo el trabajo y si quedó bien | Texto libre | Proveedores normalizados + calificación | 1B · B-03 · 3 · F3-04 |
| V-16 | En qué bomba se tanquea y a qué precio el galón | No estructurado | Estación + precio por galón; mapa de precios | 1B · B-04 · 3 · F3-05 |
| V-17 | Plataforma centralizada: lleno mis datos y le sirven a otros | Parcial | Consentimiento de datos anónimos + agregados | 1 · F1-07 · 2 · F2-03 |
| V-18 | Bancos de talleres, gasolineras, lavaderos, grúas, pólizas (futuros aliados) | No existe | Directorio de proveedores | 1B · B-03 · 3 · F3-04 |
| V-19 | Al final del ciclo, ofertar por un carro con la plataforma como intermediaria legal | No existe | Publicación, ofertas y cierre | 4 · F4-01 a F4-03 |
| V-20 | Tramitadores propios; todo virtual o a domicilio | No existe | Órdenes de servicio y tramitadores | 4 · F4-03, F4-04 |
| V-21 | **Que sea simple**, porque lo usarán muchas personas mayores | Complejo | Fase 1A completa | 1A |
| V-22 | Gasto vs tanqueo: no duplicar combustible | Duplicado | Combustible solo por tanqueo | 1A · UX-01 |
| V-23 | Ingreso libre (un favor, alquilar la moto), sin "actividades" ni periodo confuso | Exige actividad y periodo | Ingreso simple de una sola vez | 1A · UX-03, UX-04 |
| V-24 | Recordatorios y costos recurrentes se pisan | Duplicados | Pendientes | 1A · UX-05, UX-06 |
| V-25 | Dashboard filtrable (vehículos, periodo, año, mes) que muestre solo lo que importa | Con ruido y cifras engañosas | Rediseño del dashboard | 1A · DB-01 a DB-10 |

---

## 2. Usuarios, uso y roles

| Usuario | Necesidad | Fase |
| --- | --- | --- |
| Dueño particular | Costo, pendientes, historial | 1, 1A |
| Administrador / delegado | Operar vehículos ajenos con permiso | 1B |
| Dueño de flota | Costo vs ingreso por vehículo | 1A, 1B |
| Vendedor | Hoja de vida que justifique el precio | 2 |
| Comprador | Historial verificable | 2, 3 |
| Aliados (talleres, estaciones, aseguradoras, tramitadores) | Clientes y reputación | 3, 4 |

**Uso del vehículo (reemplaza el término "actividad" en la interfaz):**

| Uso | Valor interno | Subtipos |
| --- | --- | --- |
| Personal | `personal` | — |
| Trabajo | `work` | Taxi, Plataforma, Reparto o domicilios, Carga, Alquiler, Otro |

El uso se deriva de la actividad vigente del vehículo (`vehicle_activities`): si es de tipo personal o no existe → `personal`; en cualquier otro caso → `work`.

---

## 3. Lo que existe hoy

### 3.1 Capacidades de la Fase 1

| Capacidad | Estado | Notas |
| --- | --- | --- |
| Registro / login (Clerk) | Hecho web | Móvil pendiente |
| Perfil de dominio (ciudad, teléfono, consentimiento Ley 1581) | Hecho web | Gate `/onboarding` |
| N vehículos, un propietario activo | Hecho | `vehicle_ownerships`; baja = soft delete + `inactive` |
| Catálogo marca/modelo/versión | Hecho | Seed Colombia + DIVIPOLA |
| Tres ejes: clase, servicio, actividad | Hecho | Actividades con vigencia |
| Gastos, mantenimientos, ítems | Hecho | `expenses`, `maintenance_records`, `maintenance_items` |
| Combustible (tanqueos) | Hecho | `fuel_logs`; baja vía `DELETE /expenses/{id}` |
| Ingresos ligados a actividad | Hecho | Sin conductores ni repartos |
| Odómetro con no regresión | Hecho | Invariante en API |
| Recordatorios (fecha y/o km) | Hecho web | Completar vía PUT |
| Costos recurrentes | Parcial | `PUT /recurring-costs/{id}` sin pantalla |
| Dashboard / summary | Hecho web | Redis summary diferido |
| Adjuntos | Hecho | Metadatos + almacenamiento S3 compatible |
| Datos de referencia | Pendiente | Spec 11; `regulatory_rules` ya existe |
| Redis cache-aside | Parcial | Puertos listos, get/set no-op |
| Móvil | Pendiente | Specs 01–10 abiertos, sin código |

Fase 2: specs redactados (web-services + web-ui), cero código. Fase 3: solo backlog.

### 3.2 Arquitectura y datos vigentes

```text
Usuario → web-ui (Next.js) / mobile-ui (Expo, pendiente)
  → Clerk (identidad, JWT)
  → web-services (.NET 8) → PostgreSQL esquema core (Neon) · Redis (diferido) · S3 compatible (adjuntos)
```

Sin `auth-service`, sin Insights Express, sin gateway/BFF.

Tablas de `core`: `departments`, `cities`, `users`, `makes`, `models`, `trims`, `vehicle_classes`, `vehicle_service_types`, `expense_categories`, `vehicles`, `vehicle_ownerships`, `vehicle_activities`, `vehicle_field_changes` (append-only), `expenses`, `maintenance_records`, `maintenance_items`, `fuel_logs`, `incomes`, `reminders`, `recurring_costs`, `attachments`, `regulatory_rules`.

Cálculos vigentes: utilidad (ingresos − gastos), km recorridos (máx − mín de lecturas del periodo), costo por km, consumo real (km entre tanques llenos ÷ galones). Todo determinista, sin IA.

### 3.3 Pantallas actuales (transcripción de las capturas)

**Dashboard "Inicio"** (cuenta con dos vehículos: Honda CB `XYZ45A` y Suzuki Swift `ABC123`).

- Título "Inicio"; subtítulo "Control de gastos, ingresos, utilidad y vencimientos de tu flota o de un vehículo."
- Filtros: **Ámbito** ("Toda la flota"), **Periodo** (botones Mes / Año), **Año** (2026), **Mes** (Octubre).
- Tarjetas: **Gastos** $722.014 (+351% vs periodo anterior) · **Ingresos** $150.000 (+58%) · **Utilidad** $-572.014 (-780%) · **Costo por km** $176 / km · **Consumo real** 500,0 km/gal · **Km recorridos** 4.100 km.
- **Comparativo por vehículo · Octubre de 2026** (tabla): Honda CB XYZ45A — gastos $45.600, ingresos $0, utilidad $-45.600, 0 km, "—"; Suzuki Swift ABC123 — gastos $676.414, ingresos $150.000, utilidad $-526.414, 4.100 km, $165 / km.
- **Gastos por categoría · Octubre de 2026**: una sola barra apilada (Combustible, Mantenimiento, Otros).
- **Ingresos vs gastos**: dos barras (Gastos $722.014, Ingresos $150.000) y "Utilidad neta: $ -572.014".
- **Participación por categoría**: Combustible 81% · $582.506; Mantenimiento 12% · $85.000; Otros 8% · $54.508.
- **Vencimientos y obligaciones** (al final de la página): SOAT, vence el 16 de abr de 2027, "En 178 días", XYZ45A; enlace "Ir a mis vehículos".
- **Gastos del periodo** (lista): Tanqueo lleno ABC123 $-125.520 · $-123.250 · lavado y aspirado (Otro) $-54.508 · Tanqueo lleno $-123.976 · Cambio de aceite UI (Mantenimiento) $-85.000 · Tanqueo lleno $-164.160 · Tanqueo lleno XYZ45A $-45.600.
- **Ingresos del periodo** (lista): "Ingreso UI spec 08" ABC123 · **daily** · $150.000.
- Barra lateral: Inicio, Mis vehículos; usuario al pie.

**Detalle de vehículo** (Honda CB, placa EVK82F).

- Migas: "Mis vehículos / Honda CB". Encabezado: foto, "Honda CB", insignia "Activo", placa; Año 2020, Combustible Gasolina, Odómetro 45.865 km, Actividad "Particular / personal", Color Anaranjada. Botones **Editar** y **Eliminar** (rojo).
- Botones: **Registrar gasto**, **Registrar tanqueo**, **Registrar ingreso**.
- Pestañas: Resumen, Gastos (1), Combustible (1), Ingresos (1).
- Tarjetas: **Gasto del mes** $1.220.965 ("Gastos del mes en curso") · **Ingreso del mes** $28.000 ("Ingresos del mes en curso") · **Utilidad neta** $-1.192.965 ("Ingresos – gastos del mes") · **Costo / km** "—" ("Sin km en el mes") · **Rendimiento** "—" ("Faltan dos tanques llenos").
- **Historial** con chips Todos, Gastos, Combustible, Ingresos: Mantenimiento 45.865 km $-1.180.000 (20 de oct de 2026) · Tanqueo lleno 45.865 km $-40.965 · Ingreso "Diario" $28.000.
- **Documentos y vencimientos**: Aceite, "A los 48.000 km", "Faltan 2.135 km", enlace "Ver todos los recordatorios".
- **Próximo aviso**: Aceite, "En 2.135 km", barra de progreso.
- Barra lateral: usuario "Usuario" (sin nombre).

### 3.4 Formularios actuales

| Formulario | Campos / opciones hoy |
| --- | --- |
| Registrar gasto | Categoría: Combustible, Anual, Mantenimiento, Otro, Tenencia (+ monto, fecha, etc.) |
| Registrar tanqueo | Tanqueo (lleno o no), km, valor, galones |
| Registrar ingreso | Actividad (sin opciones disponibles) + Periodo: Diario, Semanal, Mensual, Contrato (hasta fecha) |
| Costo recurrente | Categoría (tecnomecánica, impuesto, seguro), fecha de vencimiento, frecuencia, monto estimado |
| Recordatorio | Tipo (tecnomecánica, impuesto, seguro, aceite, otro), fecha **o** kilometraje, notas |
| Alta de vehículo | Wizard de 4 pasos: Tipo → Ficha → Actividad → Legal |

### 3.5 API actual (grupos)

Health/secure · `GET/PUT /users/me` · catálogo (makes, models, trims, classes, cities, expense-categories) · vehículos CRUD + activities · expenses e incomes CRUD · fuel-logs GET/POST · reminders + completar · recurring-costs GET/POST/PUT · attachments · summary (`GET /vehicles/{id}/summary`, `monthSummary` en listado). Diferido: webhook Clerk. Previsto: `GET /reference/rules`.

---

## 4. Resumen de cambios

### 4.1 Se quita

| Qué | Dónde | ID |
| --- | --- | --- |
| Categoría "Combustible" del formulario de gasto | Registrar gasto | UX-01 |
| Categorías "Anual" y "Tenencia" | Registrar gasto, catálogo | UX-02 |
| Selector de actividad | Registrar ingreso | UX-03 |
| Campo "Periodo" (Diario, Semanal, Mensual, Contrato) | Registrar ingreso | UX-04 |
| Recordatorios y Costos recurrentes como funciones separadas | Pantalla `/vehicles/[id]/reminders`, API `reminders` y `recurring-costs` | UX-05 |
| Wizard de 4 pasos y paso "Legal" | Alta/edición de vehículo | UX-08 |
| Filtros Ámbito, Año y Mes (4 controles) | Dashboard | DB-01 |
| Tarjetas "Consumo real" y "Km recorridos" | Dashboard | DB-04, DB-02 |
| Barra única "Gastos por categoría" (en vista Mes) | Dashboard | DB-06 |
| Bloque "Ingresos vs gastos" | Dashboard | DB-06 |
| Listas separadas "Gastos del periodo" e "Ingresos del periodo" | Dashboard | DB-07 |
| Porcentajes "vs periodo anterior" | Dashboard, detalle | DB-03 |
| "Utilidad" en vehículos personales | Dashboard, detalle, lista | DB-02, VD-03 |
| Bloques "Documentos y vencimientos" y "Próximo aviso" | Detalle | VD-01 |
| Pestañas Gastos, Combustible, Ingresos | Detalle | VD-02 |
| Botón "Eliminar" visible | Detalle | VD-07 |
| Subtítulos "…del mes en curso" | Detalle | VD-04 |

### 4.2 Se cambia

| Qué | De → a | ID |
| --- | --- | --- |
| Categorías de gasto | 5 → 4 (Combustible automática, Mantenimiento, Documentos e impuestos, Otros) + concepto | UX-01, UX-02 |
| Ingreso | Ligado a actividad con periodo → del vehículo, de una sola vez, con descripción libre | UX-03, UX-04 |
| Formularios de captura | Muchos campos → máx. 3 obligatorios con valores por defecto | UX-07 |
| Alta de vehículo | 4 pasos → 1 pantalla de 5 campos + tarjeta "Completa tu ficha" | UX-08 |
| Términos | Utilidad, Odómetro, Rendimiento, Ámbito… → glosario de la sección 6.2 | UX-09 |
| Formato de importes y fechas | `$ -125.520`, `daily` → `−$125.520`, "Diario"/etiquetas en español | UX-10 |
| Dashboard | Orden, KPIs por uso, filtros, listas | DB-01 a DB-10 |
| Costo por km de flota | Mezcla de vehículos → solo vehículos con km | DB-04 |
| Detalle de vehículo | Pestañas Resumen, Historial, Pendientes, Ficha | VD-02 |
| Lista de vehículos | Tarjeta con métricas según uso + próximo pendiente | VL-01 |
| Ingresos "Diario / Semanal / Mensual / Contrato" | Etiqueta sin efecto → ingresos repetidos que generan movimientos reales | B-07 |

### 4.3 Se agrega

| Qué | Fase | ID |
| --- | --- | --- |
| Pendientes con cierre de ciclo (completar crea el gasto y programa el siguiente) | 1A | UX-05, UX-06 |
| Edición de tanqueo | 1A | UX-01 |
| Actualizar kilometraje | 1A | VD-05 |
| Pantalla agregada `/pendientes` y entrada en el menú | 1A | NAV-01 |
| Promedio mensual de gasto | 1A | DB-10 |
| Validaciones suaves de plausibilidad | 1A | UX-11 |
| Roles sobre el vehículo e invitaciones | 1B | B-01 |
| Flotas (agrupación) | 1B | B-02 |
| Proveedores normalizados y calificación privada | 1B | B-03 |
| Estación y precio por galón | 1B | B-04 |
| Pólizas | 1B | B-05 |
| Eventos de historia y ficha ampliada | 1B | B-06, B-12 |
| Ingresos repetidos | 1B | B-07 |
| Costo anual y reserva mensual | 1B | B-08 |
| Plan de mantenimiento | 1B | B-09 |
| Salud del vehículo | 1B | B-10 |
| Importación de histórico (CSV/Excel) | 1B | B-11 |
| Hoja de vida pública, transferencia, comparador, simulador, proyección, exportación | 2 | F2-xx |
| Verificación, verificado por taller, insignias, directorio con reseñas, precios de combustible, buscador/bot, repuestos | 3 | F3-xx |
| Venta, ofertas, tramitadores, flotas avanzadas, suscripciones | 4 | F4-xx |

---

## 5. Decisiones de diseño (finales)

| # | Decisión | Razón |
| --- | --- | --- |
| D-01 | El tanqueo es la única forma de registrar combustible. | Elimina duplicidad (V-22). |
| D-02 | Cuatro categorías de gasto y siete conceptos fijos. | Menos opciones, datos comparables. |
| D-03 | El ingreso pertenece al vehículo; la actividad es interna y opcional. | V-23. |
| D-04 | Todo ingreso se registra "una sola vez". La recurrencia llega en 1B y **genera movimientos reales**. | Evita un campo que aparente recurrencia sin generarla. |
| D-05 | Recordatorios y costos recurrentes se reemplazan por una sola tabla `pending_items`; se migran y se retiran las rutas antiguas. | No hay consumidores externos (móvil sin código). |
| D-06 | "Anual" y "Tenencia" migran a "Documentos e impuestos". | Ambas agrupan obligaciones de documentos e impuestos. |
| D-07 | La lógica de resultados vive en el servidor (`GET /dashboard`, `summary`), no en el cliente. | Web y móvil muestran lo mismo. |
| D-08 | Vehículo personal: nunca "Ganancia". Con ingresos muestra "Costo neto". Trabajo: "Ganancia". | Evita números engañosos. |
| D-09 | Las comparaciones se muestran en pesos, no en porcentaje, y solo si el periodo anterior tuvo historial completo. | Los % sobre bases pequeñas o negativas confunden. |
| D-10 | El paso "Legal" del wizard se elimina; sus campos pasan sin cambios a la pestaña Ficha. | Ningún dato se pierde y nada es obligatorio al crear. |
| D-11 | Se agrega la Fase 1A antes de 1B y del móvil; el contrato de 1B se cierra antes del móvil. | Evita rehacer el móvil. |
| D-12 | Invitaciones a administrar un vehículo por **enlace de un solo uso** (7 días), compartible por WhatsApp. No se envían correos. | No requiere infraestructura de correo; es natural para el usuario. |
| D-13 | OCR de facturas y de documentos va en Fase 3. La importación de histórico de 1B es solo CSV/Excel. | Costo y complejidad. |
| D-14 | Las calificaciones de proveedores son **privadas** en 1B y públicas (opt-in, moderadas) en Fase 3. | Reduce riesgo de difamación. |
| D-15 | La plataforma no custodia dinero en la compraventa; el pago se hace con un aliado de pagos (Fase 4). | Responsabilidad legal y financiera. |
| D-16 | Gratis para particulares; suscripción por vehículo desde el cuarto vehículo activo, solo desde Fase 4. Hoja de vida pública y comparador son gratis. | Datos como activo; flotas pagan. Nada de cobro antes de Fase 4. |
| D-17 | Fase 4 (ofertas, cierre, tramitación) no empieza sin concepto jurídico escrito sobre intermediación y tramitación. Es un requisito de negocio, no una tarea de desarrollo. | Cumplimiento. |

---

## 6. Reglas globales

### 6.1 Modelo conceptual (lo que ve el usuario)

| Concepto | Qué es | Se crea con |
| --- | --- | --- |
| **Vehículo** | Con un **uso** (Personal o Trabajo) | Alta de vehículo |
| **Movimiento** | Algo que ya pasó con plata: **gasto**, **tanqueo** o **ingreso** | "Registrar gasto / tanqueo / ingreso" o al completar un pendiente |
| **Pendiente** | Algo que viene: documento por vencer o mantenimiento por km o fecha | "Agregar pendiente" o sugerido por el plan |

### 6.2 Glosario (textos exactos de interfaz)

| Antes | Ahora |
| --- | --- |
| Utilidad, Utilidad neta | **Ganancia** (si es negativa se titula **Pérdida**) |
| Odómetro | **Kilometraje** |
| Costo / km | **Costo por km** |
| Rendimiento, Consumo real | **Km por galón** |
| Ámbito: Toda la flota | **Todos mis vehículos** |
| Periodo, Año, Mes | **Ver por** (Mes / Año) con navegador ‹ ›  |
| Comparativo por vehículo | **Mis vehículos** |
| Vencimientos y obligaciones, Próximo aviso | **Lo que viene** (dashboard) / **Pendientes** (detalle y pantalla) |
| Recordatorio, Costo recurrente | **Pendiente** |
| Anual, Tenencia | **Documentos e impuestos** |
| Actividad | **Uso** |
| Eliminar vehículo | **Quitar vehículo** |
| Tanqueo lleno | **Tanqueo** con opción "Llené el tanque" |
| Gastos por categoría / Participación por categoría | **En qué se va la plata** |
| Gastos del periodo + Ingresos del periodo | **Últimos movimientos** |

### 6.3 Conceptos y categorías de gasto

| Concepto (`conceptCode`) | Texto del botón | Categoría (`categoryCode`) |
| --- | --- | --- |
| `oil_change` | Cambio de aceite | `maintenance` (Mantenimiento) |
| `maintenance_general` | Mantenimiento o reparación | `maintenance` |
| `soat` | SOAT | `documents` (Documentos e impuestos) |
| `tecnomecanica` | Tecnomecánica | `documents` |
| `vehicle_tax` | Impuesto vehicular | `documents` |
| `insurance` | Seguro | `documents` |
| `other` | Otro gasto | `other` (Otros) |
| *(solo vía tanqueo)* | — | `fuel` (Combustible) |

El servidor deriva `categoryCode` a partir de `conceptCode`. El catálogo se expone en `GET /catalog/expense-concepts` → `[{ code, label, categoryCode }]` y es la única fuente de estos textos para web y móvil.

### 6.4 Formato

| Elemento | Regla |
| --- | --- |
| Importes | `$1.220.965` (es-CO, punto de miles, sin decimales) |
| Listas con gastos e ingresos mezclados | Gasto `−$40.965` en color de texto normal; ingreso `+$28.000` en verde |
| Listas de un solo tipo (solo gastos) | Sin signo |
| Fechas | `20 oct 2026` |
| Meses | Minúscula en frases ("que septiembre"), mayúscula inicial en títulos ("Octubre 2026") |
| Valores internos (`daily`, `fuel`, `oil_change`…) | **Nunca** se muestran; siempre pasan por un único archivo de etiquetas en español |
| Vehículos | Siempre **nombre + placa** ("Honda CB · EVK82F") |
| Ganancia / Pérdida | Verde / rojo **y** la palabra; nunca solo color |

### 6.5 Validaciones

| Campo | Regla (bloquea) | Mensaje |
| --- | --- | --- |
| Monto | Entero ≥ 1 y ≤ 999.999.999 | "Escribe cuánto fue." |
| Fecha | No futura | "La fecha no puede ser futura." |
| Kilometraje | ≥ último registrado del vehículo | "El kilometraje no puede ser menor a {n} km, el último que registraste." |
| Placa | Carro: `^[A-Z]{3}\d{3}$` · Moto: `^[A-Z]{3}\d{2}[A-Z]$` · Otros tipos: cualquiera de las dos; se convierte a mayúsculas | "Revisa la placa. Ejemplo: ABC123." |
| Placa duplicada | Única entre vehículos activos no borrados | "Ya tienes un vehículo con esa placa." |
| Año | 1980 a año actual + 1 | "Revisa el año del vehículo." |
| Galones | 0,1 a 300 | "Revisa los galones." |

**Validaciones suaves (advierten, no bloquean):**

| Caso | Mensaje |
| --- | --- |
| Precio por galón fuera de 5.000–40.000 COP | "El precio por galón parece fuera de lo normal. Revisa el valor y los galones." |
| Km por galón fuera del rango de la clase (carro, camioneta, taxi: 10–90 · moto: 60–300 · camión, bus: 3–40) | "El rendimiento calculado ({x} km por galón) parece fuera de lo normal. Revisa los galones o el kilometraje." |
| Gasto > 10 veces el promedio de gastos del vehículo | "Este valor es mucho más alto de lo habitual. ¿Está bien?" |

### 6.6 Cálculos (los implementa el servidor)

| Cálculo | Regla |
| --- | --- |
| **Km del periodo** (por vehículo) | Última lectura del periodo − lectura base. Base = última lectura anterior al inicio del periodo; si no existe, primera lectura del periodo. Lecturas = odómetro de gastos, tanqueos e ingresos, y cambios de `odometer_km` en `vehicle_field_changes`. |
| **Costo por km** (vehículo) | Gastos del periodo ÷ km del periodo; `null` si km = 0. |
| **Costo por km** (agregado) | Suma de gastos **solo de los vehículos con km > 0** ÷ suma de km de **esos mismos** vehículos. Redondeo a entero. |
| **Km por galón** | Solo por vehículo, nunca agregado: km entre tanques llenos consecutivos ÷ galones. `null` si faltan dos tanques llenos. `suspect = true` si queda fuera del rango de la clase (6.5). |
| **Promedio mensual** | Promedio de gastos de los últimos 3 meses calendario completos con datos; en vista Año = total del año ÷ meses transcurridos. `null` si no hay un mes completo. |
| **Uso del vehículo** | `work` si la actividad vigente no es personal; si no, `personal`. |
| **Resultado del vehículo** | `work`: ingresos − gastos, `resultKind = "profit"`. `personal` con ingresos en el periodo: gastos − ingresos, `resultKind = "netCost"`. `personal` sin ingresos: `resultKind = null`. |
| **Modo del dashboard** (`displayMode`) | `work` si algún vehículo del alcance es `work`; si no, `withIncome` si hay ingresos en el periodo; si no, `personal`. En `work`, el resultado suma todos los vehículos del alcance seleccionado. |
| **Comparación con el periodo anterior** | `available = true` solo si el movimiento más antiguo de los vehículos del alcance es **anterior o igual** al inicio del periodo anterior. Se expresa como diferencia en pesos. Nunca en porcentaje. |
| **Frases de comparación** | Gastos: "↑ $160.000 más que septiembre" / "↓ $50.000 menos que septiembre". Ganancia: "Mejor que septiembre por $X" / "Peor que septiembre por $X". Costo neto: "$X más que septiembre" / "$X menos que septiembre". En vista Año el mes se reemplaza por el año ("que 2025"). |

### 6.7 Textos de estados vacíos y de ayuda

| Situación | Texto |
| --- | --- |
| Sin vehículos | "Aún no tienes vehículos. Agrega el primero para empezar." + botón "Agregar vehículo" |
| Sin movimientos en el periodo | "Todavía no hay movimientos en este periodo. Registra tu primer tanqueo o gasto." |
| Sin pendientes | "No tienes pendientes. Agrega el vencimiento de tu SOAT." + botón "Agregar pendiente" |
| Km por galón sin datos | "Registra otro tanqueo con tanque lleno para calcular tus km por galón." |
| Costo por km sin km | "Registra el kilometraje en tu próximo tanqueo para calcular el costo por km." |
| Promedio mensual sin datos | "Aún no hay un mes completo para calcular tu promedio." |

### 6.8 Accesibilidad

| Aspecto | Regla |
| --- | --- |
| Texto | Cuerpo ≥ 16 px; texto secundario ≥ 14 px |
| Contraste | ≥ 4,5:1 en todo texto, incluido el secundario |
| Objetivos táctiles | ≥ 44 × 44 px |
| Color | Nunca como único canal (agregar texto o ícono: ↑ ↓, "Vencido", "Pérdida") |
| Formularios | Una columna, etiquetas visibles, teclado numérico en importes y km, errores en español junto al campo |
| Acciones destructivas | En menú "⋯", con confirmación y, cuando aplique, deshacer |
| Pestañas | Máximo 4 por pantalla |

---

## 7. Fase 1 — Cierre del MVP

Se ejecuta en paralelo al backend de la Fase 1A. Debe terminar antes del Gate Fase 1 (sección 15).

### F1-01 Datos de referencia (`web-services-11`) — P0

- `GET /reference/rules?type=&cityId=&vehicleClassId=&asOf=` → reglas aprobadas vigentes: `{ id, type, cityId, params, validFrom, validTo, source }`. Tipos: `pico_y_placa`, `soat_rate`, `tecnomecanica_rule`, `fuel_price`, `vehicle_tax_rate`.
- `POST /admin/reference/rules` (crea borrador) y `POST /admin/reference/rules/{id}/approve`, protegidos con cabecera `X-Api-Key` (clave en configuración `Reference:ApiKey`, comparación en tiempo constante). No hay rol de admin en `users`.
- Versionado: aprobar una regla nueva cierra la anterior (`valid_to`).
- Al aprobar se invalida la caché `rules:*`.
- **Aceptación:** una regla aprobada aparece en el GET; sin clave el POST devuelve 401.

### F1-02 Redis cache-aside — P0

| Clave | TTL | Invalidación |
| --- | --- | --- |
| `catalog:{kind}` | 24 h | Al cambiar el seed |
| `summary:{vehicleId}:{periodKey}` y `dashboard:{userId}:{scopeKey}:{periodKey}` | 5 min | Cualquier escritura de movimiento, kilometraje o pendiente del vehículo |
| `rules:{type}:{cityId}` | 24 h | Al aprobar reglas |

Si Redis falla: capturar, registrar y leer de PostgreSQL. **Aceptación:** segunda lectura idéntica sin consulta a BD; escritura invalida la clave.

### F1-03 Webhook de Clerk — P0

- `POST /webhooks/clerk`, firma Svix verificada con `CLERK_WEBHOOK_SECRET`; firma inválida → 400.
- `user.created`: crear `users` con `profile_complete = false`. `user.updated`: actualizar correo y nombre. `user.deleted`: soft delete del usuario, revocar membresías, vehículos donde era único propietario → `inactive`; a los 30 días anonimizar datos personales (teléfono, ciudad).
- **Aceptación:** los tres eventos reflejados en `users`; reintento idempotente.

### F1-04 Alta JIT sin carrera — P0

Índice único en `users.clerk_user_id`. Crear con `INSERT … ON CONFLICT (clerk_user_id) DO NOTHING` y luego `SELECT`. **Aceptación:** dos peticiones simultáneas generan un solo usuario.

### F1-05 Reingreso tras soft delete — P1

Si el `sub` pertenece a un usuario con `deleted_at`: reactivarlo (`deleted_at = null`), poner `profile_complete = false` (obliga a repetir onboarding y consentimientos) y **no** restaurar vehículos. **Aceptación:** el usuario reingresa y ve `/onboarding`.

### F1-06 Estado reglamentario en Ficha — P1 (requiere F1-01)

En la pestaña Ficha, sección "Estado reglamentario": chip de **Pico y placa** ("Hoy no circula" / "Hoy circula") según ciudad de la placa y último dígito, más los vencimientos de SOAT y tecnomecánica tomados de Pendientes. Sin regla para la ciudad → no se muestra el chip.

### F1-07 Consentimientos y onboarding — P1

- `/onboarding` pide: ciudad, teléfono y dos casillas: (1) **obligatoria** "Acepto el tratamiento de mis datos personales según la política de privacidad" y (2) **opcional**, desmarcada: "Quiero aportar mis datos de forma anónima para comparativos de costos".
- Guardar `consent_at`, `consent_version`, `consent_aggregate_at` (nulo si no acepta).
- **Aceptación:** sin la casilla 1 no se avanza; la casilla 2 puede cambiarse luego desde un interruptor en el pie de la barra lateral ("Datos anónimos: activado/desactivado").

### F1-08 Móvil — ver sección 10.

---

## 8. Fase 1A — Simplificar

Objetivo: que cualquier persona, incluidas las mayores, registre y entienda su información sin perderse. Orden de trabajo en la sección 15.

### 8.1 Formularios y conceptos

#### UX-01 Combustible solo por tanqueo — P0

- **Hoy:** Combustible aparece como categoría de gasto y además existe "Registrar tanqueo".
- **Quitar:** la opción Combustible del formulario de gasto.
- **Cambiar:** `POST /expenses` rechaza conceptos de combustible con 422 y mensaje "El combustible se registra con 'Registrar tanqueo'."
- **Agregar:** `PUT /fuel-logs/{id}` para editar un tanqueo (monto, galones, km, lleno, fecha). El borrado sigue por `DELETE /expenses/{id}`. Al tocar un tanqueo en el historial se abre el formulario de tanqueo precargado.
- **Aceptación:** crear tanqueo genera un gasto `fuel` automático; editarlo actualiza ambos; `POST /expenses` con combustible devuelve 422.

#### UX-02 Categorías y conceptos — P0

- **Hoy:** Combustible, Anual, Mantenimiento, Otro, Tenencia.
- **Cambiar:** catálogo de categorías a `fuel`, `maintenance`, `documents`, `other` (sección 6.3). Agregar `expenses.concept_code varchar(30) null`, con restricción a los siete valores de 6.3.
- **Migración:**
  1. Anual → `documents`. Tenencia → `documents`. Mantenimiento → `maintenance`. Otro → `other`. Combustible → `fuel`. Reasignar `expenses.category_id` y marcar `is_active = false` en las categorías antiguas (conservar filas por integridad).
  2. `concept_code` de gastos migrados por palabra clave en la descripción (sin distinguir mayúsculas): "aceite" → `oil_change`; "soat" → `soat`; "tecno" → `tecnomecanica`; "impuesto" → `vehicle_tax`; "seguro" → `insurance`; resto de `maintenance` → `maintenance_general`; resto de `documents` → `null`; `other` → `other`.
- **Contrato:** `POST /expenses` y `PUT /expenses/{id}` reciben `conceptCode`; `categoryCode` ya no se envía y el servidor lo deriva. `GET /catalog/expense-concepts` entrega la lista. Se conserva `maintenanceItems` opcional.
- **Aceptación:** la suma de gastos por vehículo antes y después de migrar es idéntica; el formulario muestra solo los siete botones; ningún gasto queda sin categoría.

#### UX-03 Ingreso sin actividad — P0

- **Hoy:** el formulario pide una actividad que el usuario no ve ni entiende.
- **Quitar:** el selector de actividad.
- **Cambiar:** `incomes.activity_id` pasa a `NULL` permitido. `POST /incomes` ya no recibe `activityId`: el servidor asigna la actividad vigente del vehículo si existe, o `null`.
- **Agregar:** el botón "Registrar ingreso" aparece en **todos** los vehículos, incluidos los personales (alquilar la moto, un favor).
- **Aceptación:** un ingreso se guarda en un vehículo personal sin elegir actividad.

#### UX-04 Ingreso sin periodo — P0

- **Hoy:** Periodo Diario, Semanal, Mensual o Contrato, sin opción "una sola vez"; un ingreso "Diario" cuenta una sola vez en el mes.
- **Quitar:** el campo Periodo del formulario y su subtítulo en el historial.
- **Cambiar:** el campo de periodo de `incomes` queda opcional y no se muestra; los registros antiguos lo conservan.
- **Aceptación:** el formulario de ingreso no menciona periodo; el historial muestra la descripción del ingreso.

#### UX-05 Pendientes unificados — P0

- **Hoy:** `reminders` y `recurring_costs`, dos formularios y dos listas con ítems repetidos.
- **Quitar:** la pantalla `/vehicles/[id]/reminders` (redirige a `/vehicles/[id]?tab=pendientes`) y las rutas `reminders` y `recurring-costs`.
- **Agregar:** tabla `core.pending_items`:

| Columna | Tipo | Regla |
| --- | --- | --- |
| `id` | uuid | PK |
| `vehicle_id` | uuid | FK, obligatoria |
| `concept_code` | varchar(30) | Uno de los siete conceptos de 6.3 |
| `title` | varchar(80) null | Obligatorio si `concept_code = other` |
| `due_date` | date null | |
| `due_odometer_km` | int null | Al menos uno de `due_date` o `due_odometer_km` |
| `repeat_every_months` | int null | Para repetir por tiempo |
| `repeat_every_km` | int null | Para repetir por km |
| `estimated_amount` | numeric(14,2) null | |
| `notify_days_before` | int | Default 30 |
| `notify_km_before` | int | Default 500 |
| `notes` | text null | |
| `status` | varchar(10) | `pending` o `done` |
| `completed_at` | timestamptz null | |
| `completed_expense_id` | uuid null | FK a `expenses` |
| `plan_item_id` | uuid null | FK a `maintenance_plan_items` (1B) |
| `created_by_user_id` | uuid | |
| `created_at`, `updated_at`, `deleted_at` | timestamptz | |

- **Migración:** `reminders` → `pending_items` (tecnomecánica → `tecnomecanica`, impuesto → `vehicle_tax`, seguro → `insurance`, aceite → `oil_change`, otro → `other`; si el origen es SOAT → `soat`; fecha → `due_date`; km → `due_odometer_km`; notas). `recurring_costs` → `pending_items` (misma correspondencia de categoría; vencimiento → `due_date`; frecuencia anual/semestral/trimestral/mensual → `repeat_every_months` 12/6/3/1; monto → `estimated_amount`). Las tablas antiguas se renombran `*_legacy` y se eliminan en la migración de B-03.
- **Contrato:**
  - `GET pending-items` por vehículo (`status=pending|done|all`, default `pending`), ordenado por urgencia.
  - `GET /pending-items/upcoming?vehicleId=&limit=3` entre vehículos, para el dashboard.
  - `POST pending-items`, `PUT /pending-items/{id}`, `DELETE /pending-items/{id}`.
  - `POST /pending-items/{id}/complete` (ver UX-06).
  - Cada ítem devuelve `urgency` (`ok`, `due_soon`, `overdue`), `remainingDays` y `remainingKm`.
- **Urgencia:** `remainingDays = due_date − hoy`; `remainingKm = due_odometer_km − kilometraje actual del vehículo`. `overdue` si alguno es negativo. `due_soon` si `remainingDays ≤ notify_days_before` o `remainingKm ≤ notify_km_before`. Con fecha y km, vale el peor de los dos.
- **Interfaz:**
  - Nueva pantalla **`/pendientes`** (todos los vehículos, con selector de vehículo) y entrada **"Pendientes"** en el menú lateral (Inicio, Mis vehículos, Pendientes). El mismo componente es la pestaña Pendientes del detalle.
  - Fila: punto de color (verde ok, ámbar por vencer, rojo vencido), título, "Vehículo · PLACA", texto de tiempo ("Vence el 16 abr 2027 · en 178 días", "Faltan 2.135 km", "Vencido hace 5 días") y botón **Hecho**.
  - **Formulario "Agregar pendiente":**

| Campo | Obligatorio | Detalle |
| --- | --- | --- |
| ¿Qué es? | Sí | Botones: SOAT, Tecnomecánica, Impuesto vehicular, Seguro, Cambio de aceite, Otro. Si es Otro, aparece "¿Cómo se llama?" (obligatorio) |
| ¿Cuándo? | Sí | Solo el campo que aplica: documentos → "Fecha de vencimiento"; aceite y otros → "A los ___ km" o "En fecha" (el usuario elige uno o ambos) |
| ¿Cada cuánto? | No | Documentos: "Cada año" (12 meses). Aceite: "Cada ___ km". Otros: ninguno |
| Valor aproximado | No | |
| Avisarme | No | Plegado en "Cambiar aviso": días antes y km antes |

- **Aceptación:** existe un solo formulario y una sola lista; los datos migrados aparecen; las rutas antiguas responden 404; `/vehicles/[id]/reminders` redirige.

#### UX-06 Cerrar el ciclo — P0

- **Agregar:** `POST /pending-items/{id}/complete` con cuerpo `{ "amount": 85000 | null, "date": "2026-10-20", "odometerKm": 48010 | null, "providerName": null, "existingExpenseId": null }`.
  - Si viene `amount`: crea el gasto con el `conceptCode` del pendiente y la categoría derivada, usando fecha y km indicados.
  - Si viene `existingExpenseId`: vincula ese gasto (no crea otro).
  - Si no viene ninguno: lo completa sin gasto.
  - Marca `status = done`, `completed_at`, `completed_expense_id`.
  - Si el pendiente se repite: crea el siguiente con `due_date = due_date anterior + repeat_every_months` y `due_odometer_km = odometerKm informado + repeat_every_km`.
  - Respuesta: `{ completedItem, expense, nextItem }` (`expense` y `nextItem` pueden ser `null`).
- **Interfaz del botón Hecho:** diálogo "¿Cuánto pagaste?" con valor precargado (`estimated_amount`), "Fecha" (hoy), "Kilometraje" (actual) y botones "Guardar" y "Omitir valor" (completa sin gasto).
- **Vinculación desde un gasto:** al guardar un gasto con `conceptCode` igual al de un pendiente abierto del mismo vehículo, mostrar: "¿Es el pendiente «{título}»?" con botones "Sí, marcarlo como hecho" (llama a `complete` con `existingExpenseId`) y "No".
- **Aceptación:** completar "Cambio de aceite" cada 5.000 km con 48.010 km crea el gasto y el siguiente pendiente a 53.010 km.

#### UX-07 Formularios mínimos — P0

Máximo **3 campos obligatorios** por formulario de captura; el resto va plegado en "Agregar detalles". Vehículo y fecha vienen precargados.

**Registrar gasto**

| Campo | Obligatorio | Por defecto |
| --- | --- | --- |
| ¿Qué fue? (siete botones de 6.3) | Sí | — |
| ¿Cuánto fue? | Sí | — |
| Fecha | No | Hoy |
| Kilometraje | Sí solo en Cambio de aceite y Mantenimiento o reparación | Último kilometraje del vehículo |
| Detalle (texto, 120) | Sí solo en "Otro gasto" | Vacío (si no se escribe, el nombre del movimiento es el texto del botón) |
| **Agregar detalles** (plegado): Proveedor, Nota, Foto o factura | No | — |

**Registrar tanqueo**

| Campo | Obligatorio | Por defecto |
| --- | --- | --- |
| ¿Cuánto pagaste? | Sí | — |
| ¿Cuántos galones? | Sí | — |
| Kilometraje | Sí | Último kilometraje (advertir si es menor) |
| ¿Llenaste el tanque? | No | **Sí** |
| Fecha | No | Hoy |
| **Agregar detalles** (plegado): Estación (texto; en 1B pasa a proveedor), Foto del recibo | No | — |

Debajo de galones se muestra "Precio por galón: $X" calculado y de solo lectura.

**Registrar ingreso**

| Campo | Obligatorio | Por defecto |
| --- | --- | --- |
| ¿Cuánto te entró? | Sí | — |
| ¿De qué fue? (texto libre; botones sugeridos: Trabajo o viaje, Alquiler, Favor, Otro, que rellenan el texto) | No | Descripción "Ingreso" |
| Fecha | No | Hoy |

- **Aceptación:** un usuario registra un tanqueo con 2 campos escritos (valor y galones) y 1 toque en Guardar.

#### UX-08 Alta y edición de vehículo en una pantalla — P0

- **Hoy:** wizard Tipo → Ficha → Actividad → Legal.
- **Quitar:** el wizard y el paso "Legal".
- **Agregar:** una sola pantalla "Agregar vehículo":

| Campo | Obligatorio | Detalle |
| --- | --- | --- |
| Tipo | Sí | Carro, Moto, Camioneta, Camión, Taxi (determina `vehicle_class_id`) |
| Placa | Sí | Validación de 6.5 |
| Marca, modelo y año | Sí | Autocompletado del catálogo; enlace "No lo encuentro" abre dos textos libres (marca y modelo), guardados en `vehicles.custom_make` y `vehicles.custom_model` (nuevas columnas `varchar(60) null`; `make_id` y `model_id` pasan a `NULL` permitido, con restricción: o FK o texto) |
| Kilometraje actual | Sí | Entero 0 a 3.000.000 |
| ¿Para qué lo usas? | Sí | **Personal** o **Trabajo**; si Trabajo, aparece "¿En qué trabaja?" con los subtipos de la sección 2. Crea la actividad vigente |

  El combustible se toma del catálogo (versión o modelo) y, si no existe, es Gasolina; se edita en la Ficha.

- **Tarjeta "Completa tu ficha"** (en el detalle tras guardar): lista con **Foto**, **Color**, **Combustible**, **¿Cuándo vence el SOAT?** y **¿Y la tecnomecánica?**. Las dos últimas crean pendientes (`soat`, `tecnomecanica`, repetición 12 meses). Cada ítem completado desaparece; la tarjeta incluye "Ahora no", que guarda `vehicles.profile_card_dismissed_at`.
- **Edición:** misma pantalla con secciones **Datos**, **Uso** y **Ficha**. Cambiar el uso cierra la actividad vigente (fecha fin hoy) y abre otra.
- **Campos del antiguo paso Legal:** se conservan, sin cambiar su contenido, en la sección "Datos legales" de la pestaña Ficha y de la edición. Ninguno es obligatorio.
- **Aceptación:** un usuario nuevo crea su primer vehículo con 5 campos (6 si es de trabajo) en menos de 60 segundos; el vehículo queda guardado sin foto, color ni legales.

#### UX-09 Glosario aplicado — P1

Reemplazar en toda la interfaz web (y usar en móvil) los términos de la sección 6.2. **Aceptación:** búsqueda en el código de los textos antiguos ("Utilidad", "Odómetro", "Consumo real", "Rendimiento", "Toda la flota", "Anual", "Tenencia", "Recordatorio", "Costo recurrente", "Actividad" como etiqueta visible) sin resultados en la interfaz.

#### UX-10 Formato y localización — P0

- Una única función `formatCop(value, { signed })` y un único archivo de etiquetas en español para todos los valores internos. Corregir "daily" → etiqueta en español en todas las listas.
- Importes y fechas según 6.4.
- **Aceptación:** prueba automática que falla si se renderiza un valor interno crudo (`daily`, `weekly`, `fuel`, `oil_change`…); importes con formato `−$125.520` o `$125.520`, nunca `$ -125.520`.

#### UX-11 Validaciones suaves y duras — P1

Implementar las tablas de 6.5. El API devuelve las duras como 422; las suaves se muestran en el cliente como aviso ámbar con el botón "Guardar de todos modos". **Aceptación:** un tanqueo que da 500 km por galón en un carro muestra el aviso y puede guardarse.

#### UX-12 Accesibilidad — P1

Aplicar 6.8 a todas las pantallas del portal. **Aceptación:** auditoría automática de contraste sin errores y tamaños mínimos verificados en pantallas de dashboard, detalle y formularios.

#### UX-13 Nombre de usuario — P2

La barra lateral muestra `fullName`, o `firstName`, o la parte local del correo, en ese orden. Nunca "Usuario".

#### NAV-01 Menú lateral — P0

Ítems: **Inicio**, **Mis vehículos**, **Pendientes**. Usuario y el interruptor "Datos anónimos" al pie.

### 8.2 Dashboard (Inicio)

#### Contrato: `GET /dashboard` (nuevo) — P0

Parámetros: `vehicleId?` o `fleetId?` (1B), `period=month|year`, `year`, `month` (si `period=month`). Respuesta:

```json
{
  "data": {
    "period": { "type": "month", "year": 2026, "month": 10, "from": "2026-10-01", "to": "2026-10-31" },
    "displayMode": "personal",
    "totals": {
      "expenses": 722014,
      "incomes": 150000,
      "result": -572014,
      "resultKind": "profit",
      "kmTotal": 4100,
      "costPerKm": 165,
      "monthlyAverage": 360000,
      "comparison": {
        "available": true,
        "previousLabel": "septiembre",
        "expensesDelta": 160000,
        "incomesDelta": 50000,
        "resultDelta": -110000
      }
    },
    "vehicles": [
      {
        "vehicleId": "uuid", "name": "Suzuki Swift", "plate": "ABC123", "use": "personal",
        "expenses": 676414, "incomes": 150000, "result": 526414, "resultKind": "netCost",
        "km": 4100, "costPerKm": 165, "kmPerGallon": 38.2, "kmPerGallonSuspect": false
      }
    ],
    "categories": [
      { "code": "fuel", "label": "Combustible", "amount": 582506, "percent": 81 },
      { "code": "maintenance", "label": "Mantenimiento", "amount": 85000, "percent": 12 },
      { "code": "other", "label": "Otros", "amount": 54508, "percent": 8 }
    ],
    "monthly": []
  },
  "messages": [],
  "statusCode": 200
}
```

- `monthly` solo se llena con `period=year`: 12 elementos `{ month, fuel, maintenance, documents, other }`.
- `comparison` con `available = false` omite los deltas.
- `categories` incluye solo categorías con monto > 0; el porcentaje es entero y suma 100.
- `GET /vehicles/{id}/summary` usa el mismo motor y agrega `use`, `displayMode`, `kmPerGallon`, `kmPerGallonSuspect`, `result`, `resultKind`, `monthlyAverage`, `comparison`.
- **Nota de ejemplo:** con los datos de la captura (Honda 45.600 sin km; Swift 676.414 con 4.100 km), `costPerKm` = 165 y `expenses` = 722.014.

#### `GET /movements` (nuevo) — P0

Parámetros: `vehicleId?`, `from?`, `to?`, `type=all|expense|fuel|income` (default `all`; `expense` excluye combustible), `limit` (default 20), `cursor`. Respuesta: lista de `{ id, kind, date, title, conceptCode, categoryCode, amount, signedAmount, odometerKm, vehicleId, vehicleName, plate, hasAttachment }`, ordenada por fecha descendente, con `nextCursor`. La usan "Últimos movimientos" y la pestaña Historial.

#### Diseño de la pantalla

```text
Inicio
Control de tus vehículos y gastos
┌──────────────────────────────────────────────────────────────────┐
│ [ Todos mis vehículos ▾ ]      [ ‹ Octubre 2026 › ]    [Mes|Año]  │
└──────────────────────────────────────────────────────────────────┘
┌ Lo que viene ────────────────────────────────────────────────────┐
│ ● Cambio de aceite · Honda CB · EVK82F · faltan 2.135 km          │
│ ● SOAT · Suzuki Swift · ABC123 · vence 16 abr 2027 · en 178 días  │
│                                   Ver todos los pendientes →      │
└──────────────────────────────────────────────────────────────────┘
┌ Gastos ────────┐ ┌ Ingresos* ───┐ ┌ Ganancia* ─────┐ ┌ Costo por km ┐
│ $722.014       │ │ $150.000     │ │ −$572.014      │ │ $165         │
│ ↑ $160.000 más │ │ ↑ $50.000    │ │ Peor que sep.  │ │ 4.100 km     │
│ que septiembre │ │ más que sep. │ │ por $110.000   │ │ recorridos   │
│ Promedio: $X   │ │              │ │                │ │              │
└────────────────┘ └──────────────┘ └────────────────┘ └──────────────┘
   * según el modo (ver DB-02)
┌ Mis vehículos ───────────────────────────────────────────────────┐
│ Vehículo            Gastos    Ingresos*  Resultado*   Km    $/km │
│ Suzuki Swift·ABC123 $676.414  $150.000   $526.414    4.100  $165 │
│ Honda CB · XYZ45A   $45.600   —          —           0      —    │
└──────────────────────────────────────────────────────────────────┘
┌ En qué se va la plata ────────┐ ┌ Últimos movimientos ───────────┐
│ Combustible    81%  $582.506  │ │ −$125.520  Tanqueo · ABC123    │
│ Mantenimiento  12%   $85.000  │ │ −$123.250  Tanqueo · ABC123    │
│ Otros           8%   $54.508  │ │ +$150.000  Ingreso · ABC123    │
│ (Año: barras por mes arriba)  │ │                  Ver todos →   │
└───────────────────────────────┘ └────────────────────────────────┘
```

#### DB-01 Filtros — P1

- **Quitar:** Ámbito, Periodo, Año y Mes como controles separados.
- **Agregar:** selector de vehículo ("Todos mis vehículos" + cada vehículo "Nombre · PLACA"; en 1B también "Flota: {nombre}") y navegador de periodo ‹ mes año › con alternador Mes / Año. El selector y el periodo viven en la URL (`?vehicleId=&period=&year=&month=`). No se navega al futuro.
- **Aceptación:** dos controles visibles; recargar la página conserva el filtro.

#### DB-02 Modo por uso — P0

KPIs según `displayMode`:

| Modo | Tarjetas |
| --- | --- |
| `personal` | **Gastos**, **Costo por km** |
| `withIncome` | **Gastos**, **Ingresos**, **Costo neto**, **Costo por km** |
| `work` | **Gastos**, **Ingresos**, **Ganancia** (o **Pérdida**), **Costo por km** |

- **Quitar:** tarjetas "Consumo real" y "Km recorridos"; los km pasan a la tarjeta Costo por km como subtítulo ("4.100 km recorridos") y a la tabla "Mis vehículos".
- La tabla "Mis vehículos" oculta las columnas Ingresos y Resultado cuando el modo es `personal`.
- **Aceptación:** un usuario con solo vehículos personales y sin ingresos no ve las palabras "Ingresos", "Ganancia" ni "Utilidad".

#### DB-03 Comparación — P0

- **Quitar:** todo porcentaje "vs periodo anterior".
- **Agregar:** frase de comparación (6.6) en la tarjeta, solo si `comparison.available`; si no, no se muestra nada.
- **Aceptación:** un usuario cuyo primer movimiento es del mes actual no ve comparación; uno con historial completo ve "↑ $160.000 más que septiembre".

#### DB-04 Costo por km y consumo — P0

Implementar el cálculo de 6.6. El consumo (`kmPerGallon`) se muestra solo en detalle de vehículo y en la tabla "Mis vehículos" (columna opcional en móvil). Si `kmPerGallonSuspect`, se muestra el valor con la etiqueta "(revisar)" en ámbar.
**Aceptación:** con los datos de la captura el costo por km agregado es $165, no $176.

#### DB-05 Lo que viene — P0

- **Quitar:** el bloque "Vencimientos y obligaciones" del final.
- **Agregar:** bloque **"Lo que viene"** en primer lugar, con hasta 3 pendientes (`GET /pending-items/upcoming?limit=3`, filtrado por el vehículo seleccionado), ordenados por urgencia y luego por cercanía. Incluye pendientes por fecha y por km. Vacío: texto de 6.7 con botón "Agregar pendiente". Enlace "Ver todos los pendientes" → `/pendientes`.
- **Aceptación:** los pendientes se ven sin hacer scroll en 1366 × 768.

#### DB-06 Categorías — P1

- **Quitar:** la barra única "Gastos por categoría" en vista Mes y el bloque "Ingresos vs gastos".
- **Cambiar:** "Participación por categoría" pasa a llamarse **"En qué se va la plata"**: lista con color, nombre, porcentaje y valor por categoría (Combustible, Mantenimiento, Documentos e impuestos, Otros).
- **Agregar:** en vista **Año**, sobre la lista, un gráfico de 12 barras apiladas por mes y categoría (`monthly`).

#### DB-07 Últimos movimientos — P1

- **Quitar:** las dos listas separadas.
- **Agregar:** una lista **"Últimos movimientos"** con `GET /movements?limit=7` (gastos, tanqueos e ingresos), con signo según 6.4 y enlace "Ver todos" → Historial del vehículo, o a `/vehicles` si el alcance es "Todos".

#### DB-08 Mis vehículos — P1

Tabla con columnas **Vehículo** (nombre + placa), **Gastos**, **Ingresos**, **Resultado**, **Km**, **$/km**. Ordenada por Gastos descendente; las columnas son ordenables. Cada fila es un enlace al detalle. En pantallas angostas y en móvil, cada fila es una tarjeta. Resultado: Ganancia/Pérdida para `work`, "Costo neto" para `personal` con ingresos, "—" para `personal` sin ingresos.

#### DB-09 Estados vacíos — P1

Aplicar los textos de 6.7 a cada bloque del dashboard y del detalle.

#### DB-10 Promedio mensual — P1

Mostrar en la tarjeta Gastos: "Promedio mensual: $X" (6.6). Si es `null`, mostrar el texto de 6.7 en tamaño secundario.

### 8.3 Detalle de vehículo

#### Diseño de la pantalla

```text
Mis vehículos / Honda CB
┌──────────────────────────────────────────────────────────────────┐
│ [foto] Honda CB [Activo]  EVK82F                                  │
│        2020 · Gasolina · Personal                                 │
│        45.865 km [Actualizar kilometraje]      [ Editar ] [ ⋯ ]   │
└──────────────────────────────────────────────────────────────────┘
 [ + Registrar gasto ]  [ + Registrar tanqueo ]  [ + Registrar ingreso ]
 Resumen | Historial | Pendientes | Ficha
 [ ‹ Octubre 2026 › ]
┌ Gasto ─────┐ ┌ Ingreso* ──┐ ┌ Costo neto* ┐ ┌ Costo por km ┐ ┌ Km por galón ┐
┌ Pendientes ──────────────────────────┐ ┌ Últimos movimientos ───────────────┐
│ ● Aceite · faltan 2.135 km  [ Hecho ]│ │ −$1.180.000  Mantenimiento          │
│ + Agregar pendiente                  │ │ −$40.965     Tanqueo                │
└──────────────────────────────────────┘ │ +$28.000     Ingreso                │
                                         │                 Ver historial →     │
                                         └─────────────────────────────────────┘
```

#### VD-01 Un solo bloque de pendientes — P0

**Quitar** "Documentos y vencimientos" y "Próximo aviso". **Agregar** el bloque "Pendientes" (hasta 3 del vehículo, botón Hecho, "Agregar pendiente", enlace "Ver todos" a la pestaña Pendientes).

#### VD-02 Pestañas — P1

**Quitar** las pestañas Gastos, Combustible, Ingresos. Pestañas finales: **Resumen**, **Historial**, **Pendientes**, **Ficha**.

- **Historial:** chips Todos / Gastos / Combustible / Ingresos (Gastos excluye combustible) sobre `GET /movements`, con "Cargar más". Tocar una fila abre el formulario correspondiente precargado, con botón "Eliminar" dentro (confirmación: "¿Eliminar este movimiento?").
- **Pendientes:** lista y formulario de UX-05 para este vehículo.
- **Ficha:** secciones **Datos del vehículo**, **Uso**, **Datos legales**, **Fotos y documentos** (adjuntos), **Estado reglamentario** (F1-06) y, en 1B, **Seguros y pólizas**, **Eventos importantes** y **Ficha para compradores**.

#### VD-03 KPIs según uso — P0

Tarjetas del Resumen según `displayMode` del vehículo (misma tabla de DB-02, más **Km por galón**). Un vehículo personal nunca muestra "Utilidad" ni "Ganancia". El Resumen incluye el navegador de periodo ‹ mes ›.
**Aceptación:** la moto personal de la captura (gasto $1.220.965, ingreso $28.000) muestra **Costo neto $1.192.965**, no "Utilidad neta −$1.192.965".

#### VD-04 Subtítulos — P2

**Quitar** "Gastos del mes en curso" e "Ingresos del mes en curso". Subtítulo: frase de comparación (6.6) o nada.

#### VD-05 Actualizar kilometraje — P1

- **Agregar:** botón "Actualizar kilometraje" junto al kilometraje del encabezado, con diálogo de un campo ("¿Cuántos km tiene hoy?").
- **Contrato:** `PATCH /vehicles/{id}/odometer` `{ "odometerKm": 46100, "date": "2026-10-20" }`. Valida no regresión (422), actualiza `vehicles.odometer_km`, escribe una fila en `vehicle_field_changes` e invalida la caché del vehículo.
- **Aceptación:** tras actualizar, los pendientes por km recalculan "faltan N km".

#### VD-06 Ingreso en el historial — P1

El título de un ingreso es su descripción; nunca el periodo.

#### VD-07 Quitar vehículo — P1

- **Quitar:** el botón rojo "Eliminar".
- **Agregar:** menú "⋯" con **Quitar vehículo**. Diálogo con motivo obligatorio (*Lo vendí*, *Ya no lo tengo*, *Lo creé por error*) y botón "Quitar vehículo". Contrato: `DELETE /vehicles/{id}?reason=sold|no_longer|mistake`; guarda `vehicles.removal_reason` y mantiene soft delete + `status = inactive`. Mensaje: "Listo. El vehículo se quitó de tu lista."

### 8.4 Lista de vehículos

#### VL-01 Tarjeta de vehículo — P1

Cada tarjeta muestra foto, nombre, placa, año, kilometraje, y según uso: `personal` → **Gasto del mes**; `work` → **Gasto del mes** y **Ganancia del mes**. Debajo, un chip con el pendiente más urgente ("Aceite · faltan 2.135 km", color según urgencia). `GET /vehicles` incluye por vehículo `use`, `monthSummary` (`expenses`, `incomes`, `result`, `resultKind`) y `nextPending`. Botón "Agregar vehículo" visible.

---

## 9. Fase 1B — Datos con intención y acceso

Empieza al pasar el Gate 1A. **El bloque A (contrato) se cierra antes de `mobile-ui` 01.** Todas las rutas nuevas respetan `IVehicleAccessService` (B-01).

### Bloque A — Contrato

#### B-01 Roles y miembros — P0

- **Tabla `core.vehicle_members`:** `id`, `vehicle_id`, `user_id` (null hasta aceptar), `role` (`owner`, `admin`, `collaborator`, `viewer`), `status` (`pending`, `active`, `revoked`), `invite_token_hash`, `invite_expires_at`, `invited_by_user_id`, `accepted_at`, `revoked_at`. `vehicle_ownerships` sigue indicando el propietario legal; el propietario también tiene una fila `owner` activa. Un vehículo tiene exactamente un `owner`.
- **Matriz de permisos:**

| Acción | owner | admin | collaborator | viewer |
| --- | --- | --- | --- | --- |
| Ver todo | Sí | Sí | Sí | Sí |
| Registrar movimientos | Sí | Sí | Sí | No |
| Editar o eliminar movimientos propios | Sí | Sí | Sí | No |
| Editar o eliminar movimientos de otros | Sí | Sí | No | No |
| Crear y completar pendientes | Sí | Sí | Sí | No |
| Editar o eliminar pendientes | Sí | Sí | No | No |
| Editar ficha y uso | Sí | Sí | No | No |
| Invitar y revocar | Sí (cualquier rol) | Sí (collaborator y viewer) | No | No |
| Quitar vehículo, transferir, hoja pública | Sí | No | No | No |

- **Autoría:** agregar `created_by_user_id` a `expenses`, `incomes`, `fuel_logs`, `pending_items`, `maintenance_records`; rellenar los existentes con el propietario del vehículo.
- **Contrato:** `POST /vehicles/{id}/members/invitations` `{ "role": "admin" }` → `{ "inviteUrl", "expiresAt" }` (un solo uso, 7 días); `POST /invitations/{token}/accept`; `GET /vehicles/{id}/members`; `PUT /vehicles/{id}/members/{memberId}` `{ "role" }`; `DELETE /vehicles/{id}/members/{memberId}`.
- **Interfaz:** en Ficha → "Personas con acceso": lista con rol, botón "Invitar" (elige rol, genera enlace, botones "Copiar enlace" y "Compartir por WhatsApp") y "Quitar acceso". `GET /vehicles` devuelve todos los vehículos accesibles con `myRole`; la tarjeta muestra la insignia "Administras" / "Colaboras" / "Solo consulta" cuando no es propietario.
- **Aceptación:** un administrador invitado registra un gasto en un vehículo ajeno; un lector recibe 403 al intentarlo.

#### B-02 Flotas — P1

- **Tablas:** `core.fleets` (`id`, `owner_user_id`, `name`) y `core.fleet_vehicles` (`fleet_id`, `vehicle_id`).
- **Contrato:** `GET/POST /fleets`, `PUT/DELETE /fleets/{id}`, `PUT /fleets/{id}/vehicles` (lista de `vehicleId`). `GET /dashboard` acepta `fleetId`.
- **Interfaz:** en "Mis vehículos", botón "Agrupar en flota" (nombre + selección múltiple). El selector del dashboard incluye "Flota: {nombre}".

#### B-03 Proveedores normalizados y calificación privada — P0

- **Tabla `core.providers`:** `id`, `type` (`workshop`, `fuel_station`, `car_wash`, `tow`, `insurer`, `tramitador`, `parts_store`, `other`), `name`, `normalized_name` (minúsculas, sin tildes, sin espacios repetidos), `city_id`, `status` (`active`, `merged`), `merged_into_id`, `created_by_user_id`. Única por (`type`, `normalized_name`, `city_id`).
- **Vínculos:** `expenses.provider_id`, `fuel_logs.station_provider_id`, `insurance_policies.insurer_provider_id`, todos nulos permitidos. `provider_name` se conserva para datos antiguos.
- **Migración:** crear proveedores desde los `provider_name` distintos (normalizados, ciudad del usuario); tipo `workshop` si el gasto es de mantenimiento, `other` en el resto. Eliminar las tablas `reminders_legacy` y `recurring_costs_legacy`.
- **Contrato:** `GET /providers?type=&q=&cityId=` (hasta 8 sugerencias); `POST /providers` (si existe uno con el mismo nombre normalizado, lo devuelve). Los gastos y tanqueos aceptan `providerId` o `providerName` (el servidor busca o crea).
- **Calificación privada:** `expenses.rating smallint null` (1–5) y `expenses.rating_note varchar(200) null`. Tras guardar un gasto de mantenimiento con proveedor se muestra "¿Cómo te fue con {proveedor}?" con 5 estrellas (opcional, "Ahora no"). Solo la ve su autor.
- **Interfaz:** el campo "Proveedor" es un autocompletado ("Taller o proveedor") que sugiere existentes y permite escribir uno nuevo.
- **Aceptación:** escribir "taller perez" y "Taller Pérez" en la misma ciudad crea un solo proveedor.

#### B-04 Combustible estructurado — P0

- **Columnas en `fuel_logs`:** `station_provider_id`, `fuel_type` (`regular`, `extra`, `diesel`, `gnv`, `electric`; default según el vehículo), `price_per_gallon numeric(12,2)` (total ÷ galones, calculado al guardar).
- **Interfaz:** en el tanqueo, "Estación" pasa a ser un autocompletado de proveedores `fuel_station` y aparece "Tipo de combustible" dentro de "Agregar detalles".
- **Migración:** calcular `price_per_gallon` para tanqueos existentes.

### Bloque B — Valor para el usuario

#### B-05 Pólizas — P1

- **Tabla `core.insurance_policies`:** `id`, `vehicle_id`, `insurer_provider_id`, `policy_type` (`soat`, `all_risk`, `civil_liability`, `life`, `other`), `policy_number`, `coverage_notes`, `premium_total`, `payment_mode` (`single`, `installments`), `installments_count`, `installment_amount`, `starts_on`, `ends_on`, `status`.
- **Contrato:** `GET/POST /vehicles/{id}/policies`, `PUT/DELETE /policies/{id}`.
- **Comportamiento:** al crear una póliza se crea el pendiente (`insurance` o `soat`) con `due_date = ends_on` y repetición 12 meses. La póliza muestra "Pagado $X de $Y" sumando gastos vinculados (`expenses.policy_id`, nullable).
- **Interfaz:** Ficha → "Seguros y pólizas".

#### B-06 Eventos de historia — P1

- **Tabla `core.vehicle_events`:** `id`, `vehicle_id`, `type` (`accident`, `inspection`, `modification`, `major_repair`, `ownership_change`, `other`), `event_date`, `title`, `description`, `odometer_km`, `expense_id` (null). Los adjuntos usan `attachments` con entidad `vehicle_event`.
- **Interfaz:** Ficha → "Eventos importantes" con "Agregar evento".

#### B-07 Ingresos que se repiten — P1

- **Tabla `core.income_schedules`:** `id`, `vehicle_id`, `amount`, `description`, `frequency` (`daily`, `weekly`, `monthly`), `include_sundays` (bool, default true), `starts_on`, `ends_on` (null), `last_generated_on`, `status` (`active`, `stopped`). `incomes.schedule_id` (null) con índice único (`schedule_id`, `income_date`).
- **Job diario** a las 02:00 (America/Bogota): genera los ingresos pendientes hasta hoy; idempotente.
- **Interfaz:** en el formulario de ingreso, interruptor **"Se repite"** con opciones **Cada día / Cada semana / Cada mes** y **"Hasta"** (opcional). En el detalle, bloque "Ingresos que se repiten" con "Detener".
- **Aceptación:** una cuota diaria de $28.000 iniciada hace 5 días genera 5 ingresos; el job no duplica.

#### B-08 Costo anual y reserva mensual — P0

- **Contrato:** `GET /vehicles/{id}/annual-cost` → `{ "annualEstimate", "monthlyReserve", "breakdown": [{ "code", "label", "annual", "source" }] }`, con `source` = `history`, `pending`, `policy` o `reference`.
- **Cálculo por componente:**

| Componente | Fuente |
| --- | --- |
| Combustible | Promedio mensual de los últimos 3 meses completos × 12 |
| Mantenimiento | Total de los últimos 12 meses ÷ meses con historia (mínimo 3) × 12 |
| SOAT, Tecnomecánica, Impuesto vehicular, Seguro | `estimated_amount` del pendiente × (12 ÷ `repeat_every_months`); si no hay, último gasto de ese concepto; si no, regla de referencia (F1-01); si no, se omite |

  `monthlyReserve` = `annualEstimate` ÷ 12, redondeado a miles. Sin depreciación. Un componente sin datos se omite y aparece como "Sin datos".
- **Interfaz:** tarjeta "Lo que debes reservar al mes: $X" en el Resumen del vehículo, con "Ver detalle" (desglose) y la nota "Estimado con tus propios registros". En el dashboard, una tarjeta compacta con la suma de los vehículos del alcance.
- **Aceptación:** un vehículo con 3 meses de tanqueos y SOAT pendiente con valor estimado muestra reserva mensual con desglose.

#### B-09 Plan de mantenimiento — P1

- **Tablas:** `core.maintenance_plans` (`id`, `vehicle_class_id`, `model_id` null, `source`, `version`) y `core.maintenance_plan_items` (`plan_id`, `concept_code`, `label`, `interval_km`, `interval_months`, `notes`). Se carga por API con clave (igual que F1-01).
- **Semilla por clase (valores de referencia):**

| Clase | Ítem | Cada |
| --- | --- | --- |
| Carro, camioneta, taxi | Cambio de aceite | 5.000 km o 6 meses |
| Carro, camioneta, taxi | Revisión de frenos | 20.000 km o 12 meses |
| Carro, camioneta, taxi | Alineación y balanceo | 10.000 km |
| Moto | Cambio de aceite | 3.000 km o 6 meses |
| Moto | Kit de arrastre (cadena) | 10.000 km |
| Moto | Revisión de frenos | 10.000 km o 12 meses |
| Camión, bus | Cambio de aceite | 10.000 km o 6 meses |

  Un plan con `model_id` reemplaza al de la clase para ese modelo.
- **Comportamiento:** en la pestaña Pendientes, sección **"Sugeridos para tu vehículo"** con los ítems del plan que no tengan pendiente. Botón "Agregar" con la pregunta "¿A qué km fue el último? (si no lo sabes, déjalo vacío)": `due_odometer_km = último + interval_km` (o km actual + intervalo si se deja vacío), `repeat_every_km = interval_km`. Nota: "Intervalos de referencia. Revisa el manual de tu vehículo."

#### B-10 Salud del vehículo — P1

- **Agregar:** `expenses.is_corrective boolean not null default false`. En el gasto de Mantenimiento o reparación, dentro de "Agregar detalles": "¿Fue por una falla o daño?" (default No).
- **Cálculo** (solo con ≥ 6 meses de historia):
  - `attention` si el costo de mantenimiento por km de los últimos 3 meses supera 1,5 veces el de los 9 meses anteriores, o si el gasto correctivo es ≥ 50% del gasto de mantenimiento de los últimos 6 meses.
  - `high` si supera 2 veces.
  - `ok` en los demás casos.
- **Contrato:** `GET /vehicles/{id}/summary` agrega `health: { level, correctiveShare, maintenanceCostPerKmTrend }`.
- **Interfaz:** en el Resumen, tarjeta solo si el nivel no es `ok`: "Este vehículo te está costando más en taller que antes." Con el desglose y sin recomendación de vender.

#### B-11 Importación de histórico — P1

- `POST /vehicles/{id}/imports` (CSV o XLSX, máx. 500 filas, 2 MB) → vista previa por fila con errores; `POST /imports/{id}/confirm` crea los movimientos.
- Plantilla descargable con columnas: `fecha`, `tipo` (gasto, tanqueo, ingreso), `concepto`, `valor`, `km`, `galones`, `descripcion`, `proveedor`.
- **Interfaz:** botón "Importar historial" en Ficha → muestra vista previa con filas válidas e inválidas y "Importar N movimientos".

#### B-12 Ficha para compradores — P1

Columnas opcionales en `vehicles`: `transmission` (`manual`, `automatic`), `engine_cc`, `previous_owners_count`, `registration_city_id`, `has_gnv`. Interfaz: sección "Ficha para compradores" en la pestaña Ficha. Ninguna es obligatoria.

---

## 10. Móvil (F1-08)

- **Alcance:** la misma funcionalidad de la web después de 1A y del contrato 1B, sobre Expo y Clerk. Los specs `mobile-ui` 01–10 se ajustan a este documento.
- **Navegación:** pestañas inferiores **Inicio**, **Vehículos**, **Pendientes**. Botón flotante **"+ Registrar"** en Inicio y en el detalle que abre una hoja inferior con tres opciones grandes: **Gasto**, **Tanqueo**, **Ingreso**.
- **Formularios:** los mismos campos, obligatorios y valores por defecto de UX-07; botón principal fijo en la parte inferior (una mano).
- **Cámara:** adjuntar foto de factura o recibo desde la cámara.
- **Sin conexión:** los movimientos (gasto, tanqueo, ingreso) se guardan en cola local y se envían al recuperar la conexión. Los `POST` de movimientos aceptan la cabecera `Idempotency-Key` (el servidor descarta duplicados durante 24 h).
- **Candado de perfil:** `profileComplete` idéntico a la web.
- **Aceptación:** registrar un tanqueo toma menos de 15 segundos; un tanqueo creado sin conexión aparece una sola vez al reconectar.

---

## 11. Fase 2 — Decidir y mostrar

Se implementan los specs `f2-01` a `f2-07` existentes **con las siguientes reglas, que prevalecen**.

| ID | Capacidad | Reglas |
| --- | --- | --- |
| F2-01 | **Hoja de vida pública** (f2-04) | URL `/h/{slug}` con slug aleatorio de 12 caracteres, creada solo por el propietario. Por defecto: placa oculta (se muestran las 3 últimas letras/dígitos), montos individuales ocultos, proveedores ocultos; se muestran ficha, eventos, mantenimientos (concepto, fecha, km), totales anuales por categoría, vencimientos vigentes de SOAT y tecnomecánica, y el **nivel de respaldo**. Interruptores para mostrar placa, montos y proveedores. Revocar → la URL responde 410. Código QR descargable. Contador de visitas. Solo se muestran adjuntos marcados "visible en la hoja de vida" (`attachments.is_public`, default false). |
| F2-02 | **Niveles de respaldo** | Calculados al leer: **Autodeclarado** (sin adjunto), **Con soporte** (≥ 1 adjunto de factura o foto), y en Fase 3 **Verificado por taller** y **Verificado por documento**. La hoja pública muestra el porcentaje de movimientos por nivel. En el formulario de gasto, bajo "Agregar detalles", el texto: "Con factura, tu historial vale más al vender." |
| F2-03 | **Comparador** (f2-02) | Muestra p25, mediana y p75 por categoría y mes. Muestra mínima: **30 vehículos distintos** del mismo modelo con año ±2, cada uno con ≥ 3 meses de datos y cuyo usuario tenga `consent_aggregate_at`. Se desbloquea solo para usuarios con `consent_aggregate_at` y ≥ 1 vehículo con ≥ 3 meses de datos. Si no hay muestra: "Aún no hay suficientes vehículos como el tuyo. Cuando los haya, verás aquí el comparativo." |
| F2-04 | **Simulador de cambio** (f2-03) | Delta mensual y anual entre el vehículo actual y otro modelo/versión del catálogo, usando los km mensuales del usuario y los benchmarks de F2-03; si no hay benchmarks, usa solo datos de referencia y lo indica con la etiqueta "Referencia". |
| F2-05 | **Transferencia** (f2-05) | El propietario genera un código de 7 días; el nuevo dueño lo acepta; el historial permanece en el vehículo; el dueño anterior pierde todo acceso y todas las membresías se revocan. Las calificaciones privadas y las notas no se transfieren (quedan ocultas). |
| F2-06 | **Proyección de combustible** (f2-01) | Con km promedio mensual, km por galón del vehículo y precio de referencia del galón (F1-01); si falta alguno, no se muestra. |
| F2-07 | **Exportación** (f2-06) | CSV, Excel y PDF del dataset del periodo y vehículo seleccionado. |
| F2-08 | **Ingesta de reglas** (f2-07 servicios) | Jobs que proponen reglas como borrador; la aprobación sigue siendo humana con la clave de F1-01. |
| F2-09 | **MFA** | Se activa en Clerk (TOTP y SMS) y se expone en la web; sin backend propio. |
| F2-10 | **Notificaciones push** (móvil) | Expo Push. Un job diario a las 08:00 (America/Bogota) avisa de pendientes: al pasar a `due_soon`, 3 días antes del vencimiento y el día del vencimiento (para km, al cruzar el umbral). Interruptor por usuario en la configuración. |
| F2-11 | **Esquema `insights`** | Agregados anónimos (percentiles por modelo y categoría) recalculados cada noche, solo con usuarios con consentimiento. |

Orden: servicios primero, luego interfaz. MFA solo Clerk.

---

## 12. Fase 3 — Confianza y red de datos

| ID | Capacidad | Reglas |
| --- | --- | --- |
| F3-01 | **Verificación de identidad y de vehículo** | Puerto `IIdentityVerificationProvider` (adaptador reemplazable). Estados: `unverified` → `pending` → `verified` o `rejected`. Identidad: cédula (frente y reverso) y selfie. Vehículo: tarjeta de propiedad con OCR; la placa debe coincidir con la del vehículo y el nombre del propietario con la identidad verificada (similitud ≥ 90%). Resultado en `vehicles.verification_status`. |
| F3-02 | **Verificado por taller** | Un proveedor tipo `workshop` puede tener cuentas de taller. El propietario muestra en la app un código de 6 dígitos (válido 10 minutos); el taller ingresa placa y código y registra el servicio con `evidence_level = workshop` y `created_by_provider_id`. El propietario puede marcarlo "No fue así" durante 7 días y vuelve a autodeclarado. |
| F3-03 | **Insignias** | Calculadas cada noche. **Verificado:** vehículo e identidad verificados. **Historial completo:** ≥ 12 meses de historia y ≥ 80% de movimientos con soporte o taller. **Mantenimiento al día:** sin pendientes de mantenimiento vencidos. Se muestran en la hoja de vida pública. |
| F3-04 | **Directorio con reseñas públicas** | Una reseña pública exige ≥ 1 gasto del autor con ese proveedor. Contenido: estrellas 1–5 y comentario ≤ 500 caracteres. Se publica solo si el autor activa "Publicar mi calificación" (default apagado). Reportes: con 3 reportes se oculta hasta revisión. El proveedor verificado puede responder una vez. El directorio muestra precio mediano por servicio y ciudad solo con ≥ 5 datos y la leyenda "Basado en N servicios". |
| F3-05 | **Precios de combustible** | Precio mediano por estación y ciudad de los últimos 30 días con ≥ 3 tanqueos, más precio de referencia oficial (F2-08). Pantalla de estación con historial de precio. |
| F3-06 | **Buscador y bot** | `POST /assistant/query` consulta solo datos agregados con muestra mínima y nunca datos personales. Respuestas con la fuente y el tamaño de la muestra. |
| F3-07 | **Repuestos** | Catálogo `parts` con precios de referencia, cargado por API con clave. |
| F3-08 | **OCR de facturas** | Lectura de facturas y recibos para prellenar un gasto o tanqueo; el usuario siempre confirma antes de guardar. |

---

## 13. Fase 4 — Transacción y servicios

**Requisito previo (negocio):** concepto jurídico escrito sobre intermediación y tramitación (D-17). Sin él no se desarrollan F4-02 a F4-04.

| ID | Capacidad | Reglas |
| --- | --- | --- |
| F4-01 | **Publicar para la venta** | Solo el propietario, con vehículo e identidad verificados (F3-01). Campos: precio, ciudad, descripción. La ficha pública usa la hoja de vida. Todo contacto ocurre dentro de CarLedger. |
| F4-02 | **Ofertas y mensajes** | Un comprador autenticado envía una oferta (valor + mensaje). Hilo de mensajes dentro de la plataforma, con contraofertas. Al aceptar, se crea un `deal`. Tablas: `listings`, `offers`, `messages`, `deals`. |
| F4-03 | **Cierre acompañado** | Estados del `deal`: `offer_accepted` → `documents_collection` → `tramitador_assigned` → `paperwork_in_progress` → `payment_secured` → `transferred` → `closed`, o `cancelled`. El pago pasa por un aliado de pagos (D-15); CarLedger no custodia dinero. |
| F4-04 | **Tramitadores** | `service_orders` con tipo (traspaso, SOAT, tecnomecánica, impuestos, certificado de tradición, levantamiento de prenda) y estados `requested` → `quoted` → `accepted` → `in_progress` → `completed`. Modalidad **virtual** o **a domicilio** (con dirección de recogida de documentos). Los tramitadores son proveedores tipo `tramitador`; los propios de CarLedger usan la misma estructura. |
| F4-05 | **Flotas avanzadas** | `drivers` (nombre, teléfono), asignaciones conductor-vehículo con fechas, cuota diaria y liquidaciones (`settlements`). |
| F4-06 | **Aliados y comisiones** | `referrals` (proveedor, usuario, orden, comisión). |
| F4-07 | **Suscripciones** | Según D-16: gratis hasta 3 vehículos activos; desde el cuarto, suscripción por vehículo. Pasarela de pagos detrás de un puerto. |

---

## 14. Modelo de datos consolidado

| Cambio | Fase | ID |
| --- | --- | --- |
| `expense_categories` → `fuel`, `maintenance`, `documents`, `other`; migrar gastos | 1A | UX-02 |
| `expenses.concept_code` | 1A | UX-02 |
| `incomes.activity_id` nullable; periodo opcional y oculto | 1A | UX-03, UX-04 |
| `pending_items` (reemplaza `reminders` y `recurring_costs`, que pasan a `*_legacy`) | 1A | UX-05 |
| `vehicles.custom_make`, `custom_model`; `make_id` y `model_id` nullable | 1A | UX-08 |
| `vehicles.profile_card_dismissed_at`, `removal_reason` | 1A | UX-08, VD-07 |
| `vehicle_field_changes` registra `odometer_km` | 1A | VD-05 |
| `users.consent_version`, `consent_aggregate_at` | 1 | F1-07 |
| Índice único `users.clerk_user_id` | 1 | F1-04 |
| `vehicle_members`; `created_by_user_id` en movimientos y pendientes | 1B | B-01 |
| `fleets`, `fleet_vehicles` | 1B | B-02 |
| `providers`; `expenses.provider_id`; `expenses.rating`, `rating_note` | 1B | B-03 |
| `fuel_logs.station_provider_id`, `fuel_type`, `price_per_gallon` | 1B | B-04 |
| `insurance_policies`; `expenses.policy_id` | 1B | B-05 |
| `vehicle_events` | 1B | B-06 |
| `income_schedules`; `incomes.schedule_id` | 1B | B-07 |
| `maintenance_plans`, `maintenance_plan_items`; `pending_items.plan_item_id` | 1B | B-09 |
| `expenses.is_corrective` | 1B | B-10 |
| `vehicles.transmission`, `engine_cc`, `previous_owners_count`, `registration_city_id`, `has_gnv` | 1B | B-12 |
| Importaciones (`imports`, `import_rows`) | 1B | B-11 |
| `public_profiles`; `attachments.is_public` | 2 | F2-01 |
| Esquema `insights` | 2 | F2-11 |
| Verificación, `created_by_provider_id`, `evidence_level` persistido, insignias, `provider_reviews`, `parts` | 3 | F3-xx |
| `listings`, `offers`, `messages`, `deals`, `service_orders`, `drivers`, `settlements`, `referrals`, suscripciones | 4 | F4-xx |

Orden de migraciones: (1) 1A en el orden de la tabla; (2) 1B bloque A (B-01, B-03, B-04); (3) resto de 1B; cada migración con script de reversa y prueba de que los totales por vehículo no cambian.

---

## 15. Orden de implementación y gates

| Paso | Trabajo | Depende de |
| --- | --- | --- |
| 1 | UX-10 (formato y localización) y UX-09 (glosario) | — |
| 2 | UX-01, UX-02 (combustible y categorías, con migración) | — |
| 3 | UX-03, UX-04 (ingreso) | — |
| 4 | UX-05, UX-06, VD-01, NAV-01 (Pendientes y cierre de ciclo) | Paso 2 |
| 5 | `GET /dashboard`, `GET /movements`, cambios en `summary`, VD-05 (backend); DB-03, DB-04 | Pasos 2–4 |
| 6 | DB-01, DB-02, DB-05 a DB-10, VD-02, VD-03, VD-04, VD-06, VD-07, VL-01 | Paso 5 |
| 7 | UX-07, UX-08, UX-11, UX-12, UX-13 | Pasos 2–4 |
| **Gate 1A** | Criterios de 16.1 cumplidos | Pasos 1–7 |
| 8 | B-01, B-03, B-04 (contrato) y documentación en `api.md` y `modelo-de-datos.md` | Gate 1A |
| **Gate 1B-contrato** | Contrato publicado y probado | Paso 8 |
| 9 | F1-08 móvil (specs 01–10 ajustados) | Gate 1B-contrato |
| 10 | B-02, B-05 a B-12 (en paralelo al móvil) | Gate 1B-contrato |
| **Gate Fase 1** | F1-01 a F1-07 completos y móvil con tanqueo en < 15 s | Pasos 8–9 y F1-xx |
| 11 | Fase 2 (F2-01 a F2-11) | Gate Fase 1 y Paso 10 |
| 12 | Fase 3 | Fase 2 |
| 13 | Fase 4 | Fase 3 y requisito jurídico (D-17) |

**F1-01 a F1-07** se ejecutan en paralelo a los pasos 1–8 y deben terminar antes del Gate Fase 1. Actualizar `estado-actual.md`, `context/` y el DDS al cerrar cada gate.

---

## 16. Criterios de aceptación

### 16.1 Gate 1A

| # | Prueba | Resultado esperado |
| --- | --- | --- |
| AT-01 | Un usuario nuevo crea un vehículo (UX-08) | ≤ 5 campos, ≤ 60 s, queda guardado sin foto ni legales |
| AT-02 | Registrar un tanqueo (UX-07) | 2 campos escritos; se crea un gasto `fuel` |
| AT-03 | `POST /expenses` con combustible | 422 con el mensaje de UX-01 |
| AT-04 | Ingreso en una moto personal (UX-03) | Se guarda sin elegir actividad |
| AT-05 | Moto personal con gasto $1.220.965 e ingreso $28.000 (VD-03) | Muestra **Costo neto $1.192.965**; no aparece "Utilidad" |
| AT-06 | Datos de la captura: Honda 45.600 sin km; Swift 676.414 con 4.100 km | `expenses` 722.014; `costPerKm` 165 |
| AT-07 | Usuario cuyo primer movimiento es del mes actual (DB-03) | Sin frase de comparación |
| AT-08 | Usuario con historial completo | "↑ $X más que {mes anterior}"; sin porcentajes |
| AT-09 | Completar "Cambio de aceite" cada 5.000 km con 48.010 km (UX-06) | Crea el gasto y un pendiente a 53.010 km |
| AT-10 | Guardar un gasto con concepto `oil_change` con un pendiente abierto igual | Aparece "¿Es el pendiente «Cambio de aceite»?" |
| AT-11 | Pendientes por urgencia (UX-05) | Verde / ámbar / rojo según 8.1 |
| AT-12 | Ninguna pantalla muestra valores internos crudos (UX-10) | La prueba automática pasa; no existe "daily" |
| AT-13 | Quitar vehículo (VD-07) | Exige motivo y confirmación; soft delete + `inactive` |
| AT-14 | Migración de categorías (UX-02) | Suma de gastos por vehículo idéntica antes y después |
| AT-15 | Actualizar kilometraje (VD-05) | Valida no regresión; los pendientes por km recalculan |
| AT-16 | Tanqueo de carro con 500 km/gal (UX-11) | Aviso suave; se puede guardar; el valor aparece con "(revisar)" |
| AT-17 | Dashboard con solo vehículos personales y sin ingresos | No aparecen "Ingresos", "Ganancia" ni "Utilidad" |
| AT-18 | Dashboard (DB-05) | "Lo que viene" visible sin scroll en 1366 × 768 |
| AT-19 | Prueba con 5 personas de 50 años o más, sin ayuda | ≥ 4 de 5 crean un vehículo, un tanqueo y un pendiente, y encuentran qué les toca |
| AT-20 | Auditoría de accesibilidad (UX-12) | Sin errores de contraste ni de tamaño |

### 16.2 Gate 1B-contrato

| # | Prueba | Resultado esperado |
| --- | --- | --- |
| AT-21 | Administrador invitado registra un gasto en un vehículo ajeno | Permitido |
| AT-22 | Lector intenta registrar un gasto | 403 |
| AT-23 | "taller perez" y "Taller Pérez" en la misma ciudad | Un solo proveedor |
| AT-24 | Tanqueo con estación | Guarda `station_provider_id` y `price_per_gallon` |

### 16.3 Gate Fase 1

| # | Prueba | Resultado esperado |
| --- | --- | --- |
| AT-25 | Regla aprobada con `X-Api-Key` | Aparece en `GET /reference/rules`; sin clave, 401 |
| AT-26 | Segunda lectura del dashboard | Sale de Redis; una escritura invalida la clave |
| AT-27 | Eventos de Clerk | `user.created`, `updated` y `deleted` reflejados; reintento idempotente |
| AT-28 | Dos altas simultáneas del mismo `sub` | Un solo usuario |
| AT-29 | Móvil: tanqueo sin conexión | Se envía una sola vez al reconectar; tarda < 15 s en registrarse |

### 16.4 Lista de verificación por entrega

- [ ] ¿Cada campo obligatorio es realmente necesario (máx. 3)?
- [ ] ¿Cada concepto aparece en un solo lugar y con el nombre del glosario?
- [ ] ¿Se muestra solo lo que aplica al uso del vehículo?
- [ ] ¿No hay valores internos, importes mal formateados ni porcentajes sobre bases negativas?
- [ ] ¿Los vacíos usan los textos de 6.7?
- [ ] ¿Las acciones destructivas están en un menú con confirmación?
- [ ] ¿El nombre del vehículo va con su placa?
- [ ] ¿Texto ≥ 16 px, contraste ≥ 4,5:1 y urgencia no solo por color?
- [ ] ¿La migración conserva los totales por vehículo y tiene reversa?

---

## 17. Reglas de negocio y privacidad

| Tema | Regla |
| --- | --- |
| Consentimientos | C1 tratamiento de datos (obligatorio, F1-07). C2 datos anónimos para comparativos (opcional, `consent_aggregate_at`). C3 hoja de vida pública (por vehículo, al activarla). Se guardan con fecha y versión. |
| Datos siempre privados | Notas, calificaciones privadas y adjuntos (salvo los marcados "visible en la hoja de vida"). |
| Agregados | Siempre anónimos y con muestra mínima (30 vehículos en comparador; 5 datos en precios por servicio; 3 tanqueos en precios por estación). |
| Hoja de vida pública | Opt-in, revocable, con campos ocultables y valores por defecto de F2-01. |
| Reseñas públicas | Solo Fase 3, con las reglas de F3-04. |
| Intermediación y tramitación | Solo Fase 4 y solo con concepto jurídico escrito (D-17). |
| Retención | Al eliminar la cuenta: soft delete inmediato y anonimización de datos personales a los 30 días (F1-03). |
| Dinero | CarLedger no custodia fondos (D-15). |

---

## 18. Métricas de éxito

| Métrica | Meta inicial |
| --- | --- |
| Tiempo para registrar el primer vehículo | ≤ 60 s |
| Tiempo para registrar un tanqueo (móvil) | ≤ 15 s |
| Usuarios ≥ 50 años que completan la tarea sin ayuda | ≥ 4 de 5 |
| Activación: usuarios con un vehículo y ≥ 3 movimientos en la primera semana | A medir; línea base al cierre de 1A |
| Retención: movimientos por vehículo por mes | A medir; línea base al cierre de 1A |
| Cobertura: movimientos con proveedor normalizado | ≥ 70% al cierre de 1B para gastos de mantenimiento |
| Cobertura: movimientos con soporte adjunto | A medir desde F2-02 |
| Densidad por modelo (habilita el comparador) | 30 vehículos |
| Pendientes completados que generan un gasto | La mayoría de los completados |
| Hojas de vida compartidas y vistas | A medir desde Fase 2 |

---

*Este documento es la fuente de verdad para el desarrollo. Al cerrar cada ID, registrar el cambio en el `progress-tracker` y actualizar `estado-actual.md`, `context/`, `api.md` y `modelo-de-datos.md`.*
