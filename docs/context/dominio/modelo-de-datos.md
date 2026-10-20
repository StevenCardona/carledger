# Modelo de datos — esquema `core`

Fuente de verdad del dominio en PostgreSQL. Identidad y sesión viven en Clerk; `users` es el perfil local enlazado por `clerk_user_id` (subject del JWT).

Convenciones: `Guid` como PK, snake_case, soft delete (`created_at`, `updated_at`, `deleted_at`) salvo `vehicle_field_changes` (append-only). Valores monetarios: columnas de monto + `currency` (COP por defecto).

Contrato HTTP: [`api.md`](api.md).

### Carpetas de código (por contexto)

| Contexto | Domain | Persistence |
| --- | --- | --- |
| Common | `Entities/Common/` | `Configurations/Common/` (`MoneyOwnership`) |
| Identity | `Entities/Identity/` | `Configurations/Identity/` |
| Geography | `Entities/Geography/` | `Configurations/Geography/` |
| Catalog | `Entities/Catalog/` | `Configurations/Catalog/` |
| Vehicles | `Entities/Vehicles/` | `Configurations/Vehicles/` |
| Expenses | `Entities/Expenses/` | `Configurations/Expenses/` |
| Incomes | `Entities/Incomes/` | `Configurations/Incomes/` |
| Operations | `Entities/Operations/` | `Configurations/Operations/` |
| Reference | `Entities/Reference/` | `Configurations/Reference/` |

## Diagrama de relaciones

```mermaid
erDiagram
  departments ||--o{ cities : has
  cities ||--o{ users : residence
  cities ||--o{ vehicles : registration
  vehicle_makes ||--o{ vehicle_models : has
  vehicle_models ||--o{ vehicle_trims : has
  vehicle_makes ||--o{ vehicles : make
  vehicle_models ||--o{ vehicles : model
  vehicle_classes ||--o{ vehicles : classifies
  vehicle_service_types ||--o{ vehicles : service
  vehicle_trims ||--o{ vehicles : optional_trim
  users ||--o{ vehicle_ownerships : owns
  vehicles ||--o{ vehicle_ownerships : history
  vehicles ||--o{ vehicle_activities : activities
  vehicles ||--o{ vehicle_field_changes : audit
  users ||--o{ vehicle_field_changes : changed_by
  vehicles ||--o{ expenses : has
  expense_categories ||--o{ expenses : categorizes
  expenses ||--o| maintenance_records : detail
  maintenance_records ||--o{ maintenance_items : lines
  expenses ||--o| fuel_logs : fuel
  vehicles ||--o{ fuel_logs : has
  vehicles ||--o{ incomes : has
  vehicle_activities ||--o{ incomes : activity
  vehicles ||--o{ reminders : has
  vehicles ||--o{ recurring_costs : has
  vehicles ||--o{ attachments : has
  attachments ||--o{ expenses : optional_receipt
  cities ||--o{ regulatory_rules : scope
  departments ||--o{ regulatory_rules : scope
  vehicle_classes ||--o{ regulatory_rules : scope
  vehicle_service_types ||--o{ regulatory_rules : scope
```

## Tablas

### `departments`

| Columna | Notas |
| --- | --- |
| `id` | PK |
| `code`, `name` | `code` único |
| auditoría / soft delete | sí |

### `cities`

| Columna | Notas |
| --- | --- |
| `id` | PK |
| `dane_code`, `name` | `dane_code` único |
| `department_id` | FK → `departments` |
| auditoría / soft delete | sí |

**Fuente de verdad en runtime:** PostgreSQL (`departments` / `cities`). El archivo embebido `Seed/Data/divipola.json` solo lo usa `CatalogReferenceSeeder` para cargar o asegurar filas en Development; ningún endpoint ni frontend lee ese JSON. `GET /catalog/cities` consulta la base.

### `users`

Perfil de dominio. No almacena secretos ni sesión.

| Columna | Notas |
| --- | --- |
| `id` | PK (`Guid`) |
| `clerk_user_id` | único; subject del JWT de Clerk |
| `display_name`, `email`, `phone` | opcionales; sincronizables desde Clerk |
| `country_code` | por defecto `CO` |
| `city_id` | FK → `cities`, nullable hasta onboarding |
| `data_consent_granted`, `data_consent_granted_at` | Ley 1581 |
| auditoría / soft delete | sí |

### Catálogo de vehículos

| Tabla | Columnas clave | Unicidad |
| --- | --- | --- |
| `vehicle_makes` | `code`, `name` | `code` |
| `vehicle_models` | `make_id`, `code`, `name` | (`make_id`, `code`) |
| `vehicle_trims` | `model_id`, `code`, `name`, años, motor, cilindraje, combustible, transmisión, consumo oficial | (`model_id`, `code`) |
| `vehicle_classes` | `code`, `name`, `group` (moto, liviano, pasajeros, carga) | `code` |
| `vehicle_service_types` | `code`, `name` (particular, público, oficial, diplomático) | `code` |

Tres ejes separados en el vehículo: clase física, tipo de servicio legal y actividad de uso (`vehicle_activities`).

### `vehicles`

| Columna | Notas |
| --- | --- |
| `make_id` | FK → `vehicle_makes`, nullable en esquema (obligatorio en alta/edición de API) |
| `model_id` | FK → `vehicle_models`, nullable en esquema (obligatorio en alta/edición de API) |
| `trim_id` | FK → `vehicle_trims`, nullable (versión opcional) |
| `vehicle_class_id`, `service_type_id` | FKs obligatorias |
| `plate` | única entre filas activas no borradas |
| `vin`, `engine_number`, `chassis_number` | opcionales |
| `model_year`, `color`, `displacement_cc`, `fuel_type`, `capacity` | declarados |
| `registration_city_id`, `registration_date` | matrícula |
| `current_odometer` | actualizado por eventos |
| `purchase_date`, `purchase_price_amount`, `purchase_price_currency` | compra |
| `status` | `active` / `sold` / `inactive` |
| `verification_status` | `unverified` en MVP |
| auditoría / soft delete | sí |

**Captura en UI (MVP):** lo esencial del alta es clase, servicio, placa, marca, modelo, año, odómetro, combustible y actividad. Versión/trim es opcional. Compra, ciudad de matrícula y color son opcionales útiles. VIN, motor, chasis, cilindraje y capacidad quedan en esquema pero fuera del flujo normal del wizard (no son necesarios para gestionar ni decidir el estado del vehículo).

### `vehicle_ownerships`

Historial de dueños. Un solo registro con `ended_on` null por vehículo (índice único filtrado).

| Columna | Notas |
| --- | --- |
| `vehicle_id`, `user_id` | FKs |
| `started_on`, `ended_on` | `ended_on` null = dueño actual |

### `vehicle_activities`

| Columna | Notas |
| --- | --- |
| `vehicle_id` | FK |
| `activity_type` | personal, taxi, plataforma, contrato, carga, otro |
| `platform_or_client` | opcional |
| `started_on`, `ended_on` | un activo (`ended_on` null) por vehículo |

Los ingresos se asocian a una actividad; no hay tabla aparte de categorías de ingreso.

### `vehicle_field_changes`

Append-only. Sin soft delete ni timestamps de auditoría estándar.

| Columna | Notas |
| --- | --- |
| `vehicle_id`, `user_id` | FKs (sin navegación en dominio para no chocar con soft delete) |
| `field_name` | campo modificado |
| `old_value`, `new_value` | texto |
| `changed_at` | momento del cambio |

### Gastos e ingresos

| Tabla | Rol |
| --- | --- |
| `expense_categories` | seed tipificado (`code`, `name`, `group`) |
| `expenses` | `vehicle_id`, `category_id`, monto/moneda, `event_date`, `odometer`, `provider_name` opcional, `payment_method` opcional (`varchar(64)`), `attachment_id` opcional |
| `maintenance_records` | 1:1 con `expenses`; tipo preventivo/correctivo |
| `maintenance_items` | líneas (mano de obra / repuesto) con precio unitario |
| `fuel_logs` | 1:1 con `expenses`; galones, precio/galón, tanque lleno, tipo combustible |
| `incomes` | `vehicle_id`, `activity_id`, monto, fecha, odómetro opcional, `period` |
| `recurring_costs` | SOAT, tecnomecánica, impuesto, seguro: monto estimado, vencimiento, frecuencia |

### Operación y referencia

| Tabla | Rol |
| --- | --- |
| `reminders` | disparador por fecha y/o km; estado pendiente/completado/cancelado |
| `attachments` | metadatos S3 (`storage_key`); el binario no vive en PostgreSQL |
| `regulatory_rules` | reglas versionadas (`rule_type`, ciudad/departamento, clase/servicio opcionales, `parameters_json` jsonb, vigencia, fuente, aprobación) |

## Índices estratégicos

Además de PK y únicos de negocio, la migración `CoreDomainIndexes` agrega índices de lectura del MVP:

| Tabla | Índices relevantes |
| --- | --- |
| `users` | único `clerk_user_id`; `email`; `city_id` |
| `cities` | único `dane_code`; `name` (búsqueda) |
| `vehicles` | placa única parcial (activo); `status` parcial; `registration_city_id`; `make_id`; `model_id` |
| `vehicle_ownerships` | un activo por vehículo; `(user_id, ended_on)`; `(vehicle_id, started_on)` |
| `vehicle_activities` | un activo por vehículo; `(vehicle_id, started_on)` |
| `vehicle_field_changes` | `(vehicle_id, changed_at)`; `(user_id, changed_at)` |
| `expenses` | `(vehicle_id, event_date)`; `(vehicle_id, category_id, event_date)`; `attachment_id` |
| `maintenance_items` | `(maintenance_record_id, item_type)` |
| `fuel_logs` | `(vehicle_id, event_date)`; `(vehicle_id, is_full_tank, event_date)` |
| `incomes` | `(vehicle_id, event_date)`; `(vehicle_id, activity_id, event_date)` |
| `reminders` | `(vehicle_id, status)`; `(vehicle_id, due_date)`; `(vehicle_id, due_odometer)` |
| `recurring_costs` | `(vehicle_id, due_date)`; `(vehicle_id, category)` |
| `attachments` | `(vehicle_id, attachment_type)`; `(related_entity_type, related_entity_id)` |
| `regulatory_rules` | `(rule_type, city_id, valid_from)`; `(rule_type, department_id, valid_from)`; `(vehicle_class_id, service_type_id)` |

Catálogo (`makes`/`models`/`trims`/`classes`/`service_types`/`expense_categories`): únicos por `code` o `(padre, code)`; el prefijo del compuesto cubre listados por padre.

## Seed demo (Development)

`Persistence/Seed/DemoDataSeeder` corre al arrancar en Development si `Seed:DemoData` es true (por defecto). Es idempotente: si existe `users.clerk_user_id = user_3Kn0y1h1c5abRPU0auq6xCKOYYW`, no vuelve a insertar.

Incluye camino marca → modelo → trim (Suzuki Swift Dzire, Honda CB 160), usuario Clerk de prueba Steven Cardona, dueños previos sintéticos, dos vehículos con historial de ownership, gastos/mantenimientos/combustible/ingresos/reminders/adjuntos metadatos y una regla de pico y placa. La geografía completa (DIVIPOLA: departamentos y municipios DANE) y los cuatro tipos de servicio (particular, público, oficial, diplomático) los asegura `CatalogReferenceSeeder` en cada arranque Development. `ColombiaVehicleCatalogSeeder` asegura un catálogo amplio de marcas y modelos del mercado colombiano (idempotente por `code`).

## Fuera de este esquema (por fase)

- Fase 2 / esquema `insights`: benchmarks, precios oficiales agregados.
- Fase 3: `parts`, `workshops`, verificaciones de identidad y de vehículo con documentos.

## Conexión

Runtime usa el connection string con pooler (`ConnectionStrings:CoreDb`). Migraciones EF usan el host directo (`ConnectionStrings:CoreDbMigrations`). Secretos solo en configuración local o variables de entorno; no en este documento.
