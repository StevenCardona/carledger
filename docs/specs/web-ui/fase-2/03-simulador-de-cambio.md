> **Reglas que prevalecen** (diseño final §11): F2-04 — Mostrar etiqueta Referencia cuando no hay benchmarks.

# Spec: Simulador de cambio de vehículo (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-03` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-f2-01`, `web-ui-f2-02`, `web-services-f2-03` |

## Objetivo

Pantalla para estimar el delta de costo mensual/anual al cambiar a otro modelo del catálogo.

## Resultado esperado

Flujo: vehículo actual → elegir objetivo (marca/modelo/trim) → opcional km/mes → ver desglose y deltas desde el API.

## Alcance

- Formulario de objetivo (catálogo).
- Resultado con desglose por componente y flags de insuficiencia.
- Entrada desde detalle del vehículo.

## Fuera de alcance

- Transferencia o publicación de venta.
- PDF del resultado (puede reutilizar export después).

## Tecnologías

Next.js, RHF+Zod, design system, cliente API.

## Contrato

Endpoint de `web-services-f2-03`.

## Interfaz y lógica

Wizard corto o panel → POST/GET simulador → cards de delta. Sin samples.

## Validaciones

Catálogo obligatorio; errores del API visibles.

## Estados

Carga, parcial (algunos componentes null), error, éxito.

## Caché

No cachear resultados de simulación de forma agresiva.

## Seguridad

Ruta autenticada.

## Criterios de aceptación

- [ ] Deltas mostrados coinciden con el API.
- [ ] Componentes insuficientes etiquetados.
- [ ] Design system (tendencias up/down).

## Pruebas mínimas

- Simulación completa.
- Objetivo sin benchmark.
