# CarLedger — instrucciones para el agente

Cuando el usuario diga implementar, empezar, continuar o cerrar un spec (o “el siguiente”), **no pidas la lista de archivos**. Resuelve el spec, lee lo que corresponde y trabaja. El usuario no tiene que recordarte design system, standards ni tracker.

## Al recibir el pedido

1. **Resolver el spec**
   - Si nombra uno (ej. “fundación de datos”, “lista de vehículos web”, `web-services-01`): localízalo en `docs/specs/` con el índice de `docs/specs/README.md` y el orden de `docs/context/build-plan.md`.
   - Si no nombra spec: toma el **siguiente abierto** en `docs/context/progress-tracker.md`.
   - Carpetas: `docs/specs/web-services/fase-1|fase-2/`, `docs/specs/web-ui/fase-1|fase-2/`, `docs/specs/mobile-ui/fase-1/` (fase-2 móvil = solo índice).

2. **Leer siempre (en este orden)**
   1. `docs/context/project-overview.md`
   2. `docs/context/architecture.md`
   3. `docs/context/ai-workflow-rules.md`
   4. El archivo del **spec activo**
   5. `docs/context/progress-tracker.md`

3. **Según el proyecto del spec**

   | Proyecto | Leer además |
   | --- | --- |
   | `web-services` | `docs/context/dominio/modelo-de-datos.md`, `docs/context/dominio/api.md`, `docs/context/web-services/code-standards.md`, `docs/context/web-services/library-docs.md` |
   | `web-ui` | `docs/context/dominio/api.md`, `docs/design/design-system.md`, `docs/context/web-ui/ui-registry.md`, `docs/context/web-ui/code-standards.md`, `docs/context/web-ui/library-docs.md` |
   | `mobile-ui` | `docs/context/dominio/api.md`, `docs/design/design-system.md`, `docs/context/mobile-ui/ui-registry.md`, `docs/context/mobile-ui/code-standards.md`, `docs/context/mobile-ui/library-docs.md` |

4. **Implementar**
   - Un solo spec y un solo proyecto por paso.
   - No inventar comportamiento: solo DDS (`docs/dds.md`), contexto y el spec activo.
   - Lo que ya define `docs/context/` o el design system **se aplica aunque el spec no lo repita** (ver “Reglas heredadas” en `docs/specs/README.md`).
   - UI: esqueleto y estados vacíos primero; **ningún payload de ejemplo en pantalla**; cableado al API después.
   - Dependencias solo las de `library-docs.md` del proyecto.

5. **Al cerrar el spec**
   - Actualizar `docs/context/progress-tracker.md`.
   - Si nace un componente de UI reutilizable: actualizar el `ui-registry.md` del proyecto.
   - Cumplir los criterios de aceptación del spec y los invariantes de `architecture.md`.
   - Aplicar el flujo **Git / ramas** (abajo): no hace falta que el usuario lo pida.

## Git / ramas

Repo **local** (sin remoto obligatorio). Rama de integración: `dev`.

Al **cerrar un spec** o al **empezar el siguiente**:

1. Revisar si hay cambios sin commit (`git status`).
2. Guardarlos en `dev` con commits **detallados y separados por proyecto** (`web-services`, `web-ui`, `mobile-ui`, docs si aplica). Mensajes en inglés.
3. Desde `dev` limpio, crear la rama del siguiente trabajo: `feature/<nn>-<english-slug>` (ej. `feature/05-expenses-and-vehicle-form`). El número sigue el siguiente par abierto en `progress-tracker` / `build-plan` (mismo número en web-services y web-ui cuando toque).
4. Trabajar el siguiente spec en esa feature branch.

**`main`:** no crear merge ni promoción automática. Solo merge a `main` si el usuario lo pide **explícitamente**.

Detalle: `docs/context/ai-workflow-rules.md` y `.cursor/rules/git-spec-branches.mdc`.

## Mapa rápido de specs

| Si el usuario dice… | Carpeta / pista |
| --- | --- |
| Fundación, modelo/usuario, catálogo, vehículos API, gastos, combustible, ingresos, recordatorios API, adjuntos, resumen, referencia/caché | `docs/specs/web-services/fase-1/` |
| Auth web, perfil, lista/detalle/alta, captura, recordatorios, Home/reportes | `docs/specs/web-ui/fase-1/` |
| Lo mismo en móvil / Expo / captura rápida | `docs/specs/mobile-ui/fase-1/` |
| Proyección, comparador, simulador, hoja de vida, transferencia, export, MFA | `docs/specs/*/fase-2/` |

Secuencia completa: `docs/context/build-plan.md`.

## Reglas que no cambian

- No modificar `docs/dds.md`, un spec ya cerrado ni `docs/design/design-system.md` salvo pedido explícito.
- No reintroducir `auth-service`; identidad = Clerk.
- No instalar paquetes fuera de la lista aprobada del proyecto.
- Detalle de flujo, archivos protegidos y checklist de cierre: `docs/context/ai-workflow-rules.md` (léelo; no hace falta que el usuario lo cite).
