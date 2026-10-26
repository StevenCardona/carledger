> **Reglas que prevalecen** (diseño final §11): F2-03 — p25/mediana/p75; muestra mínima 30 vehículos mismo modelo año ±2; >=3 meses; solo consent_aggregate_at; desbloqueo usuario con C2 y >=1 vehículo con >=3 meses.

# Spec: Comparador de costos por modelo

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-02` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-05`, `web-services-10`, `web-services-03` |

## Objetivo

Exponer rangos de costo de mantenimiento (y opcionalmente tenencia) para vehículos del mismo modelo/generación, a partir de datos agregados y anonimizados de usuarios con consentimiento.

## Resultado esperado

Endpoint(s) de lectura que, dado un `modelId` o `trimId`, devuelven percentiles o min/p50/max de gastos de mantenimiento en un periodo, solo si la muestra supera un umbral mínimo.

## Alcance

- Agregación solo lectura sobre `core` (vistas o consultas; sin escribir en esquema `insights` obligatorio en este spec).
- Umbral mínimo de muestra (configurable; p. ej. N ≥ 10 vehículos o M gastos).
- Filtro por generación/año si el modelo lo permite.
- Respuesta con `sampleSize` y rangos; sin placas ni `userId`.

## Fuera de alcance

- Bot o buscador (Fase 3).
- Simulador (`web-services-f2-03`).
- Panel de administración de benchmarks.

## Tecnologías

ASP.NET Core, EF Core / SQL, Redis opcional (TTL 1 h alineado al DDS para benchmarks).

## Contrato

Publicar en `api.md`. Ejemplo de forma: `GET /insights/maintenance-costs?modelId=&fromYear=&toYear=`.

## Interfaz y lógica

Query agregada; si `sampleSize` < umbral → `200` con `insufficientSample: true` y rangos `null`.

## Validaciones

- Usuario autenticado y perfil completo.
- Parámetros de modelo/año válidos.

## Estados

`200`; `400`; `401`/`403`.

## Caché

`cl:{env}:benchmark:maintenance:{modelId}:…` TTL ~1 h.

## Seguridad

Solo agregados; consentimiento de datos para inclusión en el pool (reutilizar flag de Ley 1581 / campo de consentimiento existente). No exponer identificadores personales.

## Criterios de aceptación

- [ ] Con muestra suficiente se devuelven rangos coherentes.
- [ ] Bajo el umbral no se inventan cifras.
- [ ] Ningún payload incluye placa o user id.
- [ ] Contrato en `api.md`.

## Pruebas mínimas

- Modelo con muestra ≥ umbral.
- Modelo sin datos.
- Usuario sin consentimiento excluido del agregado (si aplica el filtro).
