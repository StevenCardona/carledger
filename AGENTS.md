# CarLedger — instrucciones para el agente

Cuando el usuario diga implementar / continuar / el siguiente, **no pidas la lista de archivos**. Resuelve el spec, lee y trabaja.

## Fuente de producto

1. [`docs/carledger-diseno-final.md`](docs/carledger-diseno-final.md) — manda  
2. [`docs/dds.md`](docs/dds.md)  
3. [`docs/context/`](docs/context/)  
4. Spec en `docs/specs/`

**Fases:** solo **1, 2, 3, 4**. No hay fase 1A/1B; IDs UX/B/F1 del diseño viven dentro de `fase-1/`.

## Al recibir el pedido

1. Spec nombrado → `docs/specs/README.md` + `build-plan.md`. Sin nombre → siguiente abierto en `progress-tracker.md` (Fase 1).
2. Leer: overview → architecture → ai-workflow-rules → spec → tracker.
3. Según proyecto: dominio + code-standards + library-docs (+ design system / ui-registry en UI).
4. Un spec y un proyecto por paso. No inventar comportamiento. UI: esqueleto → vacíos → API.
5. Al cerrar: tracker (+ estado-actual / contrato al Gate Fase 1); ui-registry si aplica; Git por proyecto en `dev`.

## Mapa

| Pedido | Carpeta |
| --- | --- |
| Cualquier trabajo Fase 1 web/API | `docs/specs/web-services|web-ui/fase-1/` |
| Móvil | `mobile-ui/fase-1/` tras ws **16–18** |
| Fase 2+ | `fase-2/` … `fase-4/` |

## No cambiar

- Diseño final / design system salvo pedido explícito.
- No `auth-service`. No paquetes fuera de library-docs.
- No móvil antes de ws 16–18.
