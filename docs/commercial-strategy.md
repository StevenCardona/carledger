# Commercial strategy — CarLedger

*Versión 0.3. Alineada a [`carledger-diseno-final.md`](carledger-diseno-final.md) (D-15, D-16, D-17) y al [`dds.md`](dds.md) v0.3. Las cifras de precios históricas abajo son hipótesis archivadas; el modelo de cobro vigente es D-16.*

Este documento es **estrategia comercial**: no decide el orden de implementación (eso lo fijan el diseño final y [`docs/context/build-plan.md`](context/build-plan.md)). El alcance de producto lo fijan el diseño final y el DDS.

El valor del producto no está solo en registrar gastos. Está en tres resultados: saber cuánto cuesta o genera cada vehículo, no perder plata por vencimientos, y comprar o vender con un historial en el que se pueda confiar. A largo plazo, la base de costos reales de tenencia en Colombia y (con concepto jurídico) la intermediación de compraventa.

## 1. A quién le duele más

| Segmento | Dolor | Papel |
| --- | --- | --- |
| Propietarios de 1 a 10 vehículos que trabajan (taxi, plataforma, domicilios) | No saben si el vehículo deja plata o la consume | Primer mercado de adopción; validación del producto |
| Dueños de flotas pequeñas | Pierden control de gastos por vehículo | Cuentas de mayor valor (suscripción en Fase 4) |
| Particulares con 1 o 2 vehículos | Olvidan vencimientos, no saben cuánto gastan | Volumen, datos (con C2) y fuente de compradores/vendedores |
| Compradores y vendedores de usados | Desconfían del kilometraje y del mantenimiento | Hoja de vida pública (gratis) y, en Fase 3+, confianza verificada |
| Talleres, estaciones, aseguradoras, tramitadores | Necesitan clientes y reputación | Aliados en Fases 3–4 |

**Recomendación de arranque:** validar con propietarios que trabajan con el vehículo, en una ciudad y un nicho. Los particulares llegan por boca a boca cuando el producto es simple (Fase 1 (núcleo)).

## 2. Modelo de ingresos (vigente — D-16)

| Regla | Decisión |
| --- | --- |
| Antes de Fase 4 | **Ningún cobro.** Producto gratis. |
| Particulares | Siempre gratis en el sentido de D-16. |
| Suscripción | Por vehículo **desde el cuarto vehículo activo**, solo desde **Fase 4** (F4-07). |
| Hoja de vida pública y comparador | **Gratis.** |
| Dinero en compraventa | CarLedger **no custodia** fondos (D-15); pago vía aliado. |
| Ofertas / cierre / tramitación | Solo con concepto jurídico escrito (D-17). |

### Hipótesis sustituidas (v0.2 — no aplicar)

La tabla de planes **Gratis / Pro / Flota** con precios en Fase 2, el “informe verificado” de pago único en Fase 2 y el cobro de suscripción antes de Fase 4 quedan **archivadas**. No orientar specs ni marketing de cobro a esas cifras hasta que el producto esté en Fase 4 y se revaliden precios.

### Otras fuentes de ingreso (fase)

| Fuente | Fase | Nota |
| --- | --- | --- |
| Suscripción desde el 4.º vehículo activo | 4 | F4-07; pasarela detrás de un puerto |
| Comisión / referidos a talleres y aliados | 3–4 | Tras directorio y reseñas (F3-04); ranking no se compra |
| Repuestos con aliado | 3 | Comisión; sin logística propia |
| Leads / publicación de venta | 4 | Tras F4-01+ y D-17 |
| Seguros / SOAT referidos | 3–4 | Actividad regulada; validar con abogado |
| Datos anonimizados B2B | 4 | Solo con consentimiento C2 y volumen |

## 3. Talleres, reseñas y marketplace

Orden por el diseño final:

| Línea | Fase | Regla clave |
| --- | --- | --- |
| Proveedores normalizados + calificación **privada** | Fase 1 (B-03) | Solo la ve el autor |
| Directorio con reseñas **públicas** (opt-in) | 3 (F3-04) | Exige gasto del autor con ese proveedor; reportes y moderación |
| Precios de combustible por estación | 3 (F3-05) | Medianas con muestra mínima |
| Verificado por taller | 3 (F3-02) | Código de un solo uso |
| Compra-venta asistida | 4 | D-15, D-17 |
| Conductores y liquidaciones | 4 (F4-05) | Fuera de Fase 1 |

Reglas de confianza: reseñas solo de quien registró el servicio; patrocinio marcado; costos de datos reales; peritajes con tarifa fija conocida.

## 4. Cómo se alimenta el negocio

Más usuarios → mejores comparativos (con C2) → más valor al vender/comprar → más talleres quieren estar. El producto debe servir **sin marketplace** desde el día uno (costo, pendientes, historial). El directorio llega sobre datos que ya existen.

## 5. Cómo llegar a los primeros usuarios

### Etapas

1. Validar: 20–30 entrevistas con propietarios que trabajan; lista de espera (sin cobro hasta Fase 4).
2. Piloto cerrado: 50–100 usuarios de un nicho en una ciudad, gratis, contacto por WhatsApp.
3. Crecimiento orgánico: referidos, contenido, alianzas con talleres.
4. Alianzas mayores: cooperativas, aseguradoras, concesionarios.

### Canales

| Canal | Segmento | Cómo |
| --- | --- | --- |
| WhatsApp / Facebook de taxistas, domiciliarios, plataformas | Productivos | Presencia útil; no spam |
| Talleres | Todos | El taller registra el servicio; el cliente recibe historial (Fase 3+) |
| Cooperativas / empresas de taxis | Flotas | Piloto |
| Herramientas públicas (pico y placa, calculadoras) | Particulares | Atraen búsqueda → registro |
| Contenido corto | Todos | Costo real de tener carro/moto |
| Referidos | Todos | Incentivo no monetario o beneficio en producto |

## 6. Aliados estratégicos

Talleres, distribuidores de repuestos, cooperativas, aseguradoras/corredores, financieras, concesionarios, peritos, estaciones, (más adelante) tramitadores propios. Primeros convenios: pocos y bien trabajados (3–5 talleres, un distribuidor, una cooperativa).

## 7. Escala (ilustrativo)

Sin cobro hasta Fase 4, el equilibrio financiero no se calcula con ARPU de suscripción temprana. Cuando exista F4-07, la fórmula sigue siendo: costo mensual del equipo ÷ ingreso por cuenta de pago. Las flotas (varios vehículos activos) pesan más que muchos particulares gratis. Recalcular escenarios cuando se defina precio y costo del equipo.

## 8. Métricas

Producto (diseño final §18): tiempo al primer vehículo (≤ 60 s), tanqueo móvil (≤ 15 s), usuarios ≥ 50 años que completan la tarea, activación (≥ 3 movimientos en la primera semana), retención de movimientos, cobertura con proveedor normalizado, densidad por modelo (30 para comparador).

Comerciales (cuando haya cobro): conversión a pago, ingreso por referido, talleres activos.

## 9. Ruta comercial por fase del producto

| Fase | Objetivo comercial | Ingreso |
| --- | --- | --- |
| 1 / Fase 1 | Validar dolor; piloto gratis; datos con consentimiento | Ninguno |
| 2 | Hoja pública y comparador **gratis**; retención | Ninguno (D-16) |
| 3 | Confianza, directorio, referidos | Comisiones / referidos (sin suscripción de app) |
| 4 | Suscripción desde 4.º vehículo; compraventa / tramitación si hay concepto jurídico | Suscripciones + deals + aliados |

## 10. Riesgos

- Hábito de captura: mitigar con Fase 1 (núcleo) y móvil &lt; 15 s.
- Conflicto de interés en recomendaciones: ranking por calidad; patrocinio marcado.
- Competencia: diferenciarse con rentabilidad real, historial y datos por modelo.
- Regulación: seguros, peritajes, intermediación, datos personales — abogado antes de cada línea nueva (D-17 para Fase 4).
- Operación pesada: aliados operan; la plataforma conecta.
- Reseñas falsas: solo con servicio registrado.

## 11. Próximos pasos de validación

- [ ] Elegir ciudad y nicho de arranque.
- [ ] Entrevistar a 20 propietarios que trabajan y a 5 dueños de flota.
- [ ] Entrevistar a 5 talleres.
- [ ] Lista de espera (sin precios de suscripción hasta validar Fase 4).
- [ ] Piloto manual / producto Fase 1 con usuarios reales.
- [ ] Revisar con abogado: datos personales, reseñas, y (antes de F4) intermediación/tramitación.

## 12. Preguntas abiertas

- ¿Con cuál nicho y ciudad se empieza?
- ¿Cuánto cuesta al mes el equipo pequeño a sostener? (para escenarios de Fase 4)
- ¿Operar servicios (repuestos, peritaje) o solo conectar y cobrar por referido?

**Cerrada:** modelo de cobro de la app → **D-16** (gratis hasta Fase 4; suscripción desde el cuarto vehículo activo).
