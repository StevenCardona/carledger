# Contrato HTTP — `web-services` (`/api/v1`)

Fuente de verdad del contrato REST del dominio. Los specs listan rutas; el detalle de request/response vive aquí. Modelo de tablas: [`modelo-de-datos.md`](modelo-de-datos.md).

Estado: **publicado** = implementado y usable; **previsto** = contrato acordado, aún sin controlador.

## Convenciones

- Prefijo: `/api/v1`. Ejemplo: `GET /vehicles` se publica como `GET /api/v1/vehicles`.
- Auth: `Authorization: Bearer` = JWT de sesión de Clerk. `web-services` solo valida (JWKS); no emite tokens.
- Respuesta siempre con el sobre:

```json
{
  "data": {},
  "messages": [{ "code": "EXAMPLE", "text": "Human-readable message." }],
  "statusCode": 200
}
```

- `data` es `null` cuando no hay carga útil. `messages` es siempre un arreglo (vacío si no hay nada que decir).
- JSON en camelCase. Montos: número decimal + `currency` (`COP` por defecto). Fechas: ISO-8601.
- Guids como string UUID.
- Soft-deleted no aparecen en listados.
- Códigos habituales: `200`, `201`, `400`, `401`, `403`, `404`, `409`, `413`, `500`.

### Decisiones de producto (MVP)

- Mercado: Colombia (COP, DANE, SOAT / tecnomecánica / pico y placa).
- Ingresos: un registro ligado a la actividad del vehículo. Conductores y repartos fuera de Fase 1.
- Consentimiento Ley 1581: pantalla de onboarding (`PUT /users/me`), no metadata de Clerk.
- Redis: cache-aside; sin Redis las lecturas siguen desde PostgreSQL.
- Perfil incompleto (`cityId` o consentimiento ausentes): desde el spec de vehículos, las rutas de dominio responden `403` con código `PROFILE_INCOMPLETE`. Excepciones: health, `users/me` y el webhook Clerk cuando exista.

### Redis (claves)

Formato: `cl:{entorno}:{dominio}:{id}`.

| Dominio | TTL | Quién escribe / invalida |
| --- | --- | --- |
| `catalog:*` | 24 h | Spec 03 (lectura); invalidación al recargar seed |
| `vehicle-summary:{vehicleId}:{rango}` | 5 min | Spec 10 fórmulas publicadas; cache-aside Redis diferido (`docs/pendientes/backend.md`); invalidan specs 05–07 al mutar eventos |
| `pico-placa`, `fuel-price`, `tariffs` | ver DDS | Spec 11 |

---

## Publicados

### `GET /health`

| | |
| --- | --- |
| Auth | Anónimo |
| Estado | Publicado |
| `data` | Estado del servicio (p. ej. `{ "status": "ok" }`) |
| Códigos | `200` |

### `GET /secure`

| | |
| --- | --- |
| Auth | JWT |
| Estado | Publicado (stub de prueba JWT) |
| `data` | Confirmación mínima de identidad |
| Códigos | `200`, `401` |

### `GET /users/me`

| | |
| --- | --- |
| Auth | JWT |
| Estado | Publicado |
| Comportamiento | Alta JIT: si no hay fila `users` para el `sub`, la crea con email/nombre del token |
| Códigos | `200`, `401` |

`data`:

```json
{
  "id": "uuid",
  "clerkUserId": "user_...",
  "displayName": "string | null",
  "email": "string | null",
  "phone": "string | null",
  "countryCode": "CO",
  "cityId": "uuid | null",
  "dataConsentGranted": false,
  "dataConsentGrantedAt": "ISO-8601 | null",
  "profileComplete": false
}
```

`profileComplete` = ciudad presente y consentimiento concedido.

### `PUT /users/me`

| | |
| --- | --- |
| Auth | JWT |
| Estado | Publicado |
| Códigos | `200`, `400`, `401` |

Body (la identidad sale del JWT; no reenviar `clerkUserId`):

```json
{
  "cityId": "uuid",
  "phone": "string | null",
  "dataConsentGranted": true
}
```

`data`: mismo shape que `GET /users/me`. Validaciones: `cityId` debe existir en `cities` (activo); si `dataConsentGranted` es true, el servidor fija `dataConsentGrantedAt`.

### `POST /webhooks/clerk`

| | |
| --- | --- |
| Auth | Firma Svix |
| Estado | Diferido — ver `docs/pendientes/backend.md` |
| Eventos previstos | `user.created`, `user.updated`, `user.deleted` |

---

## Publicado — catálogo (`web-services-03`)

Todos autenticados. Lectura desde PostgreSQL. Cache-aside Redis 24 h diferido (`docs/pendientes/backend.md`). El seed demo deja un camino marca → modelo → trim; `CatalogReferenceSeeder` asegura DIVIPOLA y los cuatro tipos de servicio.

### `GET /catalog/makes`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `401` |

`data`: arreglo de `{ "id", "code", "name" }`.

### `GET /catalog/models?makeId=`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `400`, `401` |

Query: `makeId` (uuid, obligatorio). `data`: `{ "id", "makeId", "code", "name" }[]`. `400` si `makeId` inválido o no existe.

### `GET /catalog/trims?modelId=`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `400`, `401` |

Query: `modelId` (uuid, obligatorio). `data`: trim con años, motor, cilindraje, combustible, transmisión, consumo oficial. `400` si `modelId` inválido o no existe.

### `GET /catalog/vehicle-classes`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `401` |

`data`: `{ "id", "code", "name", "group" }[]`.

### `GET /catalog/service-types`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `401` |

`data`: `{ "id", "code", "name" }[]` (particular, público, oficial, diplomático).

### `GET /catalog/cities?q=`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `400`, `401` |

Query: `q` opcional (búsqueda por nombre o código DANE). `data`: `{ "id", "daneCode", "name", "departmentId", "departmentName" }[]` (DIVIPOLA).

### `GET /catalog/expense-categories`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `401` |

`data`: `{ "id", "code", "name", "group" }[]`.

---

## Publicados — vehículos (`web-services-04`)

Exigen JWT + perfil completo (`403` `PROFILE_INCOMPLETE` si no). Ownership activo obligatorio; acceso ajeno → `404`.

### `GET /vehicles`

`data`: arreglo de vehículos del usuario con **resumen del mes calendario en curso** embebido (evita N llamadas a summary):

```json
[
  {
    "id": "uuid",
    "plate": "ABC123",
    "displayName": "Suzuki Swift Dzire",
    "modelYear": 2019,
    "makeName": "Suzuki",
    "modelName": "Swift Dzire",
    "trimName": "string | null",
    "className": "Automóvil",
    "classGroup": "light | moto | …",
    "status": "active",
    "color": "string | null",
    "fuelType": "gasoline",
    "currentOdometer": 45000,
    "currentActivity": {
      "id": "uuid",
      "vehicleId": "uuid",
      "activityType": "personal",
      "platformOrClient": "string | null",
      "startedOn": "ISO-date",
      "endedOn": null
    },
    "upcomingReminderCount": 0,
    "photoUrl": "string | null",
    "monthSummary": {
      "from": "ISO-date",
      "to": "ISO-date",
      "totalExpenses": 0,
      "totalIncomes": 0,
      "profit": 0,
      "currency": "COP",
      "costPerKm": null
    }
  }
]
```

`monthSummary` usa las mismas fórmulas que `GET /vehicles/{id}/summary` para el mes calendario en curso (Colombia). Sin Redis, se calcula en vivo desde PostgreSQL.

`upcomingReminderCount`: recordatorios `pending` próximos (fecha vencida o dentro de 60 días, o odómetro dentro de 2.000 km, o sin disparador). Sirve para el KPI de vencimientos de la flota sin N llamadas a reminders.

`photoUrl`: URL de lectura de corta duración del adjunto `vehicle_photo` más reciente del vehículo, o `null` si no hay foto.

### `POST /vehicles`

Crea `vehicles` + `vehicle_ownerships` (activo) + `vehicle_activities` (actividad inicial). `201`.

Body (orientativo):

```json
{
  "trimId": "uuid | null",
  "makeId": "uuid",
  "modelId": "uuid",
  "vehicleClassId": "uuid",
  "serviceTypeId": "uuid",
  "plate": "ABC123",
  "vin": "string | null",
  "engineNumber": "string | null",
  "chassisNumber": "string | null",
  "modelYear": 2019,
  "color": "string | null",
  "displacementCc": 1200,
  "fuelType": "gasoline",
  "capacity": 5,
  "registrationCityId": "uuid | null",
  "registrationDate": "ISO-date | null",
  "currentOdometer": 0,
  "purchaseDate": "ISO-date | null",
  "purchasePriceAmount": 0,
  "purchasePriceCurrency": "COP",
  "activity": {
    "activityType": "personal",
    "platformOrClient": "string | null",
    "startedOn": "ISO-date"
  }
}
```

`makeId`, `modelId` y `fuelType` son obligatorios. `trimId` es opcional; si viene, debe pertenecer a `modelId` (si faltan make/model coherentes con el trim, el servidor los rellena desde el trim). `409` placa duplicada entre activos. `400` odómetro menor que 0, `fuelType` vacío o FKs inexistentes / inconsistentes.

### `GET /vehicles/{id}`

Detalle del vehículo + actividad vigente + ownership activo (sin historial completo de ownership en MVP). Incluye `makeId` y `modelId` persistidos en el vehículo (y, si hay trim, nombres resueltos desde catálogo) para selects encadenados en edición. Incluye `photoUrl` (misma regla que en el listado). `404` si no es propietario activo.

### `PUT /vehicles/{id}`

Actualiza campos declarados (incluye `makeId`, `modelId`, `trimId`, `fuelType`). Escribe una fila en `vehicle_field_changes` por cada campo modificado. No cambia ownership. Mismas reglas de catálogo y `fuelType` que en `POST`.

### `DELETE /vehicles/{id}`

Soft delete: fija `deleted_at` y `status = inactive`. El listado deja de mostrarlo. Historial de eventos se conserva.

### `POST /vehicles/{id}/activities`

Cierra la actividad vigente (`ended_on` = hoy) y abre una nueva. Body: `{ "activityType", "platformOrClient", "startedOn" }`. `201`. Necesario para ingresos del spec 07.

### `GET /vehicles/{id}/activities`

Listado de actividades del vehículo (historial).

---

## Publicados — gastos (`web-services-05`)

Exigen JWT + perfil completo. Ownership activo vía el vehículo; acceso ajeno → `404`.

### `GET /vehicles/{id}/expenses?from=&to=`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Query: rango de fechas opcional (`from`, `to`, inclusive sobre `event_date`). `data`: lista de gastos (sin soft-deleted), cada uno con categoría, monto, fecha, odómetro y `maintenance` opcional.

### `POST /vehicles/{id}/expenses`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `201`, `400`, `401`, `403`, `404` |

Body:

```json
{
  "categoryId": "uuid",
  "amount": 150000,
  "currency": "COP",
  "date": "ISO-date",
  "odometer": 45100,
  "description": "string | null",
  "providerName": "string | null",
  "paymentMethod": "cash | card | transfer | other | null",
  "attachmentId": "uuid | null",
  "maintenance": {
    "type": "preventive | corrective",
    "notes": "string | null",
    "items": [
      {
        "itemType": "labor | part",
        "description": "string",
        "quantity": 1,
        "unitPrice": 0,
        "currency": "COP"
      }
    ]
  }
}
```

`maintenance` opcional. Fecha no futura (calendario Colombia). Actualiza `current_odometer` si el odómetro del evento es mayor. Invalida caché de summary (`cl:{env}:vehicle-summary:{vehicleId}:*`; no-op sin Redis). `201`. `400` con `ODOMETER_REGRESSION` si el odómetro baja respecto al actual del vehículo.

### `PUT /expenses/{id}` / `DELETE /expenses/{id}`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Update (reemplaza `maintenance` si se envía; `null` lo elimina) y soft delete. Ownership vía el vehículo del gasto. Invalidan summary. Borrar un gasto no baja el odómetro del vehículo. Si el gasto tiene `fuel_log` ligado (tanqueo), el soft delete también retira ese `fuel_log` en la misma operación.

---

## Publicados — combustible (`web-services-06`)

Exigen JWT + perfil completo. Ownership activo vía el vehículo; acceso ajeno → `404`.

### `GET /vehicles/{id}/fuel-logs`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

`data`: lista de tanqueos (sin soft-deleted), cada uno con `id`, `expenseId`, `date`, `odometer`, `gallons`, `pricePerGallon`, `amount`, `currency`, `isFullTank`, `fuelType`.

### `POST /vehicles/{id}/fuel-logs`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `201`, `400`, `401`, `403`, `404` |

Crea `fuel_logs` + `expenses` de categoría combustible (`code = fuel`) en la misma transacción.

Body:

```json
{
  "date": "ISO-date",
  "odometer": 45200,
  "gallons": 8.5,
  "pricePerGallon": 14500,
  "isFullTank": true,
  "fuelType": "corriente | extra | diesel | gas"
}
```

Monto del gasto = `gallons × pricePerGallon` (redondeo a 2 decimales COP, `AwayFromZero`). Fecha no futura (calendario Colombia). Actualiza `current_odometer` si el odómetro del evento es mayor. `400` con `ODOMETER_REGRESSION` si el odómetro baja. Invalida summary. Consumo km/galón entre dos tanques llenos se calcula en `GET .../summary` (spec 10).

---

## Publicados — ingresos (`web-services-07`)

Exigen JWT + perfil completo. Ownership activo vía el vehículo; acceso ajeno → `404`.

### `GET /vehicles/{id}/incomes?from=&to=`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

`data`: lista de ingresos (sin soft-deleted), cada uno con `id`, `vehicleId`, `activityId`, `amount`, `currency`, `date`, `period`, `description`, `odometer`. `from`/`to` opcionales; `from` > `to` → `INVALID_DATE_RANGE`.

### `POST /vehicles/{id}/incomes`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `201`, `400`, `401`, `403`, `404` |

```json
{
  "amount": 200000,
  "currency": "COP",
  "date": "ISO-date",
  "period": "daily | weekly | monthly | contract",
  "description": "string | null",
  "activityId": "uuid | null",
  "odometer": null
}
```

Monto > 0. Periodo en enum cerrado. Fecha no futura (calendario Colombia). Si no se envía `activityId`, se usa la actividad vigente (`ACTIVITY_NOT_FOUND` si no hay). Si se envía, debe pertenecer al vehículo (`ACTIVITY_INVALID`). Odómetro opcional con `ODOMETER_REGRESSION` si baja; si es mayor, actualiza `current_odometer`. Soft delete vía `DELETE /incomes/{id}`. `PUT /incomes/{id}` para edición (mismas reglas). Invalida summary.

### `PUT /incomes/{id}` / `DELETE /incomes/{id}`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Update y soft delete. Ownership vía el vehículo del ingreso. Invalidan summary. Borrar un ingreso no baja el odómetro del vehículo.

---

## Publicados — recordatorios y costos recurrentes (`web-services-08`)

Exigen JWT + perfil completo. Ownership activo vía el vehículo; acceso ajeno → `404`.

### `GET /vehicles/{id}/reminders`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

`data`: lista de recordatorios (sin soft-deleted). Pendientes primero; entre ellos, por proximidad (fecha Colombia si hay `dueDate`, km restante si solo hay odómetro; si hay ambos, la fecha manda y el km desempata). Completados y cancelados después.

### `POST /vehicles/{id}/reminders`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `201`, `400`, `401`, `403`, `404` |

Body alta:

```json
{
  "type": "soat | technomechanical | tax | insurance | oil | other",
  "dueDate": "ISO-date | null",
  "dueOdometer": "number | null",
  "notes": "string | null"
}
```

Al menos un disparador (fecha o km) → `TRIGGER_REQUIRED` si faltan ambos. `dueOdometer` ≥ odómetro actual (`ODOMETER_REGRESSION` si baja). Estado inicial `pending`.

### `PUT /reminders/{id}`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Cambio de estado (`pending` | `completed` | `cancelled`) y edición de tipo, disparadores y notas. La regla de km aplica solo si `dueOdometer` cambia a un valor menor que el odómetro actual (completar un recordatorio cuyo km ya quedó atrás no se rechaza).

### `GET /vehicles/{id}/recurring-costs` / `POST /vehicles/{id}/recurring-costs`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`/`201`, `400`, `401`, `403`, `404` |

Listado ordenado por `dueDate`. Body alta / edición:

```json
{
  "category": "soat | technomechanical | tax | insurance",
  "estimatedAmount": 0,
  "currency": "COP",
  "dueDate": "ISO-date",
  "frequency": "yearly | monthly | once"
}
```

Monto ≥ 0. `currency` por defecto `COP`.

### `PUT /recurring-costs/{id}`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Edición del costo recurrente. Ownership vía el vehículo.

---

## Publicados — adjuntos (`web-services-09`)

Exigen JWT + perfil completo (salvo la lectura de contenido local con token). Ownership activo vía el vehículo; acceso ajeno → `404`.

### `POST /attachments`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `201`, `400`, `401`, `403`, `404`, `413` |

`multipart/form-data`: `file`, `vehicleId`, `type` (`invoice` \| `document` \| `vehicle_photo`), `relatedEntityType?`, `relatedEntityId?`.

MIME allowlist: `image/jpeg`, `image/png`, `image/webp`, `application/pdf`. Tamaño máx. 5 MB. `vehicle_photo` solo admite imágenes (JPEG/PNG/WebP). `201` con `{ "id", "vehicleId", "type", "contentType", "sizeBytes", "url", "relatedEntityType", "relatedEntityId" }`. `url` es de corta duración (~15 min): SAS/presign en Azure/AWS, o URL de contenido con token cuando el proveedor es `local`.

La foto del vehículo no tiene columna en `vehicles`: se resuelve como el `vehicle_photo` más reciente; subir otra en edición reemplaza visualmente (gana la más nueva).

Almacenamiento detrás de `Storage:Provider` (`local` \| `azure` \| `aws`). Por defecto `local` escribe en `C:\car-ledger`.

### `GET /vehicles/{id}/attachments`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `401`, `403`, `404` |

Lista adjuntos del vehículo (sin soft-deleted), cada uno con metadatos y URL de lectura de corta duración. Ownership activo; acceso ajeno → `404`.

### `GET /attachments/{id}` / `DELETE /attachments/{id}`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `401`, `403`, `404` |

Metadatos (+ URL de lectura de corta duración) y soft delete del metadato + borrado del objeto. Solo propietario del vehículo. Un gasto solo puede referenciar un `attachmentId` del mismo vehículo.

### `GET /attachments/{id}/content?token=`

| | |
| --- | --- |
| Auth | Token de corta duración (sin JWT); usado por el proveedor `local` |
| Estado | Publicado |
| Códigos | `200`, `401`, `404` |

Stream del binario. En Azure/AWS los clientes usan la URL firmada de `GET /attachments/{id}`.

---

## Publicados — resumen (`web-services-10`)

Exigen JWT + perfil completo. Ownership activo; acceso ajeno → `404`.

### `GET /vehicles/{id}/summary?from=&to=`

| | |
| --- | --- |
| Auth | JWT Clerk + perfil completo |
| Estado | Publicado |
| Códigos | `200`, `400`, `401`, `403`, `404` |

Query: `from` y `to` (ISO-date), `from` ≤ `to`, rango máx. 366 días inclusivos. `400` `INVALID_DATE_RANGE` si el rango es inválido.

`data`:

```json
{
  "from": "...",
  "to": "...",
  "totalExpenses": 0,
  "totalIncomes": 0,
  "profit": 0,
  "currency": "COP",
  "kmDriven": 0,
  "costPerKm": null,
  "fuelConsumptionKmPerGallon": null
}
```

Fórmulas:

- `profit` = ingresos − gastos del periodo (tanqueos incluidos vía expenses).
- `kmDriven` = max − min odómetro entre gastos e ingresos del periodo que traigan lectura; `0` si no hay al menos dos lecturas.
- `costPerKm` = gastos ÷ km recorridos; `null` si no hay km.
- `fuelConsumptionKmPerGallon` = km entre el último par consecutivo de tanques llenos en el rango ÷ galones del segundo; `null` si hay menos de dos llenados o datos insuficientes.

Cálculo en vivo desde PostgreSQL. Cache-aside Redis 5 min diferido (`docs/pendientes/backend.md`).

---

## Previstos — referencia (`web-services-11`)

### `GET /reference/rules?cityId=&type=`

Usuario autenticado. `data`: reglas vigentes filtradas.

### `POST /admin/reference/rules`

Escritura con **clave de carga** (header de API key / secreto de configuración), no con un rol en `users`. Body: tipo, alcance (ciudad/departamento, clase/servicio), `parametersJson`, vigencia, fuente.

### `POST /admin/reference/rules/{id}/approve`

Misma autenticación de carga. Publica la regla e invalida claves Redis del dominio.

---

## Índice rápido

| Método | Ruta | Estado | Spec | Portal web (`web-ui`) |
| --- | --- | --- | --- | --- |
| GET | `/health` | Publicado | 01 | Operativo (sin UI) |
| GET | `/secure` | Publicado | 01 | Operativo (sin UI) |
| GET/PUT | `/users/me` | Publicado | 02 | Onboarding; sin pantalla de cuenta posterior |
| POST | `/webhooks/clerk` | Diferido | 02 / pendientes | N/A (servidor) |
| GET | `/catalog/makes` … `/catalog/cities` | Publicado | 03 | Alta/edición + onboarding |
| GET | `/catalog/expense-categories` | Publicado | 05 | Formulario de gasto |
| GET/POST | `/vehicles` | Publicado | 04 | Lista + alta |
| GET/PUT/DELETE | `/vehicles/{id}` | Publicado | 04 | Detalle, edición, baja |
| GET/POST | `/vehicles/{id}/activities` | Publicado | 04 | Edición + selector en ingreso |
| GET/POST | `/vehicles/{id}/expenses` | Publicado | 05 | Detalle + captura |
| PUT/DELETE | `/expenses/{id}` | Publicado | 05 | Editar/eliminar en detalle |
| GET/POST | `/vehicles/{id}/fuel-logs` | Publicado | 06 | Listar + alta; sin PUT fuel-logs |
| GET/POST | `/vehicles/{id}/incomes` | Publicado | 07 | Detalle + captura |
| PUT/DELETE | `/incomes/{id}` | Publicado | 07 | Editar/eliminar en detalle |
| GET/POST | `/vehicles/{id}/reminders` | Publicado | 08 | Pantalla + detalle |
| PUT | `/reminders/{id}` | Publicado | 08 | Completar |
| GET/POST | `/vehicles/{id}/recurring-costs` | Publicado | 08 | Listar + alta |
| PUT | `/recurring-costs/{id}` | Publicado | 08 | **Sin UI** (pendiente Fase 1) |
| POST/GET/DELETE | `/attachments`… | Publicado | 09 | Foto vehículo/gasto + preview |
| GET | `/vehicles/{id}/attachments` | Publicado | 09 | Usado en detalle |
| GET | `/attachments/{id}/content` | Publicado | 09 | Preview |
| GET | `/vehicles/{id}/summary` | Publicado | 10 | Home `/` + detalle |
| GET | `/reference/rules` | Previsto | 11 | Sin UI admin (correcto); lectura UI pendiente tras 11 |
| POST | `/admin/reference/rules`… | Previsto | 11 | Sin UI (API key de carga) |

Borrar un tanqueo en el portal: `DELETE /expenses/{id}` (el API limpia el `fuel_log` ligado). No hay `PUT/DELETE /fuel-logs`.
