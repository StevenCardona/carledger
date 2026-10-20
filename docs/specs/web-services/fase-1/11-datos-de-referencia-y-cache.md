# Spec: Datos de referencia y caché

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-11` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-03`, `web-services-10` |

## Objetivo

Cargar por proceso controlado (API key de carga) reglas y tarifas de referencia de Colombia, y unificar el resto del patrón cache-aside Redis del dominio (pico y placa, precios, tarifas).

## Resultado esperado

Lecturas autenticadas de `regulatory_rules`. Escritura con clave de administración en configuración (no hay rol admin en `users`). Sin Redis el sistema sigue desde PostgreSQL.

## Alcance

- Tabla `regulatory_rules` ya existe.
- Endpoints de lectura autenticada y de escritura/aprobación con API key de carga.
- Convención de claves Redis documentada e implementada para: pico-placa, fuel-price, tariffs (catalog y vehicle-summary ya existen desde specs 03 y 10).
- Seed o carga manual inicial de al menos un ejemplo por tipo crítico (el demo ya tiene una regla de pico y placa).

## Fuera de alcance

- Panel web de administración.
- Scraping o IA como fuente.
- Ingesta automática programada (Fase 2).
- Benchmarks de Insights.
- Roles de usuario en la tabla `users`.

## Tecnologías

ASP.NET Core, EF Core, Redis, OpenAPI.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta | Quién |
| --- | --- | --- |
| `GET` | `/reference/rules?cityId=&type=` | Usuario autenticado |
| `POST` | `/admin/reference/rules` | API key de carga |
| `POST` | `/admin/reference/rules/{id}/approve` | API key de carga |

## Interfaz y lógica

Cache-aside: leer Redis → miss → DB → set con TTL. Al aprobar una regla nueva, invalidar la clave del dominio. Mantener reglas anteriores por vigencia.

## Validaciones

- JSON de parámetros validado por esquema según `rule_type`.
- `valid_from` ≤ `valid_to` (si hay to).
- Solo la clave de carga escribe.
- Rangos plausibles en carga (alerta soft si variación > 15%).

## Estados

`200`/`201`; `400`; `401`/`403`; `404`.

## Caché

| Dominio | TTL | Invalidación |
| --- | --- | --- |
| pico-placa | Hasta medianoche | Regla aprobada |
| fuel-price | 24 h | Precio nuevo |
| tariffs | 24 h | Tarifa aprobada |

Si Redis no está disponible: bypass a DB, log de degradación, sin fallar la request de lectura.

## Seguridad

- Escritura con secreto de carga en configuración.
- Lectura autenticada de reglas.
- No exponer hashes internos innecesarios al cliente.

## Criterios de aceptación

- [ ] Se puede cargar y aprobar una regla versionada con la API key de carga.
- [ ] La lectura usa caché y refleja el valor aprobado tras invalidación.
- [ ] Sin Redis, las lecturas siguen funcionando.
- [ ] Las claves siguen el formato `cl:{entorno}:{dominio}:{id}`.
- [ ] No existe UI de admin en este spec; solo API/carga.

## Pruebas mínimas

- Carga + aprobación + lectura.
- Firma/clave inválida rechazada.
- Bypass sin Redis.
