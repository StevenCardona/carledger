> **Reglas que prevalecen** (diseño final §11): F2-03 — Mensaje vacío del diseño si no hay muestra; sin inventar percentiles.

# Spec: Comparador de costos (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-02` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-05`, `web-services-f2-02` |

## Objetivo

Permitir al usuario ver rangos de costo de mantenimiento de carros del mismo modelo/generación.

## Resultado esperado

Pantalla o panel (p. ej. desde detalle o alta) que consulta el comparador y muestra rangos + tamaño de muestra, o estado de muestra insuficiente.

## Alcance

- Selector de modelo/generación (prefill desde el vehículo actual).
- Visualización de min/p50/max (o equivalentes del API).
- Copy que explique que son agregados anónimos.

## Fuera de alcance

- Bot.
- Simulador (`web-ui-f2-03`).

## Tecnologías

Next.js, design system, cliente API.

## Contrato

Endpoint de `web-services-f2-02`.

## Interfaz y lógica

Esqueleto → fetch → rangos o empty de muestra. Sin datos inventados.

## Validaciones

Parámetros de catálogo válidos.

## Estados

Carga, muestra insuficiente, error, éxito.

## Caché

Query key por modelId/años.

## Seguridad

Ruta autenticada.

## Criterios de aceptación

- [ ] Rangos coinciden con el API.
- [ ] Muestra insuficiente no inventa números.
- [ ] No se muestran datos personales de otros usuarios.

## Pruebas mínimas

- Modelo con muestra.
- Modelo sin muestra.
