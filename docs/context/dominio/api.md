# Contrato HTTP — `web-services` (`/api/v1`)

Fuente de verdad del contrato REST del dominio. Los specs listan rutas; el detalle de request/response vive aquí. Modelo de tablas: [`modelo-de-datos.md`](modelo-de-datos.md).

Estado: **publicado** = implementado y usable; **previsto / objetivo** = diseño final acordado, aún sin controlador (no tratar como publicado).

Fuente de producto: [`docs/carledger-diseno-final.md`](../../carledger-diseno-final.md).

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
- JSON en camelCase. Montos: número decimal + `currency` (`COP` por defecto). Fechas: ISO-8601. Zona de negocio: **America/Bogota**.
- Guids como string UUID.
- Soft-deleted no aparecen en listados.
- Códigos habituales: `200`, `201`, `400`, `401`, `403`, `404`, `409`, `413`, `422`, `500`.

### Decisiones de producto

**Vigente (línea base 01–10):**

- Mercado: Colombia (COP, DANE, SOAT / tecnomecánica / pico y placa).
- Ingresos: registro ligado a la actividad del vehículo.
- Consentimiento Ley 1581: onboarding (`PUT /users/me`).
- Acceso: propietario activo (`vehicle_ownerships`).
- Perfil incompleto → `403` `PROFILE_INCOMPLETE` en rutas de dominio (salvo health, `users/me`, webhook).

**Objetivo (diseño final):** ingresos del vehículo (`activity_id` opcional); pendientes unificados; acceso por membresía (B-01); C2 datos anónimos; Redis F1-02; ver sección **Objetivo del diseño final** al final.

### Redis (claves)

Prefijo de entorno: `cl:{entorno}:` delante del nombre de clave de producto.

| Clave de producto (prefijo `cl:{env}:`) | TTL |
| --- | --- |
| `catalog:{kind}` | 24 h |
| `summary:{vehicleId}:{periodKey}`, `dashboard:{userId}:{scopeKey}:{periodKey}` | 5 min |
| `rules:{type}:{cityId}` | 24 h |

Sin Redis → PostgreSQL. Invalidación al mutar movimientos/kilometraje (`summary` + `dashboard` del usuario) o al aprobar reglas (`rules:*`).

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
| Comportamiento | Alta JIT race-safe (`ON CONFLICT`); reingreso soft-deleted (F1-05) sin restaurar vehículos |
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
  "consentVersion": "string | null",
  "consentAggregateAt": "ISO-8601 | null",
  "profileComplete": false
}
```

`profileComplete` = ciudad presente y consentimiento C1 concedido. C2 (`consentAggregateAt`) es opcional.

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
  "dataConsentGranted": true,
  "consentAggregateGranted": false
}
```

`data`: mismo shape que `GET /users/me`. Validaciones: `cityId` debe existir en `cities`; `dataConsentGranted` debe ser true (C1). Si `consentAggregateGranted` es true, el servidor fija `consentAggregateAt`; si es false, lo deja en null. También guarda `consentVersion` vigente.

### `POST /webhooks/clerk`

| | |
| --- | --- |
| Auth | Firma Svix (`svix-id`, `svix-timestamp`, `svix-signature`); secreto `Clerk:WebhookSecret` o env `CLERK_WEBHOOK_SECRET` |
| Estado | Publicado (F1-03 / web-services-12) |
| Eventos | `user.created` (ensure JIT), `user.updated` (email/nombre), `user.deleted` (soft delete + revoca membresías; vehículos de único propietario → `inactive`) |
| Códigos | `200`, `400` (firma o cuerpo inválido) |
| Notas | Idempotente. Anonimización de datos personales a los 30 días: documentada; job diferido. Eventos no soportados → `200` ignorados. |

`GET/PUT /users/me` (F1-04/05/07): alta JIT con `ON CONFLICT (clerk_user_id) DO NOTHING`; reingreso de soft-deleted reactiva sin restaurar vehículos y fuerza onboarding (`profileComplete = false`). `PUT` acepta `consentAggregateGranted` (C2 opcional) y persiste `consentVersion` / `consentAggregateAt`.

---

## Publicado — catálogo (`web-services-03`)

Todos autenticados. Lectura desde PostgreSQL. Cache-aside Redis 24 h vía `ICachePort` (`catalog:makes`, `catalog:cities`, …); sin Redis se lee de PostgreSQL. El seed demo deja un camino marca → modelo → trim; `CatalogReferenceSeeder` asegura DIVIPOLA y los cuatro tipos de servicio.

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

### `POST /vehicles/{id}/profile-card/dismiss`

UX-08 «Ahora no»: fija `profile_card_dismissed_at` (idempotente). `200` con `{ vehicleId, profileCardDismissedAt }`.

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

`data`: lista de tanqueos (sin soft-deleted), cada uno con `id`, `expenseId`, `date`, `odometer`, `gallons`, `pricePerGallon`, `amount`, `currency`, `isFullTank`, `fuelType`, `stationProviderId`.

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
  "amount": 123250,
  "pricePerGallon": 14500,
  "isFullTank": true,
  "fuelType": "regular | extra | diesel | gnv | electric",
  "stationProviderId": "uuid|null",
  "stationProviderName": "Estación XYZ"
}
```

Preferir `amount` (total); `pricePerGallon` se calcula como total ÷ galones (2 decimales). Acepta `providerId`/`providerName` como alias de estación. `fuelType` default `regular` (alias legacy `corriente`/`gas` → `regular`/`gnv`). Find-or-create de proveedor tipo `fuel_station`. Fecha no futura (calendario Colombia). Actualiza `current_odometer` si el odómetro del evento es mayor. Invalida summary.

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

Cache-aside Redis 5 min (`summary:{vehicleId}:{periodKey}`); sin Redis se calcula en vivo desde PostgreSQL.

---

## Publicado — referencia (`web-services-11`, F1-01/02)

Cache-aside Redis (`ICachePort`): `catalog:{kind}` 24 h, `summary:…` / `dashboard:…` 5 min, `rules:{type}:{cityId}` 24 h. Prefijo `cl:{env}:`. Sin Redis → PostgreSQL.

### `GET /reference/rules?type=&cityId=&vehicleClassId=&asOf=`

| | |
| --- | --- |
| Auth | JWT Clerk |
| Estado | Publicado |
| Códigos | `200`, `400`, `401` |

`data`: arreglo de reglas **aprobadas** y vigentes: `{ id, type, cityId, departmentId, vehicleClassId, serviceTypeId, params, validFrom, validTo, source }`. Tipos: `pico_y_placa`, `soat_rate`, `tecnomecanica_rule`, `fuel_price`, `vehicle_tax_rate`. `asOf` opcional (hoy Colombia).

### `POST /admin/reference/rules`

| | |
| --- | --- |
| Auth | `X-Api-Key` = `Reference:ApiKey` (comparación en tiempo constante). Sin JWT admin. |
| Estado | Publicado |
| Códigos | `201`, `400`, `401` |

Body: `{ type, cityId?, departmentId?, vehicleClassId?, serviceTypeId?, parameters?, validFrom, validTo?, sourceUrl?, sourceHash? }`. Crea borrador (`approvedAt` null).

### `POST /admin/reference/rules/{id}/approve`

| | |
| --- | --- |
| Auth | Misma `X-Api-Key` |
| Estado | Publicado |
| Códigos | `200`, `401`, `404` |

Aprueba la regla, cierra la anterior abierta del mismo alcance (`validTo`) e invalida `rules:*`.

---

## Índice rápido

| Método | Ruta | Estado | Spec | Portal web (`web-ui`) |
| --- | --- | --- | --- | --- |
| GET | `/health` | Publicado | 01 | Operativo (sin UI) |
| GET | `/secure` | Publicado | 01 | Operativo (sin UI) |
| GET/PUT | `/users/me` | Publicado | 02 | Onboarding; sin pantalla de cuenta posterior |
| POST | `/webhooks/clerk` | Publicado | 12 | N/A (servidor) |
| GET | `/catalog/makes` … `/catalog/cities` | Publicado | 03 | Alta/edición + onboarding |
| GET | `/catalog/expense-categories` | Publicado | 03/05 | Solo activas (fuel\|maintenance\|documents\|other) |
| GET | `/catalog/expense-concepts` | Publicado | 03 | Siete conceptos; `[{ code, label, categoryCode }]` |
| GET/POST | `/vehicles` | Publicado | 04 | Lista + alta; customMake/customModel; nextPending |
| GET/PUT/DELETE | `/vehicles/{id}` | Publicado | 04 | Detalle, edición; DELETE `?reason=` |
| PATCH | `/vehicles/{id}/odometer` | Publicado | 04 | Actualizar km |
| POST | `/vehicles/{id}/profile-card/dismiss` | Publicado | 04 | Completa tu ficha · Ahora no |
| GET/POST | `/vehicles/{id}/activities` | Publicado | 04 | Edición + selector opcional en ingreso |
| GET/POST | `/vehicles/{id}/expenses` | Publicado | 05 | Body `conceptCode` (sin categoryCode); 422 combustible |
| PUT/DELETE | `/expenses/{id}` | Publicado | 05 | Editar/eliminar; PUT con `conceptCode` |
| GET/POST | `/vehicles/{id}/fuel-logs` | Publicado | 06 | Listar + alta |
| PUT | `/fuel-logs/{id}` | Publicado | 06 | Editar tanqueo |
| GET/POST | `/vehicles/{id}/incomes` | Publicado | 07 | `activityId` nullable; periodo opcional |
| PUT/DELETE | `/incomes/{id}` | Publicado | 07 | Editar/eliminar |
| GET/POST | `/vehicles/{id}/pending-items` | Publicado | 08 | Sustituye reminders/recurring |
| GET | `/pending-items/upcoming` | Publicado | 08 | Dashboard / Home |
| PUT/DELETE | `/pending-items/{id}` | Publicado | 08 | |
| POST | `/pending-items/{id}/complete` | Publicado | 08 | Crea gasto + siguiente si hay repetición |
| POST/GET/DELETE | `/attachments`… | Publicado | 09 | Foto vehículo/gasto + preview |
| GET | `/vehicles/{id}/attachments` | Publicado | 09 | Usado en detalle |
| GET | `/attachments/{id}/content` | Publicado | 09 | Preview |
| GET | `/vehicles/{id}/summary` | Publicado | 10 | Detalle; motor §6.6; incluye `health` (B-10) |
| GET | `/vehicles/{id}/annual-cost` | Publicado | 23 | Reserva mensual (miles COP) |
| GET | `/dashboard` | Publicado | 10 | Home; payload diseño §8.2 |
| GET | `/movements` | Publicado | 10 | Historial cursor; kind expense\|fuel\|income |
| GET | `/reference/rules` | Publicado | 11 | Sin UI admin (correcto); lectura UI/estado reglamentario tras F1-06 |
| POST | `/admin/reference/rules`… | Publicado | 11 | Sin UI (API key de carga) |
| POST | `/vehicles/{id}/members/invitations` | Publicado | 16 | Invitación 7 días |
| POST | `/invitations/{token}/accept` | Publicado | 16 | |
| GET/PUT/DELETE | `/vehicles/{id}/members`… | Publicado | 16 | |
| GET/POST | `/providers` | Publicado | 17 | Autocompletado + find-or-create |
| GET/POST/PUT/DELETE | `/fleets`… | Publicado | 19 | Incluye `PUT …/vehicles` |
| GET/POST | `/vehicles/{id}/policies` | Publicado | 20 | Alta crea pendiente renovación |
| PUT/DELETE | `/policies/{id}` | Publicado | 20 | |
| GET/POST | `/vehicles/{id}/events` | Publicado | 21 | Eventos de historia |
| PUT/DELETE | `/events/{id}` | Publicado | 21 | |
| GET/POST | `/vehicles/{id}/income-schedules` | Publicado | 22 | Ingresos que se repiten |
| PUT/DELETE | `/income-schedules/{id}` | Publicado | 22 | `status: stopped` para detener |
| POST | `/admin/jobs/generate-income-schedules` | Publicado | 22 | X-Api-Key; job 02:00 Bogotá (invocable sin Hangfire) |
| POST | `/admin/maintenance-plans` | Publicado | 24 | X-Api-Key; carga plan referencia |
| GET | `/vehicles/{id}/maintenance-suggestions` | Publicado | 24 | Ítems del plan sin pendiente |
| POST | `/vehicles/{id}/maintenance-suggestions/{planItemId}/accept` | Publicado | 24 | Crea pendiente |
| POST | `/vehicles/{id}/imports` | Publicado | 26 | CSV preview ≤500 filas / 2 MB |
| POST | `/imports/{id}/confirm` | Publicado | 26 | Crea movimientos válidos |

Rutas retiradas (404): `…/reminders`, `/reminders/{id}`, `…/recurring-costs`, `/recurring-costs/{id}`. Migración `Phase1ExpansionB05ToB12` elimina `reminders_legacy` / `recurring_costs_legacy`.

Borrar un tanqueo: `DELETE /expenses/{id}` (limpia el `fuel_log` ligado) o editar con `PUT /fuel-logs/{id}`.

---

## Publicados — ampliación Fase 1 (B-04…B-12)

### Combustible estructurado (`web-services-18`)

Ver body de `POST /vehicles/{id}/fuel-logs` arriba: `stationProviderId` / `stationProviderName`, `fuelType` (`regular|extra|diesel|gnv|electric`), `pricePerGallon` calculado.

### Pólizas (`web-services-20`)

`GET/POST /vehicles/{id}/policies`, `PUT/DELETE /policies/{id}`. Body: `policyType` (`soat|all_risk|civil_liability|life|other`), `insurerProviderId`/`insurerProviderName`, `premiumTotal`, `paymentMode` (`single|installments`), `startsOn`, `endsOn`, etc. Alta crea pendiente `soat`/`insurance` con `dueDate = endsOn` y `repeatEveryMonths = 12`. Respuesta incluye `paidAmount` (suma de gastos con `policyId`).

### Eventos de historia (`web-services-21`)

`GET/POST /vehicles/{id}/events`, `PUT/DELETE /events/{id}`. `type`: `accident|inspection|modification|major_repair|ownership_change|other`. Adjuntos: `attachments` con `relatedEntityType = vehicle_event`.

### Ingresos repetidos (`web-services-22`)

`GET/POST /vehicles/{id}/income-schedules`, `PUT/DELETE /income-schedules/{id}`. `frequency`: `daily|weekly|monthly`; `includeSundays` (default true). Generación: `POST /admin/jobs/generate-income-schedules` (X-Api-Key) o el mismo use case a las 02:00 America/Bogota; idempotente por (`schedule_id`, `income_date`).

### Costo anual (`web-services-23`)

`GET /vehicles/{id}/annual-cost` → `{ annualEstimate, monthlyReserve, currency, breakdown[{ code, label, annual, source }] }` con `source` = `history|pending|policy|reference`. `monthlyReserve` = annual÷12 redondeado a miles.

### Plan de mantenimiento (`web-services-24`)

`POST /admin/maintenance-plans` (X-Api-Key). `GET …/maintenance-suggestions` y `POST …/accept` con `{ lastOdometerKm }`.

### Salud (`web-services-25`)

`GET /vehicles/{id}/summary` agrega `health: { level, correctiveShare, maintenanceCostPerKmTrend }` (`ok|attention|high`) con ≥6 meses de historia. Gastos: `isCorrective` (o `maintenance.type = corrective`).

### Importación (`web-services-26`)

`POST /vehicles/{id}/imports` (multipart CSV) → preview; `POST /imports/{id}/confirm`. Columnas: `fecha,tipo,concepto,valor,km,galones,descripcion,proveedor`. XLSX pendiente.

### Ficha compradores (`web-services-27`)

Campos en vehículo: `transmission` (`manual|automatic`), `engineCc` (= `displacementCc`), `previousOwnersCount`, `registrationCityId`, `hasGnv` en create/update/detalle.

---

## Objetivo del diseño final (no publicado)

Detalle y aceptación: diseño final §§7–9 y §14.

### Fase 1 — plataforma (cerrada en API: specs 11–15)

F1-01…F1-05 y F1-07 publicados arriba. F1-06 (estado reglamentario en Ficha) es UI. Idempotencia móvil: `Idempotency-Key` en POST de movimientos (24 h) — pendiente.

### Fase 1 — acceso y ampliación (IDs B-xx)

| Método | Ruta | Estado | Spec |
| --- | --- | --- | --- |
| POST | `/vehicles/{id}/members/invitations` | Publicado | 16 / B-01 |
| POST | `/invitations/{token}/accept` | Publicado | 16 / B-01 |
| GET/PUT/DELETE | `/vehicles/{id}/members`… | Publicado | 16 / B-01 |
| GET/POST | `/providers` | Publicado | 17 / B-03 |
| (gastos) | `providerId` / `providerName` / rating | Parcial | 17 / B-03 |
| (fuel-logs) | `stationProviderId`, `fuelType`, `pricePerGallon` | Publicado | 18 / B-04 |
| CRUD | `/fleets`… | Publicado | 19 / B-02 |
| CRUD | `/vehicles/{id}/policies`, `/policies/{id}` | Publicado | 20 / B-05 |
| CRUD | `/vehicles/{id}/events`, `/events/{id}` | Publicado | 21 / B-06 |
| CRUD | `/vehicles/{id}/income-schedules`… | Publicado | 22 / B-07 |
| GET | `/vehicles/{id}/annual-cost` | Publicado | 23 / B-08 |
| POST | `/admin/maintenance-plans` + suggestions | Publicado | 24 / B-09 |
| (summary) | `health` | Publicado | 25 / B-10 |
| POST | `/vehicles/{id}/imports`, `/imports/{id}/confirm` | Publicado | 26 / B-11 |
| (vehicles) | `transmission`, `engineCc`, `previousOwnersCount`, `hasGnv` | Publicado | 27 / B-12 |

### Fase 2+

Ver specs `fase-2/` y diseño §11–13 (hoja pública `/h/{slug}`, comparador, transferencia, export, etc.).
