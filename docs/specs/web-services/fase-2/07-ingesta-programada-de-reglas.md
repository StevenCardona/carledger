> **Reglas que prevalecen** (diseño final §11): F2-08 — Jobs proponen borrador; aprobación humana con API key F1-01.

# Spec: Ingesta programada de reglas de referencia

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-07` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-11` |

## Objetivo

Automatizar la carga o actualización de reglas de referencia (pico y placa, precios de combustible, tarifas) desde fuentes configuradas, con aprobación o publicación controlada.

## Resultado esperado

Job(s) programados o disparados que proponen reglas nuevas (o actualizan borradores), reutilizando el flujo de aprobación del spec 11 (`POST /admin/reference/rules` + approve). Alertas cuando la variación supera umbral (p. ej. 15%).

## Alcance

- Worker/hosted service o endpoint interno protegido que ejecuta la ingesta.
- Adaptadores por fuente (al menos uno real o stub configurable: archivo, URL, API pública).
- Creación de reglas en estado pendiente; aprobación manual o auto-approve si la política lo permite (configurable).
- Invalidación Redis al publicar.
- Logging y métricas básicas de corridas.

## Fuera de alcance

- Panel web de admin (sigue siendo API key / ops).
- IA como extractor principal.
- Benchmarks de Insights.

## Tecnologías

ASP.NET Core, EF Core, Redis, scheduler (HostedService / cron externo documentado).

## Contrato

Reutilizar admin de `web-services-11`. Opcional: `POST /admin/reference/ingest/run` con API key para disparo manual.

## Interfaz y lógica

Fetch → mapear a `regulatory_rules` → validar JSON por `rule_type` → insertar pendiente → (opcional) approve → invalidate cache.

## Validaciones

Esquemas por tipo; vigencia; soft-alert si variación > 15% vs regla vigente.

## Estados

Corrida: success / partial / failed (logs). HTTP del disparo manual: `202`/`200`; `401`; `409` si ya corre.

## Caché

Misma invalidación que spec 11 al aprobar.

## Seguridad

Solo API key de carga / red privada; secretos de fuentes en configuración; no exponer keys en logs.

## Criterios de aceptación

- [ ] Una corrida crea o actualiza reglas sin romper lecturas públicas.
- [ ] Publicación invalida caché del dominio.
- [ ] Variación alta queda registrada (alerta).
- [ ] Sin Redis, el flujo sigue desde PostgreSQL.
- [ ] Documentado en `api.md` / ops.

## Pruebas mínimas

- Ingesta con fuente stub.
- Aprobación + lectura GET `/reference/rules`.
- Clave inválida rechazada.
