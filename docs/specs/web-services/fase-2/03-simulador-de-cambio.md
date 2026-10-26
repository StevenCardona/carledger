> **Reglas que prevalecen** (diseño final §11): F2-04 — Delta mensual/anual vs otro modelo; benchmarks F2-03 o etiqueta Referencia.

# Spec: Simulador de cambio de vehículo

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-03` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-f2-01`, `web-services-f2-02`, `web-services-10`, `web-services-11` |

## Objetivo

Estimar cuánto subiría o bajaría el costo mensual y anual si el usuario cambiara al vehículo objetivo, usando su uso de km y benchmarks/tarifas.

## Resultado esperado

Endpoint que compara el costo actual del vehículo del usuario contra un `modelId`/`trimId` (o vehículo hipotético) y devuelve delta mensual y anual.

## Alcance

- Entrada: vehículo actual del usuario + objetivo de catálogo (+ km/mes opcional).
- Componentes estimados: combustible (proyección), mantenimiento (benchmark), seguro/impuesto/SOAT si hay tarifas de referencia.
- Salida: `currentMonthlyCost`, `projectedMonthlyCost`, `deltaMonthly`, equivalentes anuales, desglose por componente, `insufficientData` por componente.

## Fuera de alcance

- Compra/venta real o transferencia (`web-services-f2-05`).
- UI (`web-ui-f2-03`).

## Tecnologías

ASP.NET Core, EF Core, reutilización de casos de uso f2-01/f2-02.

## Contrato

Publicar en `api.md`. Forma sugerida: `POST /vehicles/{id}/change-simulator` con body `{ targetModelId, targetTrimId?, kmPerMonth? }`.

## Interfaz y lógica

Orquestar lectura de summary/historial + proyección + benchmarks + tarifas; no persistir el resultado.

## Validaciones

Ownership; catálogo válido; perfil completo.

## Estados

`200`; `400`; `401`/`403`; `404`.

## Caché

No obligatorio; o TTL corto por (vehicleId, target).

## Seguridad

JWT + ownership; no filtrar datos de otros usuarios en el desglose.

## Criterios de aceptación

- [ ] Delta mensual/anual calculados y documentados.
- [ ] Componentes sin dato quedan marcados, no inventados.
- [ ] Solo el dueño del vehículo origen puede simular.
- [ ] Contrato en `api.md`.

## Pruebas mínimas

- Simulación con datos completos.
- Objetivo sin benchmark (insufficient en mantenimiento).
