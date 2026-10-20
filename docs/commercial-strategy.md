# Commercial strategy — CarLedger

*Versión 0.2. Todas las cifras de precios y de equilibrio son hipótesis para validar con usuarios reales, no datos de mercado.*

Este documento es **estrategia comercial**: no decide alcance de implementación ni cierra las preguntas abiertas de [`docs/context/progress-tracker.md`](context/progress-tracker.md). El alcance del MVP lo fijan [`docs/dds.md`](dds.md) y `docs/context/`. En particular, el plan Flota con “conductores con permisos” queda **fuera de Fase 1** mientras la pregunta de ingresos / conductores / repartos siga abierta en el tracker.

El valor real del producto no está en registrar gastos, eso lo hace cualquier hoja de cálculo. Está en tres resultados: saber cuánto gana o pierde cada vehículo, no perder plata por vencimientos y multas, y comprar o vender con un historial en el que se pueda confiar. El plan comercial que mejor encaja con tu meta de sostener un equipo pequeño combina suscripciones de quienes trabajan con sus vehículos, ingresos por recomendar talleres y repuestos, y a futuro datos y servicios de compra-venta.

## 1. A quién le duele más y quién paga

| Segmento | Dolor | Disposición a pagar | Papel en el negocio |
| --- | --- | --- | --- |
| Propietarios de 1 a 10 vehículos que trabajan (taxi, plataforma, domicilios, contratos) | No saben si el vehículo deja plata o la consume | Alta, porque el vehículo es su ingreso | Primer mercado y principal fuente de suscripciones |
| Dueños de flotas pequeñas con conductores | Pierden control de gastos y de cuentas por conductor | Muy alta, pagan por vehículo | Cuentas de mayor valor |
| Particulares con 1 o 2 vehículos | Olvidan vencimientos, no saben cuánto gastan | Baja | Volumen, datos y fuente de compradores |
| Compradores y vendedores de usados | Desconfían del kilometraje y del mantenimiento | Media, pagan por evento | Informes verificados y leads de compra-venta |
| Talleres, vendedores de repuestos, peritos | Necesitan clientes y reputación | Media a alta | Pago por visibilidad, clientes y herramientas |

**Recomendación de arranque:** empezar con propietarios de uno a diez vehículos que trabajan, en una sola ciudad y en un solo nicho (por ejemplo taxistas, o motos de domicilio). Es donde el dolor es más claro y donde el producto se puede cobrar desde pronto. Los particulares llegan después, casi solos, por el boca a boca.

## 2. Modelo de ingresos

No conviene cobrar por registrar gastos, porque es lo que ya existe gratis. Conviene cobrar por resultados: rentabilidad, control de varios vehículos, reportes y confianza.

| Fuente | Cómo funciona | Fase | Comentario |
| --- | --- | --- | --- |
| Suscripción Pro y Flota | Plan mensual o anual por cuenta o por vehículo | 2 | Base de ingresos recurrentes |
| Informe de historial verificado | Pago único del vendedor o del comprador por la hoja de vida compartible | 2 a 3 | Gana valor con la verificación de la Fase 3 |
| Comisión o pago por referido a talleres | El taller paga por cliente atendido o por cotización cerrada | 2 a 3 | Requiere reseñas confiables |
| Venta de repuestos con un aliado | Comisión por pedido, el aliado hace inventario y entrega | 3 | No conviene manejar logística propia al inicio |
| Peritajes | Tarifa fija por derivación o comisión del perito aliado | 3 | Cuidar la independencia |
| Leads de compra-venta | Concesionarios y vendedores de usados pagan por contactos o por publicación | 3 | Depende de tener usuarios que quieren vender |
| Seguros, SOAT y financiación | Pago por referido a corredores o entidades | 3 | Es actividad regulada, validar con un abogado |
| Datos y estudios anonimizados | Informes de costos por modelo para aseguradoras, fabricantes de repuestos y financieras | 4 | Necesita volumen y consentimiento claro |
| Poner vehículos a trabajar | Conectar propietarios con plataformas o contratos | 4 | Complejo y regulado, es una apuesta de largo plazo |

### Planes iniciales (hipótesis de precio)

| Plan | Para quién | Incluye | Precio de partida |
| --- | --- | --- | --- |
| Gratis | Particulares con 1 vehículo | Registro de gastos y combustible, recordatorios básicos, pico y placa | 0 |
| Pro | 1 a 3 vehículos, sobre todo si trabajan | Rentabilidad por actividad, reportes, adjuntos, proyección de combustible, simulador de cambio de carro | 9.900 a 14.900 COP al mes |
| Flota | 4 o más vehículos o con conductores | Panel de flota, conductores con permisos, comparativo entre vehículos, exportación contable | 5.000 a 9.000 COP por vehículo al mes, con mínimo |
| Informe verificado | Vendedor o comprador | Hoja de vida compartible con insignias | 15.000 a 30.000 COP, pago único |

Para validar precios: preguntar en las entrevistas cuánto les parecería caro y cuánto barato, ofrecer un descuento anual y probar dos precios distintos en la lista de espera.

## 3. Tus ideas de talleres, repuestos y peritajes

Son buenas porque convierten la confianza en ingresos, pero conviene ordenarlas por riesgo.

| Línea | Qué es | Riesgo principal | Cuándo |
| --- | --- | --- | --- |
| Directorio de talleres con reseñas verificadas | El usuario ve talleres cercanos y mejor valorados, con costos reales de otros usuarios | Reseñas falsas | Fase 2 |
| Cotizaciones | El usuario pide cotización y varios talleres responden | Que no respondan | Fase 2 a 3 |
| Repuestos con aliado | Se recomienda y se compra el repuesto con un distribuidor que entrega | Devoluciones, compatibilidad, inventario | Fase 3 |
| Peritaje | Revisión antes de comprar, con perito aliado y tarifa conocida | Conflicto de interés si ganas por la venta | Fase 3 |
| Compra-venta asistida | Publicar, filtrar compradores, acompañar el proceso | Competir con portales grandes | Fase 3 a 4 |
| Poner a trabajar el vehículo | Conectar con plataformas o contratos | Regulación y operación | Fase 4 |

Reglas para no perder confianza, que es el activo principal:

- Las reseñas solo las escriben usuarios que registraron ese servicio, idealmente con factura adjunta.
- Lo patrocinado se marca como patrocinado, y el orden por calidad no se compra.
- Los costos mostrados salen de datos reales de usuarios, no de lo que el taller declara.
- En peritajes, tarifa fija conocida y sin comisión por cerrar la venta.
- La logística de repuestos se hace con un aliado. Tener inventario propio es otro negocio y consume al equipo.

## 4. Cómo se alimenta el negocio solo

El producto se vuelve más valioso con cada usuario: más registros dan mejores comparativos de costos, que dan mejores recomendaciones, que hacen que los talleres quieran estar y que más usuarios entren.

El problema de arranque es que los talleres no ven valor sin usuarios y los usuarios no ven valor en un directorio vacío. La salida es que el producto sirva solo, sin marketplace, desde el primer día: lo importante es que el control de gastos y los recordatorios ya le resuelvan algo al usuario. El directorio llega después, sobre datos que ya existen.

## 5. Cómo llegar a los primeros usuarios

### Etapas

1. **Validar antes de construir de más:** 20 a 30 entrevistas con propietarios de vehículos que trabajan, y una página con lista de espera y dos precios.
2. **Piloto cerrado:** 50 a 100 usuarios de un solo nicho en una ciudad, gratis, con contacto directo por WhatsApp para recibir quejas y ver qué usan de verdad.
3. **Crecimiento orgánico:** referidos, contenido y alianzas con talleres.
4. **Alianzas más grandes:** cooperativas, aseguradoras, concesionarios.

### Canales

| Canal | Segmento | Costo | Cómo aplicarlo |
| --- | --- | --- | --- |
| Grupos de WhatsApp y Facebook de taxistas, domiciliarios y conductores de plataforma | Productivos | Bajo | Presencia útil: resolver dudas, compartir plantillas, no spam |
| Talleres como canal | Todos | Bajo | El taller registra el servicio en la app y el cliente recibe su historial digital. El taller gana un recordatorio para que el cliente regrese |
| Cooperativas y empresas de taxis | Productivos y flotas | Medio | Piloto con una empresa para sus afiliados |
| Herramientas públicas gratis | Particulares | Bajo | Páginas de pico y placa por ciudad, calculadora de costo real de tener un carro y simulador de cambio de carro. Atraen búsquedas y llevan al registro |
| Contenido corto (TikTok, YouTube, Instagram) | Particulares y productivos | Bajo a medio | Videos de cuánto cuesta de verdad tener un carro o una moto, casos reales de rentabilidad |
| Referidos | Todos | Bajo | Un mes gratis para quien invita y para quien llega |
| Creadores de contenido de carros y mecánica | Particulares | Medio | Códigos de descuento y demostraciones |
| Centros de diagnóstico y revisiones | Todos | Bajo | Recordatorios de tecnomecánica con enlace de registro |

El canal más fuerte probablemente sea el taller: cada servicio que el taller registra es un usuario nuevo y un dato verificado.

## 6. Aliados estratégicos

| Aliado | Qué aporta | Qué obtiene | Modelo |
| --- | --- | --- | --- |
| Talleres independientes y cadenas | Servicios, precios, clientes | Clientes nuevos, historial digital, recordatorios | Plan gratis y plan con visibilidad o leads |
| Distribuidores de repuestos | Catálogo, precios, entrega | Pedidos con vehículo y pieza ya identificados | Comisión por pedido |
| Cooperativas y empresas de transporte | Acceso a muchos propietarios | Control de flota de sus afiliados | Plan Flota con descuento por volumen |
| Aseguradoras y corredores | Cotizaciones y renovación | Clientes calificados y datos de uso | Pago por referido |
| Financieras y cooperativas de crédito | Crédito vehicular | Clientes con historial verificado | Pago por referido |
| Concesionarios y vendedores de usados | Inventario y compradores | Vehículos con historial confiable | Pago por lead o publicación |
| Peritos y centros de revisión | Inspecciones | Clientes que van a comprar | Tarifa por derivación |
| Estaciones de servicio | Descuentos en combustible | Clientes frecuentes | Comisión o convenio |
| Proveedores de GPS y telemetría | Kilometraje y rutas automáticos | Más usuarios | Integración |

Para los primeros convenios conviene pocos aliados bien trabajados: tres a cinco talleres en una zona, un distribuidor de repuestos y una cooperativa.

## 7. Cuántos usuarios hacen falta (ejemplo ilustrativo)

La fórmula es simple: costo mensual del equipo e infraestructura dividido entre el ingreso promedio por usuario que paga. Los valores de la tabla son supuestos para pensar el orden de magnitud: ingreso promedio de 12.000 COP al mes por suscriptor, y en la última columna 40% de los ingresos viniendo de comisiones y referidos.

| Costo mensual (equipo e infraestructura) | Suscriptores solo con planes | Suscriptores con 40% de ingresos por comisiones |
| --- | --- | --- |
| 25 millones de COP | 2.083 | 1.250 |
| 40 millones de COP | 3.333 | 2.000 |

Si entre 3% y 5% de los usuarios registrados paga, hay que pensar en decenas de miles de usuarios registrados, lo cual es un camino largo. Por eso las flotas pesan tanto: una flota de 10 vehículos a 8.000 COP por vehículo paga 80.000 COP al mes, y unas 500 flotas así cubren un costo de 40 millones. Pocas cuentas grandes aceleran el equilibrio más que muchos particulares gratis.

## 8. Métricas a seguir

- **Activación:** porcentaje de usuarios que registran al menos 3 eventos en la primera semana.
- **Retención:** usuarios que siguen registrando al mes 1 y al mes 3.
- **Vehículos por usuario** y porcentaje de usuarios productivos.
- **Conversión a pago** y precio promedio por cuenta.
- **Talleres activos** y servicios registrados por taller.
- **Costo de conseguir un usuario** por canal.
- **Ingreso por referido** y porcentaje de reseñas verificadas.

## 9. Ruta comercial por fase del producto

| Fase del producto | Objetivo comercial | Ingreso esperado |
| --- | --- | --- |
| 1. MVP | Validar el dolor, piloto gratis de 50 a 100 usuarios | Ninguno |
| 2. Mejoras | Lanzar planes de pago, hoja de vida compartible, directorio de talleres con reseñas verificadas | Suscripciones y primeros informes |
| 3. Verificación y servicios | Insignias verificadas, cotizaciones, repuestos, peritaje, compra-venta | Comisiones y referidos |
| 4. Datos y expansión | Estudios anonimizados, buscador, bot, poner vehículos a trabajar | B2B y alianzas grandes |

## 10. Riesgos

- **Hábito difícil:** registrar gastos cuesta. Mitigación: captura en menos de 15 segundos y registro desde el taller.
- **Conflicto de interés:** ganar comisiones y recomendar con imparcialidad a la vez. Mitigación: ranking por calidad, patrocinios marcados, transparencia.
- **Competencia:** apps gratuitas de bitácora, marketplaces de repuestos y portales de usados. Mitigación: diferenciarse con la rentabilidad real, el historial verificado y los datos de costos por modelo.
- **Regulación:** seguros, peritajes, transporte de pasajeros, protección de datos y de consumidores. Validar con un abogado antes de cada línea nueva.
- **Operación pesada:** logística, devoluciones y soporte pueden devorar al equipo. Mitigación: aliados que operan y la plataforma que conecta.
- **Dependencia de pocos aliados:** un convenio que se cae no debe tumbar el ingreso.
- **Reseñas falsas:** solo reseñas de servicios registrados.

## 11. Próximos pasos de validación

- [ ] Elegir ciudad y nicho de arranque (taxi, plataforma o domicilios).
- [ ] Entrevistar a 20 propietarios que trabajan con sus vehículos y a 5 dueños de flota.
- [ ] Entrevistar a 5 talleres sobre cómo conseguirían clientes y cuánto pagarían.
- [ ] Montar una página de lista de espera con dos precios.
- [ ] Hacer un piloto manual con 10 usuarios usando una hoja de cálculo.
- [ ] Contactar a una cooperativa o empresa de taxis para un piloto.
- [ ] Revisar con un abogado seguros, peritajes, datos personales y reseñas.

## 12. Preguntas abiertas

- ¿Con cuál nicho y ciudad empiezas?
- ¿El equipo pequeño que quieres sostener cuánto cuesta al mes? Con ese número se afinan los escenarios de la sección 7.
- ¿Prefieres crecer primero con volumen de particulares o con pocas flotas que pagan más?
- ¿Quieres operar los servicios (repuestos, peritaje) o solo conectar y cobrar por referido?
