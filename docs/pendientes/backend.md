# Pendientes — backend (`web-services`)

Solo lo que aún falta implementar.

## Webhook Clerk (Svix)

- **Qué:** `POST /api/v1/webhooks/clerk` con firma Svix; eventos `user.created`, `user.updated`, `user.deleted`.
- **Validar:** secret de webhook en configuración; upsert/soft-delete por `clerk_user_id`.
- **Consecuencia si falta:** un cambio de correo o nombre en Clerk, o un usuario borrado en Clerk, no actualiza `users`. La fila local solo se crea o completa vía JIT + `PUT /users/me`.

Diferido desde el spec `web-services-02`.

## Redis cache-aside de catálogo (spec 03 diferido)

- **Qué:** cache-aside 24 h para lecturas de catálogo. Claves `cl:{env}:catalog:*` (makes, models:{makeId}, trims:{modelId}, classes, service-types, cities). Miss → PostgreSQL → set TTL. Invalidar al recargar seed / carga de catálogo.
- **Validar:** con Redis apagado o sin `Redis:Connection`, los GET siguen respondiendo `200` desde PostgreSQL; con Redis, la segunda lectura no vuelve a pegar a DB.
- **Cuándo:** al activar Redis en el entorno (también lo usan specs 10 summary y 11 reglas/tarifas).
- **Consecuencia si falta:** cada GET de catálogo consulta PostgreSQL. Con ~1.100 municipios el listado de ciudades sigue siendo viable; el filtro `q` se aplica en memoria.

## Redis cache-aside de vehicle-summary (spec 10 diferido)

- **Qué:** cache-aside 5 min para `GET /vehicles/{id}/summary` (y opcionalmente reutilizar clave para `monthSummary`). Clave `cl:{env}:vehicle-summary:{vehicleId}:{from}:{to}`. Miss → calcular desde PostgreSQL → set TTL. Hit → devolver sin ir a DB.
- **Invalidación:** ya existe `IVehicleSummaryCache.InvalidateAsync` (patrón `vehicle-summary:{vehicleId}:*`) disparada desde gastos, tanqueos e ingresos; hoy es no-op sin Redis. Al activar Redis, get/set en el puerto y que la invalidación borre el valor viejo.
- **Validar:** tras POST/PUT/DELETE de gasto, tanqueo o ingreso, el siguiente summary no sirve un payload cacheado previo.
- **Cuándo:** al activar Redis en el entorno (junto con catálogo y spec 11).
- **Consecuencia si falta:** cada summary y cada `monthSummary` se calculan en vivo desde PostgreSQL (comportamiento actual de `web-services-10`).

## Carrera en alta JIT

- **Qué:** dos `GET /users/me` concurrentes sin fila previa.
- **Validar:** el único de `clerk_user_id` gana; el segundo request debe recuperar la fila sin duplicar.
- **Consecuencia si no se maneja:** `409` o error 500 por violación de unicidad.

## Soft-delete y reingreso del mismo `sub`

- **Qué:** definir si un `users` soft-deleted se reutiliza al volver a autenticarse con el mismo Clerk id, o se bloquea.
- **Validar:** comportamiento explícito en el caso de uso JIT.
- **Consecuencia:** hoy los filtros globales ocultan la fila borrada; un reingreso puede intentar crear otra fila y chocar con el único de `clerk_user_id` (según cómo esté el índice con soft delete).
