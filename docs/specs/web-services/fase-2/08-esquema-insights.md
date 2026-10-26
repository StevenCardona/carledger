# Spec: Esquema insights (agregados)

> Diseño final: **F2-11**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-08` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | F1-07 C2; volumen de datos; Gate Fase 1 |

## Objetivo

Esquema PostgreSQL `insights` con agregados anónimos (percentiles por modelo y categoría) recalculados cada noche solo con usuarios `consent_aggregate_at`.

## Resultado esperado

Job nocturno; lectura para comparador (F2-03); sin PII.

## Alcance

Tablas de benchmarks; job; muestra mínima alineada a F2-03.

## Fuera de alcance

Servicio Express separado; bot (F3-06).

## Tecnologías

EF / SQL jobs; schema `insights`.

## Contrato

Endpoints de lectura usados por comparador/simulador (publicar en api.md).

## Criterios de aceptación

Solo datos con C2; sin placa ni user id en insights.

## Pruebas mínimas

Job con fixtures consentidos / no consentidos.
