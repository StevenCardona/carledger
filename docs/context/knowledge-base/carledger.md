# CarLedger — Domain knowledge

Fuente única de producto: qué es CarLedger, para quién, reglas de negocio, entidades, cálculos, flujos, límites y copy de referencia. Normativa colombiana en detalle: [`colombia-normativa.md`](colombia-normativa.md).

**Diseño:** [`../../design/DESIGN.md`](../../design/DESIGN.md) · board [`../../design/design-system.png`](../../design/design-system.png)

No inventar reglas, tarifas, pantallas ni integraciones fuera de este documento. Dato desconocido → `[por confirmar]` y preguntar. Este documento reemplaza al diseño anterior (v2.0, octubre 2026): el alcance se reinició el 2026-12-19.

---

## 1. Visión

**CarLedger es la hoja de vida y la contabilidad de los vehículos de una persona o de un pequeño negocio en Colombia.** Le responde al dueño, de cada vehículo y de todos juntos:

1. **¿Cuánto me cuesta tenerlo?** — la parte legal (SOAT, revisión técnico-mecánica, impuesto, pólizas, tarjeta de operación…) prorrateada al mes, aunque el vehículo esté quieto.
2. **¿Cuánto me cuesta usarlo?** — combustible, mantenimiento, peajes, parqueadero, administración…
3. **¿Cuánto me deja?** — cuotas de los conductores, viajes, fletes, alquileres: ingresos − gastos = lo que te queda al mes, y quién te debe.
4. **¿Qué me toca y cuándo?** — vencimientos legales y mantenimientos por fecha o por kilometraje, con fecha estimada según cómo lo usa.
5. **¿Qué le han hecho?** — historial de mantenimientos con taller, qué se hizo, cuánto costó y cuánto tardó.
6. **¿Quién lo maneja?** — conductores y ayudantes asignados, con historial y licencias al día.
7. **¿Cuánto vale hoy?** — valor contable estimado según la compra y la depreciación.

Las reglas legales cambian por **ciudad de matrícula**, por **tipo de vehículo**, por **servicio** (particular o público), por **modalidad** (taxi, escolar, carga…) y por año. La app las conoce como **datos versionados**, no como código (§6).

## 2. Para quién

Una cuenta = un usuario (el dueño o quien administra). Todos los datos se filtran por ese usuario; un recurso ajeno responde **404**. Sin roles ni varios usuarios por cuenta en v1.

| Perfil de referencia | Qué necesita |
| --- | --- |
| Una persona con una moto | Vencimientos, gasolina al mes, cambio de aceite a tiempo |
| Un papá con un carro particular, quieto buena parte del tiempo | Cuánto cuesta solo tenerlo; no pagar multas por vencimientos |
| Alguien con 2 camionetas, una en plataforma | Comparar costos entre vehículos y talleres; cuánto deja la de plataforma |
| Un suegro con 3 taxis | La cuota diaria de cada conductor, qué días no pagó, gastos, cuánto le queda |
| Una señora con 2 busetas de ruta escolar | Pagos mensuales de los colegios, documentos del servicio especial, conductores con licencia C2 |
| Un pequeño negocio de alquiler de carros | Alquileres por días por vehículo, ocupación, costo de cada carro |
| Un jefe de logística con 5 volquetas | Conductores y ayudantes por vehículo, historial, licencias al día, costo por km, fletes |

**Muchos usuarios son personas mayores** o no se llevan bien con la tecnología, tanto dueños como conductores. La simplicidad y la ayuda no son un detalle: son el requisito principal (§3, §16.1).

**Solo Colombia.** Pensado para personas de estratos 1 a 4 y pequeños negocios con unos pocos vehículos o una flota mediana (referencia: hasta unos 30 vehículos). No es para empresas grandes ni flotas en varios países.

### 2.1 La realidad: informalidad y modelos de negocio

En Colombia buena parte del negocio con vehículos es **informal**. La app lo acepta tal cual, sin pedir contratos, facturas ni empresas:

- Los acuerdos son **de palabra**; se paga en efectivo, Nequi o Daviplata; los pagos parciales y los atrasos son normales.
- Los conductores cambian seguido; muchos alquileres son por días a personas distintas.
- El mantenimiento lo hace "el mecánico de confianza", muchas veces sin factura.
- Es común que el vehículo **siga a nombre del dueño anterior** (sin traspaso), de un familiar o de una empresa.
- Se habla con palabras propias: la **entrega** o el **diario** (cuota del conductor), el **producido**, el **rodamiento** (lo que se paga a la empresa afiliadora), el **pase** (licencia), los **papeles**.

Modelos de negocio que la app debe soportar (cómo se registran: §7.3):

| Modelo | Cómo funciona | Cómo se registra |
| --- | --- | --- |
| Cuota fija del conductor ("la entrega", "el diario") | Taxi, moto o carro de plataforma, buseta: el conductor entrega un valor fijo al día o a la semana y se queda con el resto | Cuota fija que te pagan, diaria o semanal |
| Producido variable | El dueño maneja, o el conductor entrega lo que hizo en el día | Ingreso puntual por día |
| Conductor a porcentaje | El conductor se queda con un % del producido | Ingreso puntual (producido) + gasto "Pago al conductor" |
| Alquiler con opción de compra ("trabajarla para quedarse con ella") | Muy común en motos: el conductor paga cuota diaria o semanal y al terminar el vehículo queda para él | Cuota fija que te pagan con fecha final o valor total; al terminar, el vehículo se marca vendido |
| Alquiler sin conductor por días | Carro particular alquilado a distintas personas, o un pequeño negocio de renta | Ingreso puntual "alquiler" con desde–hasta; quien alquila puede ser el cliente genérico (§9) |
| Préstamo ocasional | El carro personal se le presta a alguien que deja algo de plata | Ingreso puntual |
| Ruta escolar o empresarial | El colegio, la empresa o cada padre de familia paga cada mes | Una cuota fija mensual por cada cliente que paga |
| Viajes y turismo | Se cobra por viaje | Ingreso puntual "viaje" |
| Carga: fletes y alquiler por día u hora | Camión o volqueta por viaje, o alquilada con conductor por días u horas a una obra | Ingreso puntual "flete" o cuota fija si hay contrato |
| Vehículo afiliado a una empresa | El dueño paga rodamiento o administración mensual | Cuota fija que pagas (§7.3) |
| Vehículo financiado | Cuota mensual del crédito | Cuota fija que pagas |

## 3. Principios de producto

1. **Simple primero.** Máximo **3 campos obligatorios** por formulario de registro; el resto es opcional y queda a la vista, marcado "(opcional)"; lo obligatorio lleva `*` (D-40). Valores por defecto inteligentes (fecha = hoy, kilometraje = último conocido, conductor = el asignado).
2. **La tarjeta manda.** Un vehículo solo se crea si sus datos coinciden con la foto de su tarjeta de propiedad, que es obligatoria (§5). La IA llena el formulario para que coincidir sea fácil.
3. **Lo normal no se registra; solo la excepción.** Si un conductor paga una cuota diaria fija o tú pagas un rodamiento mensual, la app lo da por pagado; solo se anota lo que salió distinto (§7.3).
4. **La app enseña.** Un ícono ⓘ junto a todo lo que pueda confundir, en toda la app, consejos útiles y una página de Ayuda; nadie debería necesitar que le expliquen (§16.1).
5. **El servidor decide.** Cálculos, reglas legales y alertas viven en el backend; el frontend solo muestra.
6. **La normativa son datos.** Tarifas, periodicidades, requisitos y tasas de depreciación son reglas versionadas con fuente y vigencia (§6.2). Cambiar una regla no exige cambiar código ni base de datos, y **nunca reescribe el pasado** (§6.4).
7. **Estimado se dice estimado.** Todo valor que no venga de un registro del usuario lleva la etiqueta "Estimado" y su fuente. Lo que registra el usuario siempre gana sobre lo estimado.
8. **Nada se borra del historial.** Vehículos vendidos, conductores inactivos, cuotas fijas terminadas y asignaciones cerradas se conservan; borrar es *soft delete*.
9. **Que dé gusto usarla.** Cercana, alegre y clara, como hablaría un amigo que sabe de carros (§14). Nunca rígida ni de formulario de oficina.
10. **Un concepto, un nombre.** Glosario único (§14).

## 4. Vehículos

### 4.1 Tipos de vehículo (catálogo cerrado en v1)

El usuario elige un **tipo** con nombre de todos los días. Cada tipo corresponde a una o varias **clases** de la tarjeta de propiedad (RUNT) y a un **grupo** usado por reglas, mantenimiento y rangos de consumo.

| Grupo | Tipo (lo que ve el usuario) | Clases RUNT | Licencia particular / pública |
| --- | --- | --- | --- |
| `moto` | Moto | Motocicleta | A1 (≤ 125 cc) o A2 (> 125 cc) / — |
| `moto` | Motocarro | Motocarro | B1 / C1 `[por confirmar]` |
| `liviano` | Carro (automóvil) | Automóvil | B1 / C1 |
| `liviano` | Camioneta o campero | Camioneta, Campero | B1 / C1 |
| `liviano` | Taxi | Automóvil (servicio público) | — / C1 |
| `pasajeros` | Van o microbús | Microbús | B1 / C1 |
| `pasajeros` | Buseta | Buseta | B2 / C2 |
| `pasajeros` | Bus | Bus | B2 / C2 |
| `carga` | Camión pequeño o mediano (rígido de 2 ejes: furgón, estacas, NHR, turbo) | Camión | B2 / C2 |
| `carga` | Camión doble troque (rígido de 3 ejes) | Camión | B2 / C2 |
| `carga` | Volqueta (sencilla o doble troque) | Volqueta | B2 / C2 |

**Fuera de v1:** tractocamiones, mulas y cualquier vehículo articulado (licencias B3/C3), maquinaria, vehículos agrícolas, ciclomotores, cuatrimotos, mototriciclos, chivas, servicio mixto, oficial y diplomático. Si la tarjeta leída es de una clase fuera de v1, la app lo dice con amabilidad y no la registra.

### 4.2 Servicio y modalidad (lo que hace el vehículo)

**Servicio** es el legal, el que dice la tarjeta: **Particular** o **Público**. **Modalidad** es a qué se dedica; la elige el usuario de una lista que depende del tipo y del servicio. Servicio + modalidad + tipo + ciudad deciden qué obligaciones aplican (§6), qué datos extra se piden y qué forma de ingreso se sugiere (§7.3).

| Servicio | Modalidad | Tipos que la permiten | Datos extra que se piden (opcionales) | Ingreso típico |
| --- | --- | --- | --- | --- |
| Particular | **Uso personal o familiar** | Todos | — | Ninguno (o un préstamo ocasional) |
| Particular | **Plataforma de transporte** (Uber, DiDi, inDrive…) | Carro, camioneta, moto | Plataformas en que trabaja | Cuota del conductor o producido |
| Particular | **Domicilios o reparto** | Moto, motocarro, carro, camioneta | Plataformas | Cuota del conductor o producido |
| Particular | **Alquiler sin conductor** | Moto, carro, camioneta, van | — | Alquiler por días |
| Particular | **Carga propia** (lleva la mercancía de su negocio) | Camioneta, camión, volqueta, motocarro | — | Ninguno o fletes |
| Público | **Taxi** | Taxi | Empresa afiliadora, número interno, tarjeta de operación | Cuota diaria del conductor |
| Público | **Colectivo urbano** (rutas de la ciudad) | Van, buseta, bus | Empresa, ruta, número interno, tarjeta de operación | Cuota o producido |
| Público | **Intermunicipal** (pasajeros por carretera) | Van, buseta, bus | Empresa, tarjeta de operación | Producido o cuota |
| Público | **Especial: escolar** | Van, buseta, bus | Empresa, tarjeta de operación, colegio(s) | Contrato mensual con el cliente |
| Público | **Especial: empresarial** (trabajadores) | Van, buseta, bus | Empresa, tarjeta de operación, cliente | Contrato mensual con el cliente |
| Público | **Especial: turismo** | Van, buseta, bus | Empresa, tarjeta de operación | Viaje |
| Público | **Carga** | Camioneta, camión, volqueta | Empresa de transporte (si aplica) | Flete o contrato |

Notas:

- La app **no juzga** la legalidad de una modalidad (p. ej. plataformas, que no tienen ley específica vigente; ver normativa §13). Solo aplica las obligaciones que correspondan a su servicio.
- Un vehículo tiene una modalidad a la vez; si cambia (el taxi pasa a particular, la buseta deja la ruta escolar), se registra el cambio con fecha y la historia conserva la anterior.
- **Uso** para los indicadores: modalidad "Uso personal" = **Personal**; cualquier otra = **Negocio** (§10).

### 4.3 Datos del vehículo

| Dato | Obligatorio al crear | Fuente típica |
| --- | --- | --- |
| Placa | Sí | Foto / usuario |
| Tipo y servicio | Sí | Foto / usuario |
| Marca, línea y modelo (año) | Sí | Foto / catálogo con autocompletado; "No lo encuentro" permite texto libre |
| Ciudad de matrícula (organismo de tránsito) | Sí | Foto / usuario — **determina las reglas legales** |
| Modalidad | Sí (por defecto "Uso personal" si es particular) | Usuario |
| Kilometraje actual | Sí | Usuario |
| Combustible | No (por defecto según catálogo, o Gasolina) | Foto |
| Cilindraje, color, carrocería, capacidad (pasajeros o toneladas), número de ejes | No | Foto |
| VIN, número de motor, número de chasis, número de licencia de tránsito | No | Foto |
| Fecha de matrícula | No, pero necesaria para la primera técnico-mecánica y la vida útil | Foto |
| Fecha y precio de compra | No, necesarios para la depreciación | Usuario |
| Avalúo (base del impuesto) | No | Usuario (sale en el recibo del impuesto) |
| Datos de la modalidad (§4.2) | No | Usuario |
| Fotos del vehículo (hasta 5, una de portada) | No | Usuario; se guardan cifradas y solo las ve el dueño |

La pantalla de alta pide solo lo obligatorio que la foto no haya llenado. El resto se completa después. La tarjeta "Completa tu ficha" sugiere los datos que faltan y que mejoran los cálculos (vencimiento del SOAT, precio y fecha de compra, avalúo).

### 4.4 Estados

`active` (un vehículo solo se crea ya verificado con su tarjeta, §5.2; no hay borradores) · `sold` (con fecha y precio de venta opcional) · `inactive` (ya no lo tengo / lo creé por error). Un vehículo vendido o inactivo sale de los totales desde esa fecha y conserva todo su historial. La placa es única entre los vehículos activos de la cuenta.

### 4.5 Kilometraje

El kilometraje sale de lecturas: tanqueos, mantenimientos, gastos con km, ingresos con km y actualizaciones manuales ("¿Cuántos km tiene hoy?"). **No regresión:** una lectura menor que la última conocida se rechaza, salvo una corrección explícita (cambio de tablero) que queda registrada.

### 4.6 Qué se puede cambiar después

- **Datos de la tarjeta** (placa, tipo y clase, servicio, marca, línea, modelo, ciudad de matrícula, combustible, cilindraje, color, carrocería, capacidad, ejes, VIN, números de motor, chasis y licencia de tránsito, fecha de matrícula, propietario y "¿a tu nombre?"): **solo cambian con una tarjeta nueva**, que se lee y se verifica igual que al crear (§5.2). La anterior queda en el historial.
- **Se editan cuando quieras:** a qué se dedica y sus datos (con fecha desde; la anterior queda en la historia, §4.2), fecha y precio de compra, avalúo y fotos.
- **Kilometraje:** solo con una lectura nueva (§4.5), nunca editando una anterior.
- **Vender o quitar** (§4.4): desde el menú "⋯" del vehículo, con confirmación. **[por definir]** El 2026-12-22 el usuario lo replanteó como **traspaso** a otro usuario registrado, sin borrar nunca el vehículo ni su historial ([`future/README.md` §9](../future/README.md#9-ownership-transfer)); no está en v1.

## 5. Documentos con foto

### 5.1 Qué documentos

Cada documento se sube **frente y reverso**, en foto (JPG, PNG, WebP) o PDF de 1–2 páginas; máximo 10 MB por archivo `[límites a confirmar tras el spike]`.

| Documento | De quién | ¿Obligatorio? | Para qué |
| --- | --- | --- | --- |
| Tarjeta de propiedad (licencia de tránsito) | Vehículo | **Sí**, para crear el vehículo | Llenar la ficha y verificar que los datos son reales |
| Cédula de ciudadanía | El usuario (dueño de la cuenta) | **Sí**, cuando registra un vehículo que está a su nombre | Verificar que el vehículo es suyo |
| Cédula **o** licencia de conducción (una de las dos basta) | Conductor o ayudante | No (recomendado) | Identificarlo fácil; con la licencia, también categorías y vencimiento |

### 5.2 Registrar un vehículo: la tarjeta es obligatoria y tiene que coincidir

1. "Agregar vehículo" → la app pide la **foto de la tarjeta** (frente y reverso) y explica por qué ("Así tus cálculos salen con los datos reales de tu vehículo").
2. La IA lee la tarjeta y **llena el formulario**. Lo que la IA leyó **queda fijo** (no se puede editar); lo que no pudo leer queda editable. El usuario completa además lo que la tarjeta nunca trae (kilometraje, a qué se dedica). Si la tarjeta es de una clase fuera de v1, la app lo dice en este paso.
3. **Verificación:** el servidor compara el formulario con la lectura de la tarjeta, campo por campo. Campos que **deben coincidir**: placa, clase, servicio, marca, línea, modelo (año) y, si la tarjeta lo trae legible, cilindraje y combustible. La lista vive en `rules/vehicle-types.json` (§6.2) para poder ajustarla.
4. **Mientras haya una diferencia, el vehículo no se crea.** La app muestra cada diferencia con amabilidad ("En la tarjeta dice modelo 2019 y tú escribiste 2018") y ofrece dos salidas: **corregir el dato** o **tomar otra foto** (si la IA leyó mal por luz o enfoque). No existe "guardar de todos modos".
5. **¿Está a tu nombre?** La app pregunta: "¿Este vehículo está a tu nombre?"
   - **Sí** → el propietario que aparece en la tarjeta (nombre y número de documento) debe coincidir con **tu cédula**. La cédula se pide una sola vez (queda en tu perfil) y se compara con cada tarjeta que digas que está a tu nombre.
   - **No** (está a nombre de un familiar, de una empresa o del dueño anterior porque falta el traspaso; muy común) → se registra igual, con la tarjeta verificada, y el vehículo queda marcado "A nombre de otra persona". La app da un consejo amable sobre el traspaso, sin bloquear.
6. Si la lectura no está disponible (IA caída o lenta), la app lo dice y el usuario vuelve a intentarlo; **no hay borradores**: el vehículo se crea o no se crea. Si la IA no pudo leer alguno de los campos que deben coincidir, el usuario toma otra foto.

**Riesgo conocido:** si la IA lee mal un campo de forma repetida, el usuario quedaría bloqueado. Por eso el spike BC-02 mide la precisión por campo; **solo entran en la lista de "deben coincidir" los campos que la IA lee de forma confiable**, y "tomar otra foto" siempre está a un toque.

### 5.3 Conductores y ayudantes

- Al crear una persona, la app sugiere subir su **cédula o su licencia** (cualquiera de las dos). Es opcional.
- La IA lee el documento y llena nombre, tipo y número de documento; con la licencia, además, número, categorías y vencimientos.
- Si el usuario escribió los datos antes, el servidor compara y muestra las diferencias; aquí **no bloquea** (la persona puede guardarse igual), porque el documento es opcional.

### 5.4 Campos que se leen

- **Tarjeta de propiedad:** placa, marca, línea, modelo, cilindraje, color, servicio, clase, carrocería, combustible, capacidad, número de motor, VIN, número de serie, número de chasis, fecha de matrícula, organismo de tránsito, número de licencia de tránsito, **nombre y documento del propietario** (solo para la verificación del paso 5).
- **Cédula:** nombre completo, número de documento, fecha de nacimiento (para la vigencia de licencias según la edad).
- **Licencia de conducción:** nombre, tipo y número de documento, número de licencia, categorías con su servicio y vencimiento de cada una, organismo de tránsito.

### 5.5 Guardado, historial y cifrado

- Todos los documentos se guardan **cifrados** y son privados: solo el dueño de la cuenta los ve, por un endpoint autenticado. Los datos sensibles leídos (números de documento, nombres de propietarios, fechas de nacimiento) también se guardan **cifrados en la base de datos** (ver `security.md`).
- Subir una tarjeta, cédula o licencia nueva **no borra la anterior**: queda en el historial del vehículo o de la persona con su fecha. La vigente es la última.
- Las imágenes nunca aparecen en logs ni se comparten, salvo con el proveedor de IA en el momento de leerlas (§13).

## 6. Normativa y costos legales

### 6.1 Obligaciones

Una **obligación** es algo legal que el vehículo (o el conductor) debe tener al día, con costo, vencimiento o ambos. En pantalla se llama **documento** (pestaña Documentos del vehículo). Cuáles aplican lo decide el motor de reglas según tipo, servicio, modalidad, ciudad de matrícula, combustible, cilindraje y antigüedad.

| Obligación | Aplica a | Costo | Vencimiento |
| --- | --- | --- | --- |
| SOAT | Todos | Tarifa por categoría (Superfinanciera) | 1 año desde la compra |
| Revisión técnico-mecánica y de gases (RTM) | Todos, según antigüedad | Tarifa del CDA | Primera a los 2 o 5 años según servicio y tipo; luego anual |
| Impuesto vehicular | Particulares (motos > 125 cc incluidas) | % del avalúo, por departamento | Calendario del departamento/distrito |
| Impuesto de circulación y tránsito | Públicos, solo en municipios que lo cobran (p. ej. Medellín) | Tarifa municipal | Anual |
| Semaforización | Solo en municipios que la cobran (p. ej. Bogotá) | Fijo (SMDLV) | Anual |
| Pólizas de responsabilidad civil contractual y extracontractual | Público de pasajeros (taxi, colectivo, intermunicipal, especial) | Prima | Anual |
| Tarjeta de operación | Público de pasajeros | Trámite | Taxis 2 años; otras modalidades `[por confirmar]` |
| Revisión o mantenimiento preventivo | Público de pasajeros (según modalidad) | Del taller | `[por confirmar periodicidad]` |
| Vida útil del vehículo | Colectivo (y escolar) | — (fecha límite para reponerlo) | Según año de matrícula |
| Extintor (recarga) | Todos los que lo deben portar | Del proveedor | Recomendación anual |
| Licencia de conducción | Cada conductor | Trámite | Según edad y servicio |
| Pico y placa | Según ciudad, tipo y modalidad | — (restricción, no costo) | Rotación vigente |

Matriz por modalidad, base legal, fuentes y lo que falta verificar: [`colombia-normativa.md`](colombia-normativa.md).

### 6.2 Reglas como datos (dónde viven y por qué)

**Decisión:** las reglas viven en **archivos JSON del repositorio** (`backend/src/CarLedger.WebApi/rules/`), con un **JSON Schema** que los valida, y se cargan al arrancar el API. No en tablas de la base de datos ni en el frontend.

Por qué:

- **Las mantiene un agente de IA o una persona sin pantallas nuevas:** son texto legible, con la fuente al lado de cada valor; el usuario final nunca las llena.
- **Cada cambio queda revisado** (diff, commit, fecha) y probado con casos de prueba por ciudad antes de llegar a producción.
- **Actualizar no exige código ni migraciones:** se edita el JSON, pasan los tests y se reinicia el API.
- Una tabla de base de datos solo valdría la pena si alguien no técnico tuviera que editarlas desde una pantalla: eso está en ideas futuras.

Archivos:

| Archivo | Contiene |
| --- | --- |
| `rules/reference-values.json` | SMMLV, SMDLV y UVT por año |
| `rules/vehicle-types.json` | Tipos de §4.1, clases RUNT, grupos, modalidades permitidas, datos extra por modalidad, licencia requerida, campos de la tarjeta que deben coincidir (§5.2) |
| `rules/national.json` | SOAT, RTM, licencias, pólizas y tarjeta de operación por modalidad, vida útil, extintor |
| `rules/departments/<código DANE>.json` | Impuesto vehicular: tarifas, rangos, calendario, descuentos |
| `rules/municipalities/<código DANE>.json` | Semaforización, impuesto de circulación y tránsito, pico y placa |
| `rules/depreciation.json` | Método y tasas de depreciación por grupo (§10) |
| `rules/maintenance.json` | Intervalos de referencia por grupo (§8) |

Cada regla tiene: `id` estable; tipo de obligación; **jurisdicción** (nacional, departamento o municipio por código DANE); filtros (tipo o grupo, servicio, modalidad, combustible, rango de cilindraje, de antigüedad o de modelo, de avalúo); efecto (periodicidad, primer vencimiento desde la matrícula, monto en COP, en múltiplos de SMDLV/SMMLV/UVT o % de una base); **vigencia** `validFrom`/`validTo`; **fuente** (norma y enlace) y `verifiedOn`.

- Gana la regla más específica: municipio > departamento > nacional. Sin regla aplicable → "Sin datos para tu ciudad"; nunca se inventa un valor.
- La jurisdicción del vehículo sale de su **ciudad de matrícula**. Un carro de Medellín sigue las reglas de Medellín y Antioquia; una moto de Barranquilla, las de Barranquilla y Atlántico.
- Valores con `[por confirmar]` en la normativa **no se cargan**.

### 6.3 Costo legal mensual

Por obligación: **costo anual** = lo último que el usuario pagó en los últimos 12 meses; si no hay, el estimado de la regla vigente; si no hay regla, "Sin datos". **Costo legal mensual** = suma de costos anuales ÷ 12, redondeado a miles. Cuando el usuario registra un pago (gasto con concepto SOAT, RTM, impuesto…), la obligación toma ese monto y su siguiente vencimiento.

### 6.4 Cuando la normativa cambia

1. Se actualiza [`colombia-normativa.md`](colombia-normativa.md) con la fuente.
2. En el JSON se **cierra** la regla vieja (`validTo`) y se **agrega** una nueva con su `validFrom`. Nunca se edita el valor de una regla ya vigente en el pasado.
3. Tests por ciudad → reinicio del API.

Efecto en los datos: **lo registrado no cambia.** Un pago guarda su monto real y el `id` de la regla con que se estimó; un vencimiento ya calculado tras un pago se conserva. Desde la fecha de vigencia, los estimados y los nuevos vencimientos usan la regla nueva. Ejemplo: la tarjeta de operación de taxi pasó de 1 a 2 años (Decreto 1001 de 2026); las renovadas antes siguen venciendo al año, las renovadas después a los dos.

## 7. Uso: gastos, tanqueos e ingresos

### 7.1 Movimientos

| Movimiento | Campos obligatorios | Opcionales |
| --- | --- | --- |
| **Tanqueo** | ¿Cuánto pagaste?, ¿Cuánto echaste? (galones, m³ de GNV o kWh), kilometraje | ¿Llenaste el tanque? (por defecto Sí), fecha, estación, foto del recibo, conductor |
| **Gasto** | ¿Qué fue? (concepto), ¿Cuánto fue? | Fecha, kilometraje, proveedor, nota, foto o factura, conductor |
| **Ingreso puntual** | ¿Cuánto te entró?, ¿De qué fue? | Fecha, conductor o cliente, km, nota; para alquiler: desde–hasta |

El **mantenimiento** se registra con su propio formulario (§8) y también cuenta como gasto. Lo que se repite (ingresos y gastos) se configura como **cuota fija** (§7.3).

### 7.2 Categorías y conceptos de gasto

| Categoría | Conceptos |
| --- | --- |
| Documentos e impuestos | SOAT, Técnico-mecánica, Impuesto vehicular, Impuesto de circulación y tránsito, Semaforización, Pólizas de responsabilidad civil, Tarjeta de operación, Licencia de conducción, Otro trámite |
| Combustible | Solo por tanqueo (nunca como gasto) |
| Mantenimiento | Solo por registro de mantenimiento |
| Seguros | Seguro todo riesgo u otro voluntario |
| Operación | Peajes, Parqueadero, Lavado, Administración o rodamiento (empresa afiliadora), GPS, Comisión de plataforma, Pago al conductor, Accesorios |
| Financiación | Cuota del crédito o leasing |
| Multas | Comparendo |
| Otros | Otro gasto (con descripción obligatoria) |

Llantas, batería y similares son mantenimiento (§8). El servidor deriva la categoría del concepto. Los textos vienen del catálogo de la API.

### 7.3 Cuotas fijas: lo que te pagan y lo que pagas

Muchos ingresos y gastos son **fijos y se repiten**: la entrega diaria del taxista, la semana de la moto de plataforma, la mensualidad del colegio por la ruta, el rodamiento a la empresa, la cuota del crédito, el parqueadero del mes. Cada quien maneja su negocio a su manera, así que el usuario **configura sus cuotas una vez** y la app las lleva sola.

**Cuota fija** (por vehículo):

| Campo | Obligatorio | Ejemplo |
| --- | --- | --- |
| ¿Te pagan o pagas? | Sí | Te pagan (ingreso) · Pagas (gasto) |
| ¿Quién? | Sí | Te pagan: un conductor, un cliente con nombre ("Colegio San José") o el cliente genérico (§9). Pagas: a quién ("Cootaxi", "Banco") |
| ¿Por qué? | Sí si pagas (concepto de gasto §7.2) | Rodamiento, Cuota del crédito, Parqueadero |
| ¿Cuánto? | Sí | $90.000 |
| ¿Cada cuánto? | Sí | Diario · Semanal · Quincenal · Mensual |
| Días que aplica (si es diario) | No (lunes a sábado) | Lunes a sábado; "no cobrar el día de pico y placa" |
| Desde / hasta | Desde = hoy; hasta vacío = vigente | |
| Total o número de cuotas | No | Alquiler con opción de compra: 300 cuotas; crédito: 48 cuotas |

- **Cada cuota se da por pagada** en su fecha sin que el usuario haga nada.
- El usuario **solo registra la excepción**, en un toque desde la cuota o desde Pendientes:
  - **No se pagó** → queda **debiendo** esa cuota (te deben o debes).
  - **Se pagó una parte** → monto; la diferencia queda debiendo.
  - **No aplica** (descanso, vehículo en el taller, festivo, mes sin ruta) → no se debe nada ese periodo.
  - **Abono** → pago de lo que se debía; baja la deuda.
  - **Perdonar la deuda** → queda registrado, la deuda sale del saldo.
- **Saldo** = cuotas que aplican − lo pagado. La app muestra "Carlos te debe $180.000 (2 días)" o "Le debes $250.000 a Cootaxi (1 mes)", con el historial periodo por periodo.
- Una cuota se puede **pausar**, **cambiar de monto** (desde una fecha; lo anterior se conserva) o **terminar**. Al cambiar de conductor se termina la cuota y se crea otra; la deuda del anterior sigue visible hasta que se salde o se perdone.
- Cuando una cuota con total llega a su última cuota, la app avisa ("Ya va en la cuota 300 de 300"); en el alquiler con opción de compra sugiere marcar el vehículo como vendido.
- Un vehículo puede tener varias cuotas vigentes (taxi con conductor principal y relevo; ruta escolar con un cliente por colegio).

**Ingreso puntual** (lo que no es cuota): producido del día, viaje o flete, alquiler por días (desde–hasta, a quién), préstamo ocasional, otro. **Gasto puntual**: §7.1.

**Qué se sugiere según la modalidad** (el usuario lo cambia): taxi, plataforma, reparto y colectivo → cuota diaria o semanal del conductor; escolar y empresarial → cuota mensual por cliente; turismo, carga e intermunicipal → ingresos puntuales; alquiler sin conductor → alquiler por días; uso personal → nada. Si es servicio público, sugiere también la cuota que pagas de rodamiento.

**En los cálculos** (§10) cuenta lo **pagado de verdad** (cuotas dadas por pagadas + pagos parciales + abonos + movimientos puntuales). Lo que te deben y lo que debes se muestran aparte, nunca sumados como si ya hubieran pasado.

## 8. Mantenimiento

### 8.1 Registro de un mantenimiento

| Campo | Obligatorio |
| --- | --- |
| ¿Qué se le hizo? (uno o varios tipos del catálogo; "Otro" con texto) | Sí |
| ¿Cuánto costó? (total) | Sí |
| Kilometraje | Sí (por defecto el último conocido) |
| Fecha | No (hoy) |
| Taller o lugar | No (autocompletado con los talleres que ya usó) |
| Detalle de costo: repuestos y mano de obra | No |
| ¿Cuánto tardó? (horas o días en el taller) | No |
| ¿Fue por una falla? (preventivo / correctivo) | No (preventivo) |
| Nota, foto o factura | No |

**Catálogo de tipos** (con intervalo de referencia por grupo en `rules/maintenance.json`): cambio de aceite y filtro, filtro de aire, filtro de combustible, frenos, llantas, rotación de llantas, alineación y balanceo, batería, correa de distribución, kit de arrastre (moto), bujías, refrigerante, embrague, suspensión, sincronización, aire acondicionado, sistema eléctrico, latonería y pintura, revisión general, otro. Los intervalos son de referencia, con la nota "Revisa el manual de tu vehículo" `[por confirmar valores por grupo]`.

### 8.2 Plan y proyecciones

- Cada vehículo tiene un **plan** que nace de los intervalos de referencia de su grupo; el usuario puede ajustar cada intervalo (km, meses o ambos) o quitar ítems.
- El **próximo mantenimiento** de cada ítem = último realizado + intervalo (en km y/o meses). Sin registro previo: "¿Cuándo fue el último?" (opcional); si no lo sabe, se cuenta desde hoy.
- **Proyección por uso:** km por día = promedio de las lecturas de los últimos 90 días (mínimo 2 lecturas separadas al menos 14 días `[por confirmar]`). Fecha estimada = hoy + km restantes ÷ km por día. Con fecha y km, vale lo que ocurra primero.
- Mensaje: "Cambio de aceite: te quedan 300 km (más o menos el 12 de marzo)". Sin datos suficientes de uso, solo se muestran los km restantes.

### 8.3 Talleres

- Cada cuenta tiene su lista privada de talleres y lugares (nombre normalizado sin tildes ni mayúsculas para no duplicar: "taller perez" = "Taller Pérez") con ciudad opcional.
- **Comparación:** para un mismo tipo de mantenimiento, si hay registros en al menos dos talleres y la diferencia del último precio es ≥ 15 % `[por confirmar]`, se muestra: "El último cambio de aceite en Taller A te salió $40.000 más caro que en Taller B".

## 9. Conductores y ayudantes

- **Persona:** nombre completo (obligatorio), tipo y número de documento (único por cuenta), teléfono, rol habitual (Conductor o Ayudante), licencia (número, categorías con su vencimiento), cédula o licencia en foto (opcional, §5.3), nota, estado **Activo / Inactivo**.
- **Cliente genérico:** cada cuenta trae una persona fija **"Cliente ocasional"** que no se puede borrar ni inhabilitar. Se usa cuando no vale la pena registrar a alguien: el carro que se alquila cada día a una persona distinta, el préstamo de un fin de semana, el viaje de un cliente que no vuelve. Si un cliente se vuelve frecuente, se crea como persona propia.
- **Asignación:** vehículo, persona, rol en ese vehículo (Conductor principal, Conductor de relevo, Ayudante), desde, hasta (vacío = vigente), nota.
- Un vehículo puede tener varias asignaciones vigentes (taxi con relevo; volqueta con conductor y ayudante). Una persona puede estar en varios vehículos; se advierte (no se bloquea) si es conductor vigente en dos a la vez.
- **Quitar de un vehículo** cierra la asignación (fecha hasta = hoy). **Inhabilitar** a una persona la pasa a Inactiva y cierra sus asignaciones (sus cuotas fijas se terminan; su deuda queda visible). **Nunca se borra**: el historial de quién manejó qué y cuándo se conserva.
- Tanqueos, gastos e ingresos pueden indicar el conductor (por defecto el conductor principal vigente).
- **Alertas:** licencia por vencer (con los días de aviso del usuario, §11) o vencida; categoría que no corresponde al tipo y servicio del vehículo asignado (advertencia, p. ej. B1 en una buseta escolar).
- Los conductores **no** entran a la app en v1.

## 10. Cálculos (los hace el servidor)

| Cálculo | Regla |
| --- | --- |
| Km del periodo | Última lectura del periodo − lectura base (última anterior al inicio; si no hay, primera del periodo) |
| Km por galón (o por m³ / kWh) | Entre tanques llenos consecutivos: km ÷ cantidad. `null` si faltan dos tanques llenos. Marca "revisar" si sale del rango de su grupo (moto 60–300, liviano 10–90, pasajeros y carga 3–40 km/gal) |
| Costo por km | Gastos del periodo ÷ km del periodo; `null` sin km. En totales: solo vehículos con km > 0 |
| Gasto del mes | Suma real de gastos (incluye tanqueos y mantenimientos) del mes calendario |
| Ingreso del mes | Lo **recibido** en el mes (§7.3) |
| Te deben / Debes | Suma de saldos pendientes de las cuotas fijas que te pagan / que pagas; aparte del ingreso y del gasto |
| Costo de tenencia mensual | Costo legal mensual (§6.3) + seguros voluntarios y financiación prorrateados |
| Costo de uso mensual | Promedio de combustible, mantenimiento, operación y otros de los últimos 3 meses completos con datos |
| Lo que te queda | Ingreso del mes − gasto del mes (uso Negocio, o personal con ingresos) |
| Resultado según uso | Negocio → **Ganancia** (o **Pérdida** si es negativa). Personal con ingresos → **Costo neto**. Personal sin ingresos → sin resultado: se muestra "Solo gastos" en rojo, o "Sin movimientos" si no entró ni salió nada |
| Valor estimado hoy | Según `rules/depreciation.json`. Por defecto **línea recta al 10 % anual** sobre el precio de compra desde la fecha de compra (vida útil de 10 años, la tasa fiscal máxima para equipo de transporte terrestre; ver normativa §17), sin bajar del valor residual configurado. Sin precio y fecha de compra → no se muestra |
| Comparación con el mes anterior | En pesos, nunca en porcentaje, y solo si hay historial completo del mes anterior |

**El valor estimado es solo informativo.** No entra en ningún resultado, total ni en Inicio. Aparece en el detalle del vehículo como un pequeño ícono de ayuda junto al precio de compra; al pasar el mouse o tocarlo: "Lo compraste en $60.000.000. Hoy valdría más o menos $52.000.000. Es un cálculo contable: el precio real depende del mercado." Si cambian las tasas, se cambia `depreciation.json` (con vigencia) y el estimado se recalcula; no hay datos guardados que migrar.

Fechas de negocio en `America/Bogota`. Dinero en COP sin decimales en pantalla.

## 11. Pendientes (alertas)

Lista única, calculada al leer, ordenada por urgencia: vencimientos legales, mantenimientos por fecha o km, licencias de conductores, fin de vida útil, cuotas atrasadas. Urgencia: **Vencido** (rojo), **Por vencer** (ámbar), **Al día** (verde); siempre con texto, nunca solo color.

- **Por vencer** = vence dentro de los **días de aviso** que el usuario elige en la bienvenida y cambia en su perfil: **5, 10, 15 o 20 días** (por defecto 15). Si es por kilometraje, le faltan 500 km o menos `[por confirmar umbral de km]`.
- Los días de aviso **solo sirven para marcar Por vencer**. No se envían correos, WhatsApp ni push: notificaciones fuera de la app son futuro (§17).
- La pantalla Pendientes muestra **por defecto solo Vencido y Por vencer**, lo que falta gestionar; Al día se ve solo si el usuario lo elige. El número junto a "Pendientes" en el menú es Vencido + Por vencer.
- Desde cada alerta se registra el pago, el mantenimiento o la excepción de la cuota en un toque.

## 12. Entidades

| Entidad | Campos clave |
| --- | --- |
| User | ClerkUserId (único), nombre, correo, días de aviso (5, 10, 15 o 20; por defecto 15), consentimiento (fecha y versión), número de cédula (cifrado, leído de su cédula) |
| Department, Municipality | Código DANE, nombre (DIVIPOLA) |
| VehicleMake, VehicleModel | Catálogo de marcas y líneas |
| Vehicle | Placa, tipo, clase RUNT, servicio, marca/línea (o texto libre), año, municipio de matrícula, fecha de matrícula, combustible, cilindraje, capacidad, ejes, datos opcionales de la tarjeta, ¿a tu nombre?, compra, avalúo, estado (`active`, `sold`, `inactive`) |
| VehiclePhoto | Vehículo, archivo (cifrado), orden, portada sí/no; máximo 5 por vehículo |
| VehicleModality | Vehículo, modalidad, datos de la modalidad (empresa, número interno, tarjeta de operación…), desde, hasta |
| OdometerReading | Vehículo, km, fecha, origen (tanqueo, mantenimiento, manual…), corrección |
| Obligation | Vehículo (o persona, para licencias), tipo, último pago, próximo vencimiento, `ruleId` con que se calculó |
| Document | Dueño (vehículo, persona o el usuario), tipo (tarjeta de propiedad, cédula, licencia), archivo frente, archivo reverso (cifrados), campos leídos (cifrados), diferencias encontradas, fecha de carga, vigente sí/no. Nunca se borra: uno nuevo deja al anterior como historial |
| FuelLog | Vehículo, fecha, km, monto, cantidad y unidad, tanque lleno, estación, conductor |
| Expense | Vehículo, concepto (→ categoría), monto, fecha, km, proveedor, conductor, adjunto, `ruleId` si es un documento legal |
| Income | Vehículo, tipo (producido, viaje o flete, alquiler, otro), monto, fecha, desde–hasta, conductor o cliente, km, nota |
| FixedQuota | Vehículo, dirección (te pagan / pagas), persona o contraparte, concepto (si pagas), monto, periodicidad, días que aplica, desde, hasta, total de cuotas, estado |
| FixedQuotaEntry | Cuota fija, fecha, tipo (no se pagó, pago parcial, no aplica, abono, perdón), monto, nota |
| MaintenanceRecord | Vehículo, fecha, km, taller, total, repuestos, mano de obra, duración, correctivo, tipos realizados |
| MaintenancePlanItem | Vehículo, tipo, intervalo km, intervalo meses, activo |
| Workshop | Cuenta, nombre, nombre normalizado, ciudad |
| Person | Cuenta, nombre, documento, teléfono, rol habitual, licencia (número, categorías y vencimientos), estado |
| DriverAssignment | Vehículo, persona, rol, desde, hasta |
| Attachment | Entidad dueña, archivo, tipo (recibos y facturas) |

Las reglas legales **no** son tablas: son los JSON de §6.2. Todas las entidades con `CreatedAt`, `UpdatedAt` y soft delete, salvo los catálogos (lugares, marcas y líneas, conceptos de gasto, tipos de mantenimiento: datos de referencia cargados desde archivos) y las lecturas de kilometraje y las entradas de cuotas fijas (solo se agregan; una corrección es otra entrada).

## 13. IA

### Proveedor configurable en el servidor

Igual que PrepWise: `appsettings.json` → `Ai:Provider` = `LmKit` (local, GPU, gratis) · `OpenAi` · `Anthropic` (modelos con visión). La clave, si aplica, solo en `.env`. El usuario no elige proveedor.

### Operaciones

| Operación | Entrada | Salida |
| --- | --- | --- |
| `ReadRegistrationCard` | Frente y reverso (imagen o PDF) | Campos de §5.4, tal como están impresos (vacío si el documento no los muestra) |
| `ReadIdentityCard` | Frente y reverso (imagen o PDF) | Campos de §5.4, tal como están impresos (vacío si el documento no los muestra) |
| `ReadDrivingLicence` | Frente y reverso (imagen o PDF) | Campos de §5.4, tal como están impresos (vacío si el documento no los muestra) |

- La IA no reporta "confianza" por campo: la autoconfianza de un modelo pequeño no es fiable. Qué campos se pueden exigir lo decide la precisión medida por campo (BC-02, D-36); el usuario siempre confirma o corrige.
- La salida es JSON validado contra un esquema; la **comparación** con lo que escribió el usuario (y la de propietario contra cédula) la hace el servidor con reglas simples (sin tildes, mayúsculas ni espacios de más), no la IA. La IA nunca decide si un vehículo se crea.
- Con `OpenAi` o `Anthropic` la imagen sale del servidor hacia el proveedor; la pantalla de captura lo informa.
- Los prompts viven en `prompts.json` (versionado, recarga en caliente). Las reglas de negocio y los cálculos **nunca** los decide la IA.
- La elección final de proveedor y modelo sale del spike BC-02 (medido con documentos reales).

## 14. Voz de producto, glosario y formato

**Tono: cercano, alegre y colombiano, de tú.** Queremos que usar CarLedger se sienta como hablar con un amigo que sabe de carros, no como llenar un formulario del banco. La referencia de actitud es cómo las apps financieras nuevas en Colombia le hablan a la gente del común (sin copiar textos ni marca de ninguna).

- Frases cortas, palabras de todos los días, cero tecnicismos ni siglas sin explicar ("revisión técnico-mecánica", no "RTM").
- Celebrar lo que se logra: "¡Listo! Tu Spark ya está en CarLedger 🚗", "Vas al día con los documentos. Así da gusto."
- Los estados vacíos invitan, no regañan: "Todavía no hay tanqueos. Cuando eches gasolina, anótala aquí y te decimos cuánto rinde."
- Los errores son nuestros y dicen qué hacer: "No pudimos leer bien la tarjeta. Prueba con más luz y sin reflejos."
- Emojis con medida: como mucho uno por mensaje, nunca en montos, errores de dinero ni avisos legales.
- Claridad primero: si una frase graciosa puede confundir a una persona mayor, gana la frase clara.

| Usar | No usar |
| --- | --- |
| Kilometraje | Odómetro |
| Km por galón | Rendimiento, consumo real |
| Ganancia / Pérdida | Utilidad |
| Costo neto | Utilidad negativa |
| Lo que te queda | Margen, flujo |
| Cuota | Canon, tarifa del conductor |
| Cuota fija | Acuerdo recurrente, suscripción |
| Te debe / Te deben / Debes | Cartera, saldo pendiente, cuentas por pagar |
| Pase o licencia | Licencia de conducción (en textos cortos) |
| Documentos (SOAT, técnico-mecánica, impuesto…, y también tarjeta, cédula y licencia) | Papeles, documentación legal, obligaciones |
| Pendientes | Lo que viene, vencimientos, recordatorios, notificaciones |
| A qué se dedica | Modalidad (en pantalla) |
| Quitar vehículo | Eliminar vehículo |

**Formato:** importes `$1.220.965` (sin decimales); lo negativo va en rojo y sin signo "−"; en listas mixtas gasto `$40.965` en rojo e ingreso `+$28.000` en verde; fechas `20 oct 2026`; vehículos siempre **nombre + placa** ("Honda CB · EVK82F"); ningún valor interno (`daily`, `fuel`…) se muestra jamás; ganancia o pérdida con color **y** palabra.

**Accesibilidad:** texto ≥ 16 px (secundario ≥ 14 px), contraste ≥ 4,5:1, objetivos táctiles ≥ 44 px, formularios en una columna en el teléfono y dos o más en pantallas grandes, teclado numérico en montos y km, acciones destructivas en menú "⋯" con confirmación.

**Validaciones:**

| Campo | Regla | Mensaje |
| --- | --- | --- |
| Monto | Entero de 1 a 999.999.999 | "Escribe cuánto fue." |
| Fecha | No futura (salvo vencimientos y cuotas fijas) | "La fecha no puede ser futura." |
| Kilometraje | ≥ último registrado | "El kilometraje no puede ser menor a {n} km, el último que registraste." |
| Placa | Mayúsculas; formato de carro `ABC123` o moto `ABC12D` (otros formatos: advertencia, no bloqueo) | "Revisa la placa. Ejemplo: ABC123." |
| Placa duplicada | Única entre vehículos activos de la cuenta | "Ya tienes un vehículo con esa placa." |
| Año | 1950 a año actual + 1 | "Revisa el año del vehículo." |
| Cantidad de combustible | 0,1 a 300 | "Revisa la cantidad." |

Avisos suaves (no bloquean, "Guardar de todos modos"): precio por galón fuera de 5.000–40.000; km por galón fuera de rango; gasto > 10 veces el promedio del vehículo.

## 15. Privacidad (Ley 1581 de 2012)

- Onboarding con aceptación obligatoria del tratamiento de datos (fecha y versión guardadas).
- La cuenta guarda datos personales del usuario (su cédula) y de **terceros** (conductores: documento, teléfono, cédula o licencia y su imagen; propietarios que aparecen en las tarjetas). El texto de consentimiento indica que el usuario declara tener autorización de esas personas (texto redactado con base en la Ley 1581; sin revisión de abogado por ahora).
- Imágenes de documentos y datos sensibles leídos: privados, **cifrados** (archivos y columnas sensibles), nunca en logs, nunca compartidos salvo con el proveedor de IA (§13) en el momento de leerlos. El historial de documentos (§5.5) recibe la misma protección.
- Borrar la cuenta: soft delete inmediato; anonimización y borrado de archivos posterior `[por confirmar plazo]`.

## 16. Pantallas y rutas

| Pantalla | Ruta |
| --- | --- |
| Entrar / Crear cuenta (Clerk) | `/sign-in`, `/sign-up` |
| Bienvenida (nombre, días de aviso y consentimiento; sin ciudad: la ciudad va en cada vehículo, que pueden estar matriculados en ciudades distintas) | `/onboarding` |
| Inicio: resumen del mes de todos los vehículos, quién te debe, cuál vehículo te deja más, en qué se fue la plata, lo que te toca pagar, un consejo | `/` |
| Mis vehículos | `/vehicles` |
| Agregar vehículo (foto de la tarjeta → formulario → verificación) | `/vehicles/new` |
| Detalle: Resumen · Historial · Cuotas (si tiene) · Mantenimiento · Documentos (incluye la tarjeta y su historial); menú "⋯" con editar datos, kilometraje, fotos, tarjeta nueva, vender o quitar | `/vehicles/[id]` |
| Conductores y ayudantes (con cédula o licencia opcional) | `/people` y `/people/[id]` |
| Pendientes (por defecto lo vencido y lo por vencer) | `/upcoming` |
| Perfil: tu cédula, días de aviso, política de datos, borrar la cuenta | `/profile` |
| Ayuda: preguntas frecuentes y "¿qué es cada documento?" (sin buscador) | `/help` |

Menú: Inicio, Mis vehículos, Pendientes, Conductores, Ayuda; al pie, el nombre del usuario (lleva al Perfil) y Cerrar sesión. Registrar tanqueo, gasto, ingreso, excepción de cuota y mantenimiento son diálogos desde el detalle del vehículo y desde Inicio; pago de un documento, cuota fija, kilometraje, asignar conductor y vender o quitar se abren desde la tarjeta o el menú "⋯" que los necesita. Wireframes: [`docs/design/wireframes/`](../../design/wireframes/index.html) (spec FE-00).

### 16.1 Ayuda

La app acompaña siempre; no hay recorrido guiado de primera vez ni opción para apagar las ayudas:

- **Ayuda en contexto, en toda la app:** un ícono ⓘ junto a cada término o dato que pueda confundir (técnico-mecánica, rodamiento, tarjeta de operación, cuota fija, km por galón, a qué se dedica, te deben, días de aviso…), en métricas, formularios, documentos y cuotas. Al pasar el mouse, al llegar con el teclado o al tocarlo en el celular muestra 1–2 frases en lenguaje sencillo. Los textos de cada documento salen de la normativa (qué es, cada cuánto, qué pasa si no lo tienes).
- **Consejos útiles** en el momento justo, uno a la vez y fáciles de cerrar: "Tu SOAT vence en 12 días; si lo renuevas antes, no te quedas sin cubrimiento", "Con dos tanqueos de tanque lleno te decimos cuánto rinde tu carro", "Este carro sigue a nombre de otra persona; hacer el traspaso te evita problemas con multas e impuestos".
- **Estados vacíos que enseñan** qué va en cada lugar y con un botón para hacerlo.
- **Página de Ayuda** con preguntas frecuentes en lenguaje sencillo y "¿qué es cada documento?", sin buscador. Cada vehículo ve en su pestaña Documentos solo los que le aplican.
- Ningún consejo es un consejo legal: los textos dicen qué exige la norma y de dónde sale, sin opinar sobre el caso de la persona.

## 17. Fuera de alcance v1

Vehículos de §4.1 "Fuera de v1"; roles y varios usuarios por cuenta; acceso de conductores; liquidaciones de nómina o seguridad social de conductores; manifiestos de carga y extractos de contrato (los hace la empresa); otros documentos distintos a tarjeta, cédula y licencia (SOAT, RTM, pólizas se registran como pago, sin archivo); verificación contra el RUNT (la verificación es contra la foto); flotas como agrupación; hoja de vida pública y transferencia; comparador con otros usuarios; compraventa y tramitadores; importación de histórico; consulta automática a RUNT o SIMIT (no hay API pública); pagos dentro de la app; notificaciones fuera de la app; pantalla para editar reglas; app móvil nativa (la web es responsive). Ideas: [`../future/README.md`](../future/README.md).

## 18. Preguntas abiertas

1. **Umbrales:** Por vencer a 500 km para los mantenimientos por kilometraje (los días los elige cada usuario, §11); comparación de talleres desde 15 % (§8.3). Propuesta: dejarlos así y ajustar con usuarios reales.
2. **Avalúo del impuesto:** lo escribe el usuario (sale en su recibo) o se importa la tabla oficial del Ministerio cada año (normativa §4). Propuesta: que lo escriba el usuario en v1.
3. **Valor residual de la depreciación:** 0 % por defecto (configurable en `depreciation.json`).

Decidido el 2026-12-19: cuotas fijas para ingresos **y** gastos (§7.3); depreciación solo informativa (§10); se guarda el historial de documentos (§5.5); tarjeta obligatoria y verificada (§5.2); sin revisión de abogado por ahora: se confía en la investigación de la normativa con sus fuentes y marcas `[por confirmar]`.

## 19. Stack (no negociable sin actualizar este KB)

Backend ASP.NET Core (.NET 10) + PostgreSQL en Neon + EF Core; identidad con **Clerk** (el backend valida el JWT); IA por `IAiProvider` (LM-Kit, OpenAI o Anthropic). Frontend Next.js + TypeScript, web responsive. Detalle: [`../bc/architecture.md`](../bc/architecture.md) y [`../frontend/architecture.md`](../frontend/architecture.md).
