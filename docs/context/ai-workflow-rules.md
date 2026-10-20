# Reglas de trabajo con IA

## Enfoque

Construir CarLedger por specs. El DDS y los archivos de `docs/context` definen qué construir y cómo. Los specs en `docs/specs` definen cada unidad. Implementar contra esos documentos; no inferir comportamiento desde cero.

## Alcance

- Un solo spec y un solo proyecto por paso.
- Preferir incrementos pequeños y verificables.
- No mezclar `web-services`, `web-ui` y `mobile-ui` en el mismo paso de implementación.
- Dentro de un spec de UI: primero esqueleto y estados vacíos (siguiendo `docs/design/design-system.md`); **ningún payload de ejemplo en pantalla**; después el cableado al API.

## Cuándo partir el trabajo

Partir el paso si combina:

- Cambios de UI y cambios de API en el mismo commit de alcance.
- Más de un proyecto raíz.
- Comportamiento no definido en el DDS, el contexto o el spec activo.

Si el cambio no se puede verificar de punta a punta con rapidez, el alcance es demasiado amplio.

## Requisitos faltantes o ambiguos

- No inventar comportamiento de producto.
- Si un requisito es ambiguo, resolverlo en el archivo de contexto o en el spec antes de implementar.
- Si falta un requisito, anotarlo como pregunta abierta en `progress-tracker.md` antes de continuar.

## Archivos protegidos

No modificar salvo instrucción explícita:

- `docs/dds.md` (salvo el trabajo pida actualizarlo).
- Specs ya cerrados en `docs/specs/`.
- `docs/design/design-system.md` (fuente de verdad visual).
- Componentes generados de librerías de UI (cuando existan).

## Mantener la documentación al día

Actualizar el archivo relevante cuando la implementación cambie:

- Arquitectura o límites entre proyectos → `architecture.md`
- Alcance del producto → `project-overview.md`
- Modelo de tablas o contrato HTTP → `docs/context/dominio/`
- Convenciones de código → `code-standards.md` del proyecto
- Uso de una librería → `library-docs.md` del proyecto
- Componente de UI nuevo → `ui-registry.md` del proyecto
- Progreso → `progress-tracker.md`

## Antes de pasar al siguiente spec

1. El spec actual cumple sus criterios de aceptación.
2. Ningún invariante de `architecture.md` quedó violado.
3. `progress-tracker.md` refleja el trabajo cerrado.
4. Si hubo UI, el registro de componentes está actualizado.
5. El build o las pruebas mínimas del proyecto pasan (cuando el proyecto ya tenga código).
6. **Git / ramas (local):**
   - Revisar cambios sin commit.
   - Commitear en `dev` por proyecto (mensajes en inglés, cuerpo detallado).
   - Crear `feature/<nn>-<english-slug>` desde `dev` para el siguiente número abierto.
   - No mezclar con `main` salvo pedido explícito del usuario.
   - Sin push a remoto obligatorio (el flujo es local hasta que se diga lo contrario).
