# DDS: Plataforma de historial y rentabilidad vehicular

*Nombre tentativo: CarLedger. Versión 0.2.*

Este documento define el **alcance de producto** (qué construir y por qué). Las decisiones de implementación vigentes —stack, capas, contrato HTTP, secuencia de specs— viven en [`docs/context/`](context/). Si hay conflicto entre este DDS y `docs/context/`, manda el contexto hasta que se alinee el DDS.

## 1. Qué es y por qué vale

Una app (móvil + web) para llevar la contabilidad de uno o varios vehículos: mantenimientos, combustible, gastos fijos anuales, ingresos (taxi, plataformas, contratos) y recordatorios. Responde dos preguntas: **¿cuánto me cuesta o me genera este carro al mes?** y **¿qué historial real tiene si lo voy a comprar o vender?**

### Valor por tipo de usuario

| Usuario | Dolor | Valor que entrega |
| --- | --- | --- |
| Dueño con un carro particular | No sabe cuánto le cuesta realmente tenerlo | Costo mensual real, costo por km, recordatorios de SOAT, tecnomecánica, impuesto, aceite |
| Dueño de flota / carros productivos (taxi, plataformas, contratos) | Mezcla ingresos y gastos en cuadernos o WhatsApp | Rentabilidad por carro, comparativo entre carros, qué carro conviene sostener |
| Comprador de carro usado | Odómetros alterados, mantenimientos dudosos | Hoja de vida verificable y compartible con enlace o QR |
| Vendedor | Su carro bien cuidado vale igual que uno descuidado | Historial documentado que justifica mejor precio |
| Futuro bot y buscador | Falta de datos estructurados | Base normalizada de costos reales por marca, modelo y versión |

### El activo estratégico

El diferenciador a largo plazo no es la app, es **la base de datos de costos reales de tenencia por modelo**. Casi nadie tiene eso en Colombia. Por eso el diseño de datos pesa más que cualquier pantalla.

## 2. Alcance por fases

### Fase 1: MVP (backend + frontend básico)

- Registro e inicio de sesión.
- Un usuario tiene N vehículos; un vehículo tiene un solo propietario activo.
- Catálogo de marca, modelo, año y versión (seed inicial).
- Registro de gastos: mantenimiento, combustible, gastos anuales (SOAT, tecnomecánica, impuesto, seguro), otros.
- Registro de ingresos por vehículo (opcional según uso: taxi, plataforma, contrato, particular).
- Odómetro asociado a cada evento.
- Recordatorios por fecha y por kilometraje.
- Dashboard por vehículo: costo del mes, ingresos, utilidad, costo por km, consumo (km por galón).
- Adjuntar foto de factura o documento.
- App móvil con las mismas funciones básicas (captura rápida) y web de consulta y reportes.

### Fase 2: Mejoras

- Proyección de combustible (según km promedio y precio del galón).
- Comparador: cuánto cuestan los mantenimientos de carros iguales (mismo modelo y generación) con rangos de estimado.
- Simulador de cambio de vehículo: cuánto subiría o bajaría el costo mensual y anual.
- Hoja de vida pública compartible para compra y venta.
- Transferencia de propiedad del vehículo (el historial viaja con el carro).
- Exportar reportes (PDF, Excel) para contabilidad.
- Notificaciones push.

### Fase 3: Datos e IA

- Buscador de carros con costos reales de tenencia.
- Bot que responde costos, repuestos y mantenimientos.
- Catálogo de repuestos y talleres con precios de referencia.

### Ajustes de alcance (v0.2)

La verificación de identidad y de vehículo con foto queda en Fase 3, como pediste. Antes conviene confirmar la cuenta y modelar bien la clasificación del vehículo.

| Funcionalidad | Fase |
| --- | --- |
| Verificación de correo (código o enlace) | 1 |
| Clase de vehículo, tipo de servicio y actividad (tres ejes) | 1 |
| Datos de referencia cargados a mano por un administrador (pico y placa, SOAT, impuesto, gasolina) | 1 |
| Caché con Redis | 1 |
| SMS y app autenticadora (TOTP) como segundo factor | 2 |
| Ingesta automática de fuentes y alertas de cambio de normas | 2 |
| Verificación de identidad con foto de la cédula | 3 |
| Verificación de vehículo con foto de la tarjeta de propiedad | 3 |
| Insignias de identidad verificada y vehículo verificado en la hoja de vida pública | 3 |

## 3. Arquitectura

### Organización del repositorio

Tres proyectos independientes en la raíz. Cada uno tendrá su propio código, dependencias, CI y cliente de API cuando se implemente. No hay monorepo ni paquete compartido entre web y móvil. La identidad la provee **Clerk** (servicio externo); no hay `auth-service` propio.

```text
carlegder/
  web-services/   # Dominio del vehículo (ASP.NET Core + EF Core)
  web-ui/         # Next.js + Clerk
  mobile-ui/      # React Native con Expo + Clerk
  docs/
```

### Componentes

- **Clerk:** registro, login, sesión, confirmación de correo y recuperación de acceso. Emite el JWT de sesión. Única capa de identidad.
- **web-services (.NET 8 + EF Core):** vehículos, propiedad, gastos, ingresos, recordatorios, catálogo, adjuntos y resúmenes. Es la fuente de verdad del dominio. Solo valida el JWT emitido por Clerk (JWKS); no emite sesión. Internamente: Clean Architecture en seis capas (Common, Domain, Application, Persistence, Infrastructure, Web API), repositorios + unit of work, migraciones EF Core y Swagger (Swashbuckle). Detalle en [`docs/context/architecture.md`](context/architecture.md) y en el `code-standards.md` / `library-docs.md` de `web-services`.
- **Servicio Insights (Express, Fase 2):** comparador, proyecciones, simulador, agregados anónimos y, a futuro, el endpoint del bot. Es lectura y cálculo.
- **web-ui:** Next.js. Consulta y reportes. Auth con `@clerk/nextjs`.
- **mobile-ui:** React Native con Expo. Captura rápida de gastos y tanqueos. Auth con `@clerk/clerk-expo`.
- **Base de datos:** PostgreSQL. Un solo motor, dos esquemas (`core` e `insights`). Insights solo lee de `core` mediante vistas o réplicas de lectura, nunca escribe en él. En el MVP, `web-services` usa el esquema `core`. La identidad de usuario vive en Clerk; el dominio asocia datos al subject del JWT.
- **Almacenamiento de archivos:** S3 compatible (facturas, fotos), gestionado por `web-services`.
- **Gateway o BFF (Fase 2):** un punto de entrada que enruta a cada servicio. En el MVP, `web-ui` y `mobile-ui` llaman a Clerk y a `web-services` con su propio cliente HTTP.

#### Contrato HTTP de web-services (MVP)

- Prefijo `/api/v1` delante de la ruta del recurso (ej. `GET /vehicles` se publica como `GET /api/v1/vehicles`).
- Toda respuesta usa el sobre JSON `{ data, messages, statusCode }`. La carga útil del dominio va en `data`; `messages` es siempre un arreglo.
- Detalle e invariantes: [`docs/context/architecture.md`](context/architecture.md).

### Redis: qué se guarda y qué no

Redis acelera lecturas y lleva contadores. Nunca es la fuente de verdad: si se vacía, el sistema sigue funcionando desde PostgreSQL, solo más lento.

| Dato | TTL sugerido | Se invalida cuando |
| --- | --- | --- |
| Catálogo de marcas, modelos y versiones | 24 horas | Se carga un catálogo nuevo |
| Reglas de pico y placa por ciudad | Hasta la medianoche | Se aprueba una regla nueva |
| Precio de combustible por ciudad | 24 horas | Se publica un precio nuevo |
| Tarifas de SOAT, revisión e impuesto | 24 horas | Se aprueba una tarifa nueva |
| Resumen del dashboard de un vehículo | 5 minutos | Se registra un gasto, tanqueo o ingreso |
| Benchmarks de costos | 1 hora | Corre el job de recálculo |
Convención: patrón cache-aside y claves con el formato `cl:{entorno}:{dominio}:{id}`, iguales en .NET y Express, para que ambos servicios lean e invaliden lo mismo. Los contadores de intentos de login y códigos de verificación los gestiona Clerk, no Redis de CarLedger.

### Autenticación

**Clerk** emite el JWT de sesión. `web-services` e Insights (Fase 2) solo validan el token con el JWKS de Clerk. Un solo login (misma aplicación Clerk) para web y móvil. La UI de Clerk se temiza con los tokens de `docs/design/design-system.md`.

### Confirmación de cuenta y segundo factor

El correo se confirma en el MVP mediante el flujo de Clerk. SMS y app autenticadora (MFA) entran en la Fase 2 si el producto los activa en Clerk.

| Canal | Fase | Uso | Nota |
| --- | --- | --- | --- |
| Correo (flujo Clerk) | 1 | Confirmar el registro y recuperar acceso | Gestionado por Clerk |
| App autenticadora (TOTP) | 2 | Segundo factor al iniciar sesión | Activable en Clerk |
| SMS | 2 | Segundo factor alterno | Activable en Clerk; tiene costo por mensaje |

Consentimiento de datos (Ley 1581): capturar en el flujo de onboarding de la app o vía campos/metadata de Clerk, según el spec de autenticación de cada frontend.

### Separación auth / dominio / Insights

En el MVP: Clerk escribe identidad y sesión; `web-services` escribe el dominio y solo valida el JWT para autorizar. Insights en Express entra en la Fase 2, cuando existan datos que analizar.

Reglas:

1. Mantener una frontera estricta: Clerk no conoce vehículos ni gastos; `web-services` no emite ni renueva tokens.
2. Cuando exista Insights: `web-services` escribe, Insights lee. Nunca compartan lógica de negocio duplicada.
3. Definir el contrato de `web-services` con **OpenAPI**. `web-ui` y `mobile-ui` generan o mantienen cada uno su propio cliente TypeScript; no hay paquete compartido entre ambos.

## 4. Modelo de datos

Principios de diseño pensando en el futuro modelo y buscador:

- **Categorías tipificadas**, no texto libre. Lo libre ensucia el entrenamiento.
- **Catálogo normalizado** de vehículos: marca, modelo, generación, versión, motor, combustible, transmisión.
- **Odómetro y fecha en cada evento.** Es la variable que hace comparables los costos.
- **Moneda y fecha** en todo valor monetario (COP por defecto) para poder ajustar inflación.
- **Propiedad como historial**, no como campo fijo en el vehículo.
- **Consentimiento explícito** para usar datos anonimizados (Ley 1581 de Habeas Data en Colombia).
- **Soft delete y auditoría** (`created_at`, `updated_at`, `deleted_at`).

### Entidades principales (esquema core)

**users** (perfil de dominio, no emisor de sesión): id (alineado o referenciado al user id de Clerk), nombre, email, teléfono, país, ciudad, consentimiento\_datos (bool + fecha). La autenticación y los secretos viven en Clerk; esta tabla guarda lo que el dominio necesita (consentimiento, ciudad, etc.).

**vehicle\_makes / vehicle\_models / vehicle\_trims**: marca → modelo → versión (año inicio y fin de producción, motor, cilindraje, combustible, transmisión, consumo oficial si existe).

**vehicles**: id, trim\_id (nullable si no está en catálogo), vehicle\_class\_id, service\_type\_id, placa, VIN, número de motor, número de chasis, año (modelo), color, cilindraje, combustible, capacidad (pasajeros o toneladas), ciudad de matrícula (organismo de tránsito), fecha de matrícula, odómetro\_actual, fecha\_compra, precio\_compra, estado (activo, vendido, inactivo), verification\_status (unverified, pending, verified). Los campos de la tarjeta de propiedad se capturan a mano en el MVP y los llena el OCR en la Fase 3, sin cambiar el esquema.

**vehicle\_ownerships**: id, vehicle\_id, user\_id, desde, hasta (null = propietario actual). Restricción única: un solo registro activo por vehículo. Así un usuario tiene muchos carros y un carro tiene un solo dueño a la vez, pero queda el historial de dueños.

**vehicle\_activities**: id, vehicle\_id, tipo\_actividad (uso personal, taxi, plataforma, transporte especial o contrato, carga, otro), plataforma\_o\_cliente (ej. DiDi, Uber, empresa contratante), desde, hasta. Un vehículo cambia de actividad con el tiempo y los ingresos se asocian a la actividad vigente. Es independiente de la clase y del tipo de servicio (ver la sección de clasificación).

**expense\_categories**: id, código, nombre, grupo (mantenimiento, combustible, anual, tenencia, otro). Se siembra con valores fijos.

**expenses**: id, vehicle\_id, category\_id, monto, fecha, odómetro, descripción, proveedor\_id (nullable), metodo\_pago, adjunto\_id.

**maintenance\_records**: id, expense\_id, tipo (preventivo, correctivo), taller\_id (nullable), notas.

**maintenance\_items**: id, maintenance\_record\_id, tipo (mano de obra, repuesto), part\_id (nullable), descripción, cantidad, precio\_unitario. Este nivel de detalle es el que permite luego responder cuánto cuesta cambiar un kit de distribución en una Mazda 3 2015.

**fuel\_logs**: id, vehicle\_id, expense\_id, fecha, odómetro, galones, precio\_por\_galón, tanque\_lleno (bool), tipo\_combustible. Con tanque lleno se calcula consumo real.

**incomes**: id, vehicle\_id, use\_id, monto, fecha, periodo (diario, semanal, mensual, por contrato), descripción.

**recurring\_costs**: id, vehicle\_id, categoría (SOAT, tecnomecánica, impuesto, seguro todo riesgo), monto estimado, vencimiento, frecuencia.

**reminders**: id, vehicle\_id, tipo, disparador por fecha y/o por km, estado, canal.

**attachments**: id, vehicle\_id, tipo, url, entidad\_relacionada.

**parts** (opcional en MVP, clave en Fase 3): id, nombre normalizado, número de parte, sistema (frenos, motor, suspensión). Relacionable con trims compatibles.

**workshops**: id, nombre, ciudad, tipo.

### Clasificación del vehículo: tres ejes separados

Clase, servicio y actividad son datos distintos y no deben mezclarse en un solo campo. Una moto en DiDi y un carro de uso personal comparten tipo de dato pero no servicio ni actividad, y las reglas legales y los costos cambian con cada eje.

| Eje | Qué responde | Ejemplos | De dónde sale |
| --- | --- | --- | --- |
| Clase de vehículo | Qué es físicamente | Motocicleta, motocarro, automóvil, camioneta, campero, microbús, buseta, bus, camión, tractocamión, volqueta | Tarjeta de propiedad |
| Tipo de servicio | Bajo qué régimen legal está matriculado | Particular, público, oficial, diplomático | Tarjeta de propiedad |
| Actividad | Qué hace el dueño con el vehículo | Uso personal, taxi, plataforma, contrato, carga | La declara el usuario |

Tablas de apoyo:

- **vehicle\_classes**: id, código, nombre, grupo (moto, liviano, pasajeros, carga).
- **vehicle\_service\_types**: id, código, nombre.
- **cities**: id, código DANE, nombre, departamento. Se usa para la ciudad de residencia, la de matrícula y la de circulación.
- **regulatory\_rules**: id, tipo\_regla (pico y placa, revisión técnico-mecánica, SOAT, impuesto, otra), city\_id o department\_id (nullable), vehicle\_class\_id (nullable), service\_type\_id (nullable), parámetros (JSON validado por esquema), valid\_from, valid\_to, source\_url, source\_hash, approved\_by.

Las reglas son filas versionadas con vigencia, no código. Cuando sale un decreto nuevo se agrega una fila y no hace falta un despliegue.

Estos ejes cambian, entre otras cosas, la obligación y periodicidad de la revisión técnico-mecánica, la tarifa del SOAT, la restricción de pico y placa y la exigencia de tarjeta de operación en servicio público (taxi, transporte especial). Los valores concretos se toman de la norma vigente al cargar cada regla; este documento no los fija. Los vehículos que trabajan en plataformas tienen particularidades legales en Colombia: conviene validar con un abogado qué mensajes normativos se le muestran al usuario.

### Esquema insights (Fase 2)

**cost\_benchmarks**: trim\_id, categoría, ciudad, p25, mediana, p75, n\_muestras, periodo. Se recalcula por job. Solo se publica un benchmark si `n_muestras` supera un mínimo (ej. 10) para proteger privacidad y evitar números engañosos.

**fuel\_prices**: ciudad, tipo\_combustible, precio, fecha.

### Datos de referencia de Colombia: cómo obtenerlos

Respuesta corta: ni scraping ni IA como fuente principal. Estos datos cambian pocas veces al año y salen de normas y archivos oficiales, así que lo más confiable es una tabla curada y versionada, alimentada por una ingesta automática con aprobación humana. El scraping sirve para detectar que algo cambió, y la IA para leer documentos largos con revisión de una persona. Nunca se calcula una cifra en tiempo real con un modelo de lenguaje.

| Dato | Qué lo determina | Cómo obtenerlo | Frecuencia |
| --- | --- | --- | --- |
| Pico y placa | Decreto de cada ciudad, por clase de vehículo y servicio | Reglas en regulatory\_rules cargadas por un administrador desde el decreto, más un detector de cambios sobre la página oficial de la ciudad | Cuando salga un decreto nuevo |
| Precio de la gasolina | Precio regulado, distinto por ciudad | Datos abiertos o archivo oficial (fuente a confirmar, p. ej. datos.gov.co o el Ministerio de Minas y Energía), más los precios reales de los fuel\_logs de los usuarios | La que fije la fuente, probablemente mensual |
| Valor del SOAT | Tarifa fijada por norma según clase, cilindraje y antigüedad | Tabla soat\_tariffs cargada desde la norma de tarifas (fuente a confirmar, Superintendencia Financiera) | Revisar cada año |
| Impuesto vehicular | Avalúo del vehículo publicado por el Ministerio de Transporte, multiplicado por la tarifa del departamento | Importar el archivo anual de avalúos y mapearlo al catálogo; tarifa por departamento en regulatory\_rules | Anual |
| Revisión técnico-mecánica | Tarifa nacional por clase | Regla en regulatory\_rules | Revisar cada año |

Las fuentes de la tabla las verifica una persona antes de construir cada integración; van como punto de partida, no como confirmadas. Mientras tanto, el usuario puede corregir el valor estimado con el que realmente pagó, y ese dato real también alimenta tu base.

**Pipeline de ingesta**

1. Un job programado descarga el archivo o la página de cada fuente (un adaptador por fuente) y guarda el original con su hash.
2. Si el hash no cambió, termina; si cambió, parsea y normaliza a tablas de staging.
3. Validaciones automáticas: rangos plausibles, variación frente al valor anterior (alerta si pasa de un umbral, por ejemplo 15%) y campos obligatorios.
4. Un administrador revisa las diferencias y aprueba; el valor nuevo se publica con vigencia desde-hasta y el anterior se conserva.
5. Se invalida la caché de Redis de ese dato.
6. Si una fuente falla o cambia de formato, llega una alerta y el sistema sigue sirviendo el último valor aprobado.

**Dónde sí ayuda la IA**

- Extraer la tabla de un decreto o resolución en PDF a un borrador de regla, que una persona revisa antes de aprobar.
- Mapear los nombres de vehículos del archivo de avalúos a tu catálogo (marca, línea, modelo, cilindraje) con coincidencia difusa y revisión de los casos dudosos.
- A futuro, indexar esos documentos para que el bot cite la norma al responder.

**Scraping: cuándo y con qué cuidado**

Úsalo solo si no hay archivo ni API oficial, y como detector de cambios antes que como fuente de cifras. Revisa los términos de uso, respeta límites de frecuencia y no automatices consultas a sistemas con captcha o acceso restringido (por ejemplo RUNT o SIMIT): para eso se necesita un convenio o un proveedor autorizado. Conviene validarlo con un abogado.

**Qué ciudad usar**

Cada dato mira una ciudad distinta: el pico y placa usa la ciudad donde circula el vehículo, el impuesto usa el departamento de matrícula y el combustible la ciudad de residencia. Por eso el usuario tiene ciudad de residencia, el vehículo tiene ciudad de matrícula y ambas apuntan a la tabla cities con código DANE.

## 5. Cálculos clave

- **Utilidad mensual** = ingresos del mes − gastos del mes.
- **Costo por km** = gastos del periodo ÷ km recorridos (diferencia de odómetro).
- **Consumo real** = km entre dos tanques llenos ÷ galones del segundo tanque.
- **Costo anual de tenencia** = suma de gastos anuales + mantenimiento + combustible + depreciación estimada (opcional).
- **Proyección de combustible** = km mensuales promedio ÷ consumo real × precio actual del galón.
- **Simulador de cambio de carro:** con el uso de km del usuario, estima combustible, mantenimiento (benchmark del nuevo modelo), seguro e impuesto, y compara contra el costo actual. Resultado en delta mensual y anual.

Todo esto es determinista y se resuelve con SQL y código. No necesita IA.

## 6. Endpoints del MVP

Las rutas siguientes son el **recurso**. En `web-services` se publican bajo `/api/v1` (ej. `GET /api/v1/vehicles`) y la carga útil de éxito o error va en el sobre `{ data, messages, statusCode }` descrito en la sección de arquitectura.

### Identidad (Clerk)

- Sign-up, sign-in, sesión, confirmación de correo y recuperación de acceso vía Clerk (no endpoints propios de CarLedger).

### web-services

- `GET/POST /vehicles`, `GET/PUT/DELETE /vehicles/{id}`
- `GET/POST /vehicles/{id}/expenses`, `PUT/DELETE /expenses/{id}`
- `GET/POST /vehicles/{id}/fuel-logs`
- `GET/POST /vehicles/{id}/incomes`
- `GET/POST /vehicles/{id}/reminders`
- `GET /vehicles/{id}/summary?from=&to=` (utilidad, costo por km, consumo)
- `GET /catalog/makes`, `/catalog/models?makeId=`, `/catalog/trims?modelId=`
- `POST /attachments`

## 7. Pantallas del MVP

1. Login y registro.
2. Lista de mis vehículos (tarjeta con utilidad o costo del mes).
3. Detalle del vehículo: resumen, línea de tiempo de eventos, próximos vencimientos.
4. Agregar gasto (captura rápida: monto, categoría, odómetro, foto).
5. Agregar tanqueo (galones, precio, odómetro, tanque lleno).
6. Agregar ingreso.
7. Recordatorios.
8. Reportes mensuales y anuales (web con más detalle).

**Principio de UX:** registrar un tanqueo o gasto debe tomar menos de 15 segundos. Si es tedioso, la gente abandona y la base de datos nace pobre.

## 8. Plan sugerido

La secuencia de construcción del MVP (Fase 1) es [`docs/context/build-plan.md`](context/build-plan.md): primero `web-services` (`fase-1/` specs 01 → 11), luego `web-ui` (`fase-1/` 01 → 10), luego `mobile-ui` (`fase-1/` 01 → 10). **Un solo spec y un solo proyecto por paso**; no mezclar backend y frontends en el mismo paso de implementación.

| Etapa | Contenido |
| --- | --- |
| Fundación | Modelo de datos, proyectos independientes, Clerk + validación JWT en `web-services` (`01-fundacion-de-datos`) |
| Dominio | Catálogo, vehículos, gastos, combustible, ingresos, recordatorios, adjuntos, resumen y datos de referencia (`web-services` 02 → 11) |
| Web | Pantallas de `web-ui` contra el contrato ya publicado |
| Móvil | Pantallas de `mobile-ui` (captura rápida), por separado de web |
| Validación | Pruebas con 10-20 usuarios reales, ajustes |
| Fase 2 | Proyecciones, comparador, simulador, hoja de vida compartible, transferencia, exportación, MFA (specs en `docs/specs/*/fase-2/`; cálculos en `web-services`) |

## 9. Preparación para el bot y el buscador

1. **Primero determinista.** El 80% de las preguntas (cuánto cuesta el mantenimiento de X, cuánto gasta de gasolina Y) se responde con consultas SQL sobre `cost_benchmarks`. El bot solo traduce la pregunta a una consulta y redacta la respuesta (patrón de herramientas o tool calling sobre los endpoints de Insights), sin necesidad de entrenar un modelo propio.
2. **Entrenar o afinar un modelo** solo tiene sentido cuando haya volumen real y preguntas que el SQL no resuelva. Hasta entonces, un LLM consultando tu API da mejores resultados y menos riesgo de alucinar cifras.
3. **Pipeline de datos:** vistas anonimizadas, sin placa ni identificadores personales, solo para usuarios con consentimiento.
4. **Calidad antes que cantidad:** validaciones (odómetro nunca decrece, montos dentro de rangos plausibles, categorías obligatorias) para que la data sirva.

## 10. Riesgos y preguntas abiertas

- **Arranque en frío del comparador:** sin muchos usuarios no hay benchmarks. Mitigación: sembrar con datos públicos (precios de repuestos, manuales de mantenimiento por modelo) y mostrar rangos solo con muestra suficiente.
- **Adopción:** registrar gastos es un hábito. Considerar recordatorios suaves, captura por foto de factura y, en Fase 2, lectura automática (OCR).
- **Privacidad y legal:** política de tratamiento de datos, consentimiento claro, anonimización.
- **Confianza en el historial compartido:** un historial autodeclarado puede manipularse. Idea futura: marcar registros con factura adjunta o validados por taller como más confiables.
- **Preguntas para definir antes de codificar:**
  - ¿Empiezas solo en Colombia? (afecta SOAT, tecnomecánica, pico y placa, moneda)
  - ¿Los ingresos son un registro simple o necesitas manejar conductores y repartos de ganancia?
  - ¿Modelo de negocio: gratis con datos como activo, suscripción para flotas, o ambos?
  - ¿Quién carga el catálogo de vehículos inicial?
  - ¿Cómo se captura el consentimiento Ley 1581 con Clerk (metadata vs pantalla propia)?

## 11. Verificación de identidad y de vehículo (Fase 3)

La verificación convierte datos autodeclarados en datos confiables: el usuario sube la foto de su cédula y de la tarjeta de propiedad, el sistema extrae los campos y los cruza entre sí. Es lo que respalda las insignias de identidad verificada y vehículo verificado en la hoja de vida pública.

**Flujo**

1. El usuario da consentimiento explícito para tratar sus documentos.
2. Sube la cédula (frente y reverso) y, si el proveedor lo ofrece, una selfie con prueba de vida para compararla con la foto del documento.
3. El OCR extrae nombre, número de documento y fecha de nacimiento, con un puntaje de confianza por campo.
4. Sube la tarjeta de propiedad; el OCR extrae placa, marca, línea, modelo, clase, servicio, combustible, cilindraje, número de motor, VIN y chasis, ciudad de matrícula, fecha de matrícula, propietario y limitaciones a la propiedad.
5. Reglas de cruce: el nombre y el documento del propietario en la tarjeta coinciden con la cédula, la placa no está ya verificada por otro usuario, y la clase y el servicio coinciden con lo declarado.
6. Resultado: verificado, rechazado o revisión manual (confianza baja o datos que no cuadran). Una persona atiende la cola de revisión manual.
7. Los datos extraídos corrigen los declarados y el vehículo queda con su estado de verificación.

**Construir o comprar:** el OCR y la prueba de vida conviene comprarlos a un proveedor especializado en verificación de identidad en lugar de construirlos, porque detectar fraude (foto de una pantalla, documentos alterados) es difícil. Se cotiza antes de la Fase 3 y la integración queda detrás de una interfaz.

**Datos y tablas**

- **identity\_verifications**: id, user\_id, estado, proveedor, referencia externa, campos extraídos (JSON), confianza, verified\_at.
- **vehicle\_verifications**: id, vehicle\_id, user\_id, estado, campos extraídos (JSON), confianza, resultado del cruce, limitaciones detectadas, verified\_at.
- **verification\_documents**: id, tipo, referencia al archivo cifrado, hash, retención hasta, eliminado\_en.

**Privacidad y seguridad:** son datos sensibles y la imagen del rostro es un dato biométrico. Se necesita consentimiento expreso (Ley 1581), cifrado en reposo, acceso restringido con registro de quién consulta, y borrar las imágenes después de verificar, conservando solo los campos extraídos y un hash. Conviene revisarlo con un abogado antes de lanzar.

**Casos borde por decidir**

- Los taxis y vehículos de flota suelen estar matriculados a nombre de una empresa o cooperativa y no de la persona. La regla de un carro, un propietario se mantiene, pero el propietario puede ser persona natural o jurídica, y hay que definir cómo se acredita que el usuario administra ese vehículo.
- Si la tarjeta muestra una prenda o limitación a la propiedad, se muestra como alerta en la hoja de vida y no como rechazo.
- Cuando cambia el propietario, la verificación del vehículo se reinicia con el nuevo dueño y el historial de mantenimientos se conserva.
