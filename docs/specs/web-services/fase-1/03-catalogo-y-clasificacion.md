# Spec: Catálogo y clasificación

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-03` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-02` |

## Objetivo

Exponer el catálogo de marcas, modelos y versiones, y las tablas de clasificación (clase, tipo de servicio, ciudades DANE) como API de lectura autenticada con caché Redis.

## Resultado esperado

Endpoints GET del catálogo. Clase, servicio y actividad siguen siendo ejes separados (la actividad se gestiona en el spec de vehículos). El onboarding web puede dejar de usar la lista fija de ciudades.

## Alcance

- Las tablas ya existen desde `web-services-02`. El seed demo ya deja un camino marca → modelo → trim usable; **no rehacer ese seed**.
- Endpoints GET autenticados de catálogo.
- Cliente Redis + patrón cache-aside 24 h para lecturas de catálogo. Sin Redis, responder desde PostgreSQL.
- Ampliar seed de ciudades si hace falta para el onboarding (más allá de solo Bogotá), sin UI de admin.

## Fuera de alcance

- CRUD admin completo de catálogo vía UI.
- OCR de tarjeta de propiedad.
- CRUD de `vehicle_activities` (spec 04).
- Claves Redis de summary, pico y placa o tarifas (specs 10–11).

## Tecnologías

ASP.NET Core, EF Core, Redis (caché de catálogo), OpenAPI. Paquetes de `docs/context/web-services/library-docs.md`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `GET` | `/catalog/makes` |
| `GET` | `/catalog/models?makeId=` |
| `GET` | `/catalog/trims?modelId=` |
| `GET` | `/catalog/vehicle-classes` |
| `GET` | `/catalog/service-types` |
| `GET` | `/catalog/cities?q=` |

## Interfaz y lógica

1. Casos de uso de lectura por recurso.
2. Cache-aside: Redis → miss → DB → set TTL 24 h.
3. Respuestas sin filas soft-deleted.
4. Invalidar claves de catálogo al recargar seed (script o flag de Development).

## Validaciones

- `makeId` / `modelId` deben existir si se envían.
- Query inválida → `400`.

## Estados

`200` con lista (posiblemente vacía); `400` query inválida; `401` sin JWT.

## Caché

| Clave | TTL | Invalidación |
| --- | --- | --- |
| `cl:{env}:catalog:makes` | 24 h | Recarga de seed / carga de catálogo |
| `cl:{env}:catalog:models:{makeId}` | 24 h | Idem |
| `cl:{env}:catalog:trims:{modelId}` | 24 h | Idem |
| `cl:{env}:catalog:classes` / `service-types` / `cities` | 24 h | Idem |

## Seguridad

Endpoints autenticados con JWT válido. Sin escritura pública.

## Criterios de aceptación

- [x] Los GET de catálogo responden con datos del seed existente (al menos un camino marca → modelo → trim).
- [x] Los tres ejes de clasificación (clase, servicio; actividad en vehículos) no se mezclan en un solo campo.
- [ ] GET responde desde DB y luego desde caché; sin Redis no falla. — diferido (`docs/pendientes/backend.md`); hoy siempre desde PostgreSQL.
- [x] `GET /catalog/cities` permite sustituir la lista temporal del onboarding web (DIVIPOLA completo).
- [ ] Invalidar caché al recargar seed de catálogo. — diferido con Redis.

## Pruebas mínimas

- Listar makes/models/trims encadenados.
- Lectura desde PostgreSQL → 200 (Redis diferido).
- `GET /catalog/cities?q=` con DIVIPOLA sembrado.
