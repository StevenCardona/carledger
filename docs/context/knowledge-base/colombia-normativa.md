# Normativa colombiana para vehículos — referencia de producto

Qué obligaciones legales tiene cada tipo de vehículo en Colombia según su servicio, su modalidad y su ciudad de matrícula; quién fija cada valor, cada cuánto se renueva y cómo lo modela CarLedger. Dominio general: [`carledger.md`](carledger.md) §4 y §6.

**Estado:** investigación del 2026-12-19, con fuentes oficiales y prensa. Alcance: tipos de vehículo de `carledger.md` §4.1 (motos, carros, taxis, vans, busetas, buses, camiones rígidos y volquetas; **sin** tractocamiones ni articulados) y ciudades de lanzamiento **Bogotá, Medellín, Cali y Barranquilla**.

Reglas de este documento:

- Un valor sin `[por confirmar]` tiene fuente abajo. Un valor con `[por confirmar]` **no se carga** en los JSON de reglas hasta verificarlo en la norma oficial.
- **La app nunca inventa un valor.** Sin regla verificada, la obligación se muestra con su vencimiento (si se conoce) y "Sin datos de valor"; el usuario escribe lo que pagó.
- Cifras de 2026 son de referencia: para 2027 cambian por resolución, circular u ordenanza de cada entidad. Al 2026-12-19 la Superfinanciera **no** ha publicado las tarifas SOAT 2027.

**Cómo se actualiza:** ver `carledger.md` §6.4 y [`../bc/workflow.md`](../bc/workflow.md) → "Adding or changing a legal rule". Primero este documento (con fuente), luego el JSON con nueva vigencia, luego los tests.

---

## 1. Quién fija qué

| Obligación | Nivel | Quién fija valor o regla | Cambia |
| --- | --- | --- | --- |
| SOAT | Nacional | Superintendencia Financiera (tarifas máximas por categoría, circular anual) | Cada año |
| Revisión técnico-mecánica (RTM) | Nacional | Ministerio de Transporte (periodicidad y tope de tarifa); cada CDA cobra | Cada año (tarifa) |
| Impuesto vehicular | Departamental (Bogotá: Distrito) | Base: Ministerio de Transporte (resolución anual); tarifas: Ley 488 de 1998 y decreto anual; calendario y descuentos: cada departamento | Cada año |
| Impuesto de circulación y tránsito | Municipal | Concejo del municipio, solo si lo creó antes de la Ley 488 de 1998 | Cada año |
| Semaforización | Municipal | Concejo/alcaldía que la cobra | Cada año |
| Pico y placa | Municipal o metropolitano | Secretaría de movilidad | Cada semestre o menos |
| Licencia de conducción | Nacional | Ministerio de Transporte (categorías y vigencias); organismos de tránsito (trámite) | Rara vez |
| Habilitación, tarjeta de operación, pólizas, vida útil, revisión preventiva | Nacional (Decreto 1079 de 2015 y sus modificaciones) + autoridad de transporte local | Ministerio de Transporte / Supertransporte / secretarías de movilidad | Por decreto |
| Multas | Nacional | Ley 769 de 2002 (en SMDLV) | Con el salario mínimo |

## 2. Matriz: qué aplica según servicio y modalidad

✔ aplica · — no aplica · (c) aplica con condición (ver sección).

| Obligación | Particular (personal, plataforma, reparto, alquiler, carga propia) | Taxi | Colectivo urbano | Intermunicipal | Especial (escolar, empresarial, turismo) | Público de carga |
| --- | --- | --- | --- | --- | --- | --- |
| SOAT (§3) | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ |
| RTM (§5) | ✔ primera a 5 años (moto 2) | ✔ primera a 2 años | ✔ 2 años | ✔ 2 años | ✔ 2 años | ✔ 2 años |
| Impuesto vehicular departamental (§4) | ✔ (motos ≤ 125 cc no) | — | — | — | — | — |
| Impuesto de circulación y tránsito (§4.4) | — | (c) | (c) | (c) | (c) | (c) |
| Semaforización (§6) | (c) | (c) | (c) | (c) | (c) | (c) |
| Pico y placa (§7) | (c) | (c) | (c) | — `[por confirmar]` | (c) | (c) |
| Empresa habilitada / afiliación (§8) | — | ✔ | ✔ | ✔ | ✔ | ✔ |
| Tarjeta de operación (§8) | — | ✔ 2 años | ✔ | ✔ | ✔ | — `[por confirmar]` |
| Pólizas RC contractual y extracontractual (§8) | — (voluntarias) | ✔ | ✔ | ✔ | ✔ | (c) |
| Vida útil máxima (§8.4) | — (c: escolar en particular) | (c) local | ✔ 20 años (+4) | `[por confirmar]` | (c) escolar | — |
| Revisión o mantenimiento preventivo (§8.5) | — | `[por confirmar]` | ✔ | ✔ | ✔ | `[por confirmar]` |
| Licencia del conductor (§15) | A1/A2/B1/B2 | C1 | C1/C2 | C1/C2 | C1/C2 + certificación (§10) | C1/C2 |
| Equipo de carretera y extintor (§16) | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ |

## 3. SOAT

- Obligatorio para todo vehículo que circule; vigencia de **1 año** desde la compra.
- Tarifas máximas: Superfinanciera, Circular Externa 022 del 30-dic-2025 para 2026. Categorías por tipo (motos por cilindraje; autos familiares por cilindraje y antigüedad; camperos y camionetas; carga por toneladas; taxis; buses y busetas de servicio público; etc.).
- Referencias 2026 (prensa, con diferencias de unos cientos de pesos entre medios): moto < 100 cc ≈ $256.300; moto 100–200 cc ≈ $343.500; moto > 200 cc ≈ $761.500; taxi ≈ $282.100; bus o buseta urbano ≈ $673.300; auto familiar < 1.500 cc ≈ $443.900–$447.300; camioneta ≈ $779.100–$792.900 `[por confirmar todas con el anexo oficial de la circular]`. Carga por toneladas `[por confirmar]`.
- **2027:** pendiente de la circular de la Superfinanciera (suele salir a finales de diciembre y rige desde el 1 de enero).
- **Modelo:** regla nacional por categoría SOAT y año; el monto que pagó el usuario siempre gana. Vencimiento = compra + 12 meses.
- Multa por no tenerlo: 30 SMDLV + inmovilización `[por confirmar artículo]`.

## 4. Impuesto vehicular

### 4.1 Quién paga

- Ley 488 de 1998, art. 138 y ss. Se paga al **departamento** de matrícula (en Bogotá, al Distrito).
- **No están gravados** (art. 141): motos de hasta 125 cc, bicicletas, maquinaria agrícola e industrial y **vehículos de transporte público de pasajeros y de carga**. Por eso los taxis, buses, busetas y camiones de servicio público no pagan este impuesto (ver §4.4).

### 4.2 Base y tarifas

- **Base gravable:** avalúo de la tabla anual del Ministerio de Transporte por marca, línea, modelo y cilindraje. Para 2026: Resolución 20253040048935. Vehículo nuevo: factura sin IVA.
- **Tarifas particulares 2026:** 1,5 % / 2,5 % / 3,5 % según rangos de avalúo; el Decreto 1457 de 2025 actualizó los cortes (reportados en $57.349.000 y $129.032.000) `[por confirmar cortes: hay fuentes con cifras distintas]`. Motos > 125 cc: 1,5 %.
- **Bogotá:** tarifas propias reportadas para 2026 de 1,7 % / 2,7 % / 3,7 % `[por confirmar con Hacienda Bogotá]`.

### 4.3 Calendario y descuentos por departamento (vigencia 2026, ya vencida; referencia para 2027)

| Departamento | Descuento | Pago sin sanción | Estado |
| --- | --- | --- | --- |
| Antioquia (Medellín) | 10 % (híbridos 15 %, eléctricos 20 %) hasta el 30-abr | Hasta el 31-jul; desde el 1-ago intereses y sanción | Fuente oficial (gobernación) |
| Valle del Cauca (Cali) | Sin descuento publicado `[por confirmar]` | Por último dígito: 000–333 hasta 30-abr; 334–666 hasta 29-may; 667–999 y motos > 125 cc hasta 30-jun | `[por confirmar con la gobernación]` |
| Atlántico (Barranquilla) | 10 % hasta 31-mar; 5 % en mayo (una sola fuente) | Hasta 30-jun o quinto día hábil de julio | `[por confirmar]` |
| Bogotá D.C. | Descuento por pronto pago `[por confirmar]` | `[por confirmar]` | `[por confirmar]` |

### 4.4 Impuesto de circulación y tránsito (servicio público)

- Municipal; solo lo cobran los municipios que lo crearon **antes** de la Ley 488 de 1998 (Ministerio de Hacienda, concepto 23437 de 2021).
- **Medellín:** lo cobra a taxis, buses y busetas de servicio público **matriculados en Medellín** (Alcaldía) `[por confirmar tarifa 2027]`.
- Bogotá, Cali y Barranquilla `[por confirmar si lo cobran]`.

**Modelo:** regla departamental (o distrital) con rangos y calendario por año; la base es el avalúo que escribe el usuario (sale en su recibo) o "Sin datos". Importar la tabla oficial de avalúos: idea futura.

## 5. Revisión técnico-mecánica y de emisiones (RTM)

- Ley 769 de 2002, art. 51–52, modificado por el art. 179 de la Ley 2294 de 2023 (Plan Nacional de Desarrollo); Circular del Ministerio 20234000000637 de 2023.
- **Primera revisión:**
  - Particulares que no son moto: a los **5 años** de la matrícula, para matriculados desde el 19-may-2023. Matriculados antes: régimen anterior (6 años) `[por confirmar transición]`.
  - Motos: a los **2 años**.
  - Servicio público (todas las modalidades): a los **2 años**.
- Después: **cada año**.
- Tarifa: tope anual del Ministerio por tipo; cada CDA cobra dentro del tope `[por confirmar valores 2027]`.
- **Modelo:** regla nacional por grupo y servicio; el primer vencimiento sale de la **fecha de matrícula**; tras el pago vence en 12 meses.
- Multa: 15 SMDLV + inmovilización `[por confirmar]`. En 2026 se reportó una directriz del Ministerio contra multas automáticas por cámara por este motivo `[por confirmar]`.

## 6. Semaforización

- Tasa **municipal**, solo donde se cobra.
- **Bogotá:** 2 SMDLV al año; la pagan también motos de hasta 125 cc `[por confirmar valor 2027]`.
- Medellín, Cali, Barranquilla: no se encontró un cobro equivalente al propietario `[por confirmar]` → no aparece en la app.

## 7. Pico y placa

- Restricción municipal o metropolitana por dígito de placa, días y horas; distinta para particulares, motos, taxis y carga; cambia cada semestre o antes.
- Lo encontrado para 2026 es **contradictorio** entre fuentes no oficiales (p. ej. si las motos tienen pico y placa en Bogotá o Cali; si Barranquilla lo aplica solo a taxis; taxis de Bogotá con restricción también en sábado; Medellín con motos por primer dígito; vehículos de carga con restricciones propias; eléctricos e híbridos exentos).
- **Modelo:** regla municipal con vigencia corta (`validFrom`/`validTo`) y filtros por tipo y modalidad, cargada **solo** desde el decreto o la página oficial de la secretaría de movilidad. Si la regla está vencida o no existe, el aviso "Hoy no circulas" **no se muestra**. No es un costo. Multa ≈ 15 SMDLV + inmovilización `[por confirmar]`.

## 8. Servicio público: lo común a todas las modalidades

### 8.1 Empresa habilitada

Todo vehículo de servicio público debe estar **vinculado a una empresa habilitada** por la autoridad de transporte (Decreto 1079 de 2015). El dueño suele pagar a la empresa una **administración o rodamiento** mensual (gasto de operación, no impuesto).

### 8.2 Tarjeta de operación

- La expide la autoridad de transporte solo a vehículos vinculados a empresas habilitadas.
- **Taxis:** vigencia de **2 años** desde el Decreto 1001 de 2026 (antes 1 año); prohíbe cobros por expedirla o por desvincular el vehículo.
- Otras modalidades: vigencia `[por confirmar por modalidad]`.

### 8.3 Pólizas de responsabilidad civil

- Contractual (pasajeros) y extracontractual (terceros), obligatorias para transporte público de pasajeros; la empresa las toma y certifica qué vehículos ampara.
- Montos mínimos por modalidad `[por confirmar: no se verificó la cifra de 60 SMMLV por persona]`.
- **Modelo:** obligación anual; el monto lo escribe el usuario (suele pagarlo a través de la empresa).

### 8.4 Vida útil máxima

- **Colectivo de pasajeros y mixto:** 20 años (Ley 105 de 1993, art. 6, modificado por la Ley 276 de 1996).
- La Ley 2198 de 2022 da **4 años adicionales** a colectivos metropolitanos, distritales y municipales matriculados antes del 31-dic-2020; reposición a más tardar en diciembre de 2027 (Bogotá).
- **Intermunicipal (por carretera):** sin vida útil máxima legal mientras cumpla condiciones técnicas, según circular de Supertransporte `[por confirmar]`.
- **Taxis:** vida útil fijada por cada municipio `[por confirmar para las 4 ciudades]`.
- **Modelo:** alerta "fin de vida útil" con fecha = año de matrícula (o modelo) + años de la regla.

### 8.5 Revisión o mantenimiento preventivo

- Resolución 315 de 2013 (modificada por la 378 de 2013): mantenimiento preventivo y correctivo a cargo de las empresas de transporte de pasajeros, directamente o en centros especializados.
- La periodicidad "bimestral" que se menciona con frecuencia **no se pudo verificar** `[por confirmar]`.
- **Modelo:** ítem del plan de mantenimiento sugerido para servicio público, con intervalo a confirmar.

## 9. Taxis

- Servicio público individual; licencia **C1**; tarjeta de operación de 2 años (§8.2).
- **Decreto 1001 de 2026** (agosto): contratos de vinculación de máximo 2 años; plazo para reponer un taxi hurtado o destruido de 1 a 5 años; cambios en matrículas y operación hacia municipios contiguos; eliminación de la planilla de viaje ocasional (suspendida en algunos municipios por el Decreto 1424).
- **Tarjeta de control** (del conductor, en Bogotá la expide la empresa): requiere SOAT, RTM y tarjeta de operación vigentes; vigencia `[por confirmar: la norma de 2017 hablaba de un mes]`.
- **Modelo:** obligaciones de §8 + tarjeta de control como dato del conductor `[por confirmar si se modela en v1]`.

## 10. Transporte especial: escolar, empresarial y turismo

- Decreto 1079 de 2015 (capítulo de transporte especial), **modificado por el Decreto 1048 del 5-ago-2026**.
- Requisitos del vehículo: empresa habilitada, tarjeta de operación, SOAT, RTM, pólizas RC contractual y extracontractual.
- **Decreto 1048 de 2026** (según prensa especializada; `[por confirmar con el texto oficial]`):
  - Conductores con licencia de la categoría del vehículo **y certificación de competencias laborales** (SENA o institución habilitada), más capacitación periódica.
  - **Escolar:** adulto acompañante obligatorio todo el trayecto (salvo estudiantes de educación superior); prohibido transportar estudiantes con contrato de "grupo específico de usuarios".
  - Control de fatiga del conductor: pendiente de reglamentación (6 meses).
- **Edad del vehículo en escolar:** vehículos de servicio especial registrados desde el 14-mar-2017 pueden prestar servicio escolar 16 años desde su registro inicial; vehículos **particulares** autorizados para escolar: máximo 10 años (salvo camperos rurales), texto que el Decreto 1048 pudo modificar `[por confirmar ambos]`.
- **Modelo:** obligaciones de §8 + alerta de edad máxima para escolar + advertencia si el conductor asignado no tiene C1/C2.

## 11. Pasajeros intermunicipal (por carretera)

- Empresa habilitada, tarjeta de operación, pólizas RC, revisión preventiva (§8). Vida útil: §8.4.
- **Modelo:** igual a §8; sin reglas municipales adicionales en v1.

## 12. Carga (camiones rígidos y volquetas)

- **Servicio público de carga:** transporte de cosas de terceros a cambio de un precio en vehículos de servicio público vinculados a empresas habilitadas (Decreto 1079 de 2015; habilitación reglamentada por el Decreto 1017 de 2025).
- Cada viaje de carga pública lleva **manifiesto electrónico de carga** en el RNDC, que expide la empresa (Resolución 20263040016075 de 2026 unifica procedimientos). La app **no** gestiona manifiestos.
- **Particular (carga propia):** sin habilitación ni manifiesto cuando lleva su propia mercancía `[por confirmar]`; paga impuesto vehicular como particular.
- Licencia: camioneta B1/C1; camión rígido y volqueta B2/C2.
- Restricciones municipales de horario o zona para carga: se modelan como pico y placa (§7) `[por confirmar por ciudad]`.

## 13. Plataformas de transporte y reparto

- A dic-2026 **no hay ley vigente** que regule el transporte de pasajeros por plataformas (Uber, DiDi, inDrive…). El Proyecto de Ley 347 de 2026 (sanciones) fue retirado; el Proyecto de Ley 430 de 2026 Cámara ("Por allá sí voy", oct-2026) propone registrar plataformas, conductores y vehículos, y está en trámite.
- Repartidores: la Ley 2466 de 2025 (reforma laboral) fija su seguridad social, que es de la persona, no del vehículo `[por confirmar reglamentación]`.
- **Modelo:** el vehículo sigue las obligaciones de su servicio (particular). La app no da consejos legales sobre la actividad. Si el Proyecto 430 se vuelve ley, sus requisitos se agregan como reglas nuevas.

## 14. Alquiler sin conductor

- Alquilar un vehículo particular **sin conductor** con contrato escrito es un arrendamiento legal; alquilarlo **con conductor** cobrando por llevar personas es transporte no autorizado (prensa; `[por confirmar norma]`).
- SOAT y RTM al día son exigibles como a cualquier particular.
- **Modelo:** obligaciones de particular; ingresos como "alquiler por días".

## 15. Licencia de conducción

- Categorías (Resolución 20223040045295 de 2022, compilatoria de tránsito), solo las de v1:
  - Particular: **A1** motos hasta 125 cc; **A2** motos de más de 125 cc; **B1** automóviles, motocarros, camperos, camionetas y microbuses; **B2** camiones rígidos, busetas y buses.
  - Público: **C1** automóviles, camperos, camionetas y microbuses; **C2** camiones rígidos, busetas y buses.
  - Una licencia A2 también sirve para motos de hasta 125 cc `[por confirmar]` (práctica común; la app no advierte en ese caso).
- Vigencia (Decreto 019 de 2012): particular 10 años (< 60), 5 años (60–80), 1 año (> 80); público 3 años (< 60), 1 año (> 60) `[por confirmar contra la compilatoria vigente]`.
- **Modelo:** la app guarda las categorías y vencimientos leídos de la licencia; alerta 30 días antes; advierte si la categoría no corresponde al vehículo asignado.

## 16. Equipo de carretera, extintor y seguridad vial

- **Equipo de prevención y seguridad** (Ley 769 de 2002, art. 30): extintor, botiquín, gato, cruceta, señales de carretera, tacos, linterna, herramienta básica y llanta de repuesto. No portarlo o llevarlo en mal estado: infracción C.11 (≈ 15 SMDLV) `[por confirmar]`.
- Recarga del extintor: **recomendación anual**, no norma expresa encontrada. La app lo ofrece como recordatorio opcional, sin decir que es obligatorio con fecha.
- **PESV** (Ley 2050 de 2020): obligación de empresas según su tamaño de flota `[por confirmar umbral]`. Fuera de v1; se menciona por si un usuario empresarial pregunta.

## 17. Valor comercial y depreciación

- **Mercado:** Guía de valores de Fasecolda (valores promedio por marca, línea y modelo; sin API pública conocida). La prensa reporta pérdidas de 15–25 % en el primer año y alrededor de 10 % en los siguientes.
- **Contable/fiscal:** Estatuto Tributario art. 137 (Ley 1819 de 2016): tasa máxima de depreciación de **flota y equipo de transporte terrestre = 10 % anual** (vida útil de 10 años); la contabilidad puede usar otra vida útil con soporte técnico.
- **Modelo (decisión del usuario, 2026-12-19):** estimado **contable**, línea recta 10 % anual sobre el precio de compra, configurable en `rules/depreciation.json`. Se muestra como "Estimado (contable)"; no es el precio de venta.

## 18. Cobertura en el lanzamiento

Reglas **nacionales** (SOAT, RTM, licencias, servicio público, valores anuales) + **departamentales/distritales** y **municipales** verificadas para Bogotá D.C., Antioquia/Medellín, Valle del Cauca/Cali y Atlántico/Barranquilla. Otros municipios: vencimientos nacionales sí, valores locales "Sin datos para tu ciudad".

Sin revisión de abogado por ahora (decisión del usuario, 2026-12-19): la app se apoya en esta investigación con sus fuentes, no carga nada marcado `[por confirmar]` y muestra la fuente de cada valor.

## Fuentes

Generales y SOAT:

- Superfinanciera — tarifas SOAT 2026: <https://www.superfinanciera.gov.co/10115953>
- El Tiempo — tarifas SOAT 2026: <https://www.eltiempo.com/economia/sectores/listas-las-tarifas-del-soat-para-2026-en-colombia-superfinanciera-confirma-los-nuevos-precios-3520886>
- Infobae — tarifas máximas SOAT 2026: <https://www.infobae.com/colombia/2025/12/30/asi-quedaron-las-tarifas-maximas-del-soat-para-2026/>
- Occidente — tarifas SOAT 2026: <https://occidente.co/colombia/superfinanciera-divulga-las-tarifas-maximas-del-soat-para-2026/>
- BancAutos — SOAT 2027 aún sin publicar: <https://www.bancautos.com/post/soat-2027-que-se-sabe-del-precio-y-como-ahorrar>

Impuestos:

- Ley 488 de 1998 (Función Pública): <https://www1.funcionpublica.gov.co/eva/gestornormativo/norma.php?i=187>
- Corte Constitucional C-1320 de 2000 (art. 141): <https://www.corteconstitucional.gov.co/relatoria/2000/C-1320-00.htm>
- Resolución base gravable 2026: <https://www.cerlatam.com/normatividad/mintransporte-resolucion-20253040048935/>
- Decreto 1457 de 2025: <https://www.cijuf.org.co/sites/cijuf.org.co/files/normatividad/2025/DECRETO%201457%20DEL%2029%20DE%20DICIEMBRE%20DE%202025.pdf>
- Hacienda Bogotá — impuesto de vehículos: <https://www.haciendabogota.gov.co/es/impuestos/impuesto-sobre-vehiculos-automotores>
- Gobernación de Antioquia — descuentos 2026: <https://www.antioquia.gov.co/index.php/antioquiacuenta/ultimos-dias-para-pagar-el-impuesto-vehicular-con-descuento-en-antioquia>
- Valle — fechas por placa 2026: <https://tramitescolombianos.com.co/movilidad/impuesto-vehicular/valle-del-cauca/>
- Atlántico — fechas 2026 (fuente débil): <https://osoriorepuestos.com/blog/impuesto-vehicular-colombia-2026>
- Alcaldía de Medellín — impuesto de circulación y tránsito: <https://www.medellin.gov.co/irj/portal/medellin/pago-impuesto-circulacion-transito>
- Ámbito Jurídico — circulación y tránsito solo si existía antes de la Ley 488: <https://www.ambitojuridico.com/noticias/tributario/transito-y-transporte/impuesto-de-circulacion-y-transito-existe-en-aquellos>
- El Carro Colombiano — motos ≤ 125 cc: <https://www.elcarrocolombiano.com/dos-ruedas/motos-de-bajo-cilindraje-exentas-de-impuesto-vehicular-esto-dice-el-ministerio-de-transporte/>
- Semana — semaforización: <https://www.semana.com/vehiculos/articulo/quienes-deben-pagar-el-impuesto-de-semaforizacion-revise-y-evite-sorpresas/202546/>

RTM y licencias:

- Circular MinTransporte 20234000000637 (RUNT): <https://www.runt.gov.co/sites/default/files/normas/20234000000637_51460.pdf>
- Ámbito Jurídico — concepto RTM Ley 2294: <https://ambitojuridico.com/sites/default/files/2023-12/Cpto-20231341073011-23.pdf>
- RCN — reglas RTM: <https://newsroom.rcnradio.com/colombia/gobierno-nacional-cambio-las-reglas-para-la-revision-tecnico-mecanica-en-colombia-estos-son-los-vehiculos-que-tendran-nuevos-plazos>
- Resolución 20223040045295 de 2022 (compilatoria de tránsito): <https://www.cancilleria.gov.co/normograma/compilacion/docs/resolucion_mintransporte_45295_2022.htm>
- El Tiempo — licencias mayores de 60: <https://www.eltiempo.com/justicia/servicios/licencia-de-conduccion-cada-cuanto-deben-renovarla-las-personas-mayores-de-60-anos-844727>

Servicio público:

- Decreto 1079 de 2015 (Función Pública): <https://www.funcionpublica.gov.co/eva/gestornormativo/norma.php?i=77889>
- Decreto 1001 de 2026 — taxis (RUNT): <https://www.runt.gov.co/sites/default/files/normas/Decreto%201001%20de%202026.pdf>
- Infobae — Decreto 1001 de 2026: <https://www.infobae.com/colombia/2026/08/07/ultimo-decreto-del-ministerio-de-transporte-del-gobierno-petro-reformo-el-servicio-de-taxi-en-que-consiste/>
- Bogotá — tarjeta de control de taxis: <https://bogota.gov.co/mi-ciudad/movilidad/2026-10/como-consultar-tarifas-de-taxi-bogota-por-qr-en-la-tarjeta-de-control>
- Decreto 1048 de 2026 — transporte especial (Movemos País): <https://movemospais.com/normatividad/decreto-1048-2026>
- Zonar — qué cambia con el Decreto 1048: <https://zonar.com.co/blog/decreto-1048-de-2026-transporte-especial/>
- Supertransporte — guía de transporte escolar: <https://www.supertransporte.gov.co/documentos/2022/Abril/OTIC_28/guia-transporte-escolar.pdf>
- Resolución 315 de 2013 (mantenimiento): <https://www.icbf.gov.co/cargues/avance/compilacion/docs/resolucion_mintransporte_0315_2013.htm>
- Ley 2198 de 2022 (vida útil +4 años): <https://cancilleria.gov.co/normograma/compilacion/docs/ley_2198_2022.htm>
- Concepto MinTransporte — vida útil colectivo: <https://www.runt.gov.co/sites/default/files/normas/Concepto%20MT%2020220456041%20Vida%20%C3%BAtil%20veh%C3%ADculos%20de%20servicio%20p%C3%BAblico%20modalidad%20colectivo%2C%20mixto%20y%20pasajeros%20por%20carretera.pdf>
- Resolución 20263040016075 de 2026 — manifiesto de carga: <https://www.ambitojuridico.com/sites/default/files/2026-05/RES-%2020263040016075-2026.pdf>
- Decreto 1017 de 2025 — carga: <https://sidn.ramajudicial.gov.co/SIDN//NORMATIVA/TEXTOS_COMPLETOS/5_DECRETOS/DECRETOS%202025/Decreto%201017%20de%202025.pdf>

Plataformas y alquiler:

- Infobae — retiro del proyecto contra plataformas: <https://www.infobae.com/colombia/2026/02/02/gobierno-retiro-el-proyecto-que-afectaba-directamente-a-las-aplicaciones-de-transporte-y-sancionaba-a-los-usuarios/>
- Café Político — Proyecto de Ley 430 de 2026: <https://cafepolitico.com.co/proyecto-ley-regular-uber-didi-indrive-colombia/politica/>
- Colombia Move — alquilar un vehículo particular: <https://colombiamove.com/blog/alquilar-carro-moto-particular-colombia-contrato-seguro/>

Pico y placa:

- Alcaldía de Medellín — pico y placa: <https://www.medellin.gov.co/es/sala-de-prensa/noticias/la-nueva-rotacion-del-pico-y-placa-en-medellin-comenzara-a-regir-a-partir-del-lunes-3-de-agosto/>
- Colombia.com — pico y placa por ciudad: <https://www.colombia.com/actualidad/nacionales/pico-y-placa-en-bogota-cali-y-medellin-durante-enero-de-2026-557952>

Seguridad vial y depreciación:

- Bogotá — kit de carretera: <https://bogota.gov.co/mi-ciudad/movilidad/que-debe-tener-un-kit-de-carretera-de-un-vehiculo-bogota-colombia>
- Estatuto Tributario art. 137: <https://estatuto.co/137>
- Oficio DIAN 1931 de 2025 (art. 137 vigente): <https://normograma.dian.gov.co/dian/compilacion/docs/oficio_dian_1931_2025.htm>
- Portafolio — costo real de un carro: <https://www.portafolio.co/negocios/vehiculo/el-monedero-cuanto-le-costaria-realmente-tener-un-carro-o-una-moto-484955>
- Grupo R5 — guía Fasecolda: <https://www.grupor5.com/blog/movilidad/guia-de-valores-fasecolda>
