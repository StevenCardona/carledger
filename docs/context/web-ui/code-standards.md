# Code standards — web-ui

## Mentalidad

- Las rutas en `app/` son ligeras: metadata, layout y el componente de entrada de la feature.
- La lógica de negocio vive en `web-services`; el frontend orquesta UI, datos y estados.
- Identidad y sesión: **Clerk**. No hay `auth-service`.
- Antes de cualquier componente o página: leer `docs/design/design-system.md`.
- Dentro de un spec: esqueleto y estados vacíos primero; **ningún payload de ejemplo en pantalla**; cableado al API después.
- Código (archivos, identificadores, comentarios, JSDoc) en inglés. Textos de producto visibles al usuario en español, según el design system.
- Proyecto independiente de `mobile-ui`; no compartir código.

## TypeScript / Next.js

- Strict mode. Sin `any`.
- App Router; no Pages Router.
- Componentes de servidor por defecto. `"use client"` solo cuando haga falta estado, efectos o APIs del navegador.
- Named exports para componentes.
- Tipo de retorno explícito en lo exportado.
- JSDoc solo en funciones exportadas que no se entienden solas.
- Cliente HTTP propio de este proyecto; no importar código de `mobile-ui`.

## Organización

```text
app/                          rutas y metadata
features/<feature>/
  <screen>/                   pantalla (ej. vehicle-list, vehicle-detail)
    <screen>.tsx              smart
    <screen>.view.tsx         view
    api/                      Axios tipado solo de esa pantalla
    types/                    tipos solo de esa pantalla
    components/               solo de esa pantalla
    hooks/                    React Query de esa pantalla
    constants/                samples / constantes de esa pantalla
    lib/                      helpers solo de esa pantalla
  shared/                     solo lo que usan dos o más pantallas de la feature
    api/                      Axios compartido (listados, summary, etc.)
    types/
    hooks/
    constants/                claves de query, acciones compartidas
    lib/
shared/                       (raíz web-ui) lo que no pertenece a una sola feature
  components/ui/              shadcn
  layout/                     shell, sidebar, headers, chrome
    navigation.ts             APP_ROUTES + ítems de nav (sidebar / móvil)
  guards/                     ProtectedRoute / auth gates
lib/
  stores/                     Zustand
  api/                        apiAgent + ApiProvider + QueryClient
  clerk/                      Appearance helpers / token getter
types/                        tipos globales (sobre de API, sesión)
```

| Carpeta | Posee |
| --- | --- |
| `app/` | Rutas, layouts y metadata SEO. Monta la feature; no contiene la lógica de la feature. |
| `features/<feature>/<screen>/` | Una pantalla: smart/view y su `api/`, `hooks/`, `types/`, `components/`, `constants/`, `lib/` propios. |
| `features/<feature>/shared/` | Solo código usado por dos o más pantallas de esa feature. |
| `shared/layout/` | Chrome de UI reutilizable (shell, sidebar, headers). Rutas e ítems en `navigation.ts`. |
| `shared/guards/` | Componentes de ruta protegida (leen sesión de Clerk). |
| `shared/components/ui/` | Primitivos de shadcn. |
| `lib/stores/` | Stores de Zustand (estado cliente, sin markup). |
| `lib/` | `apiAgent`, ApiProvider, QueryClient, helpers de Clerk. |
| `types/` | Tipos globales del frontend. |

Una feature puede exportar un componente para que otra lo use. Lo que no pertenece a una sola feature va en `shared/`. Los primitivos de shadcn no se reescriben a mano; solo se temizan con los tokens del design system.

Sin llamadas a base de datos desde componentes. Sin lógica de dominio duplicada del backend.

### Smart / view

Cada componente con lógica y markup se parte en dos archivos:

- `vehicle-list/vehicle-list.tsx`: smart. Hooks, handlers y estado. No arma el layout.
- `vehicle-list/vehicle-list.view.tsx`: DOM. Recibe props; no llama Axios ni React Query.

Un componente solo visual puede ser un único archivo. Si un archivo mezcla responsabilidades o crece sin necesidad, se divide. Una función exportada por archivo en `api/` y en `hooks/` cuando el recurso no es el mismo.

### Flujo de datos en una pantalla

```text
app page → feature entry → smart component → hook (React Query) → api (apiAgent)
                                         → view component (DOM)
```

## Auth (Clerk) y ApiAgent

- `@clerk/nextjs` para sign-in, sign-up, sesión y proxy de rutas (`proxy.ts`).
- Appearance de Clerk mapeada a tokens del design system (primary `#2563EB`, surfaces, texto, radius, Inter). Header de SignIn/SignUp visible (título/subtítulo vía `esES`); sin tabs propias de modo auth.
- Pantalla de auth: sin scroll en desktop (`h-dvh`); panel marketing centrado en móvil.
- `apiAgent` en `lib/api/api-agent.ts`: Axios + interceptores (Bearer Clerk, unwrap del sobre `{ data, messages, statusCode }`, errores). Métodos `get` / `put` / `post` / `patch` / `delete`.
- `ApiProvider` registra el getter de token de Clerk en `apiAgent` y provee TanStack Query. No expone el Axios crudo.
- Guards en `shared/guards/` redirigen a login si no hay sesión.
- Shell MVP: nav Inicio (`/`) y Mis vehículos (`/vehicles`) en `shared/layout/navigation.ts`. Pie del sidebar y slot móvil de cuenta: `UserButton` de Clerk (sin ítem Configuración ni logout manual).
- No guardar ni renovar JWT a mano; Clerk gestiona la sesión.

## Datos

- `features/<feature>/<screen>/api/` o `features/<feature>/shared/api/`: solo llama a `apiAgent` con la URL (y body). Sin unwrap del sobre ni helpers de error.
- TanStack Query: consulta, caché, invalidación y mutaciones en el hook.
- Claves de query como constantes reutilizables (`SCREAMING_SNAKE_CASE`).
- Donde un spec diga `fetch`, la implementación usa `apiAgent`.

## Formularios y validación

- React Hook Form para el estado del formulario.
- Zod para esquemas de validación (obligatorio); `@hookform/resolvers` para conectar ambos.
- Mensajes de error visibles al usuario en español.

## Estado cliente

- Zustand solo para estado de UI / cliente que no es servidor (preferencias locales, UI global).
- Datos de servidor: TanStack Query, no Zustand.
- Stores en `lib/stores/`.

## Iconos

- Única fuente: `lucide-react`. No mezclar otras librerías de iconos.

## Estados de cada pantalla

El esqueleto repite la estructura del layout final, no un spinner genérico. El vacío (éxito sin datos) es un estado aparte, como ya definen los specs.

1. Cargando: esqueleto.
2. Éxito: contenido.
3. Primer fallo: un segundo intento automático.
4. El segundo intento falla: el usuario puede pulsar recargar.
5. Esa recarga también falla: se muestra la información del error.

Toda pantalla del MVP contempla: carga (esqueleto), vacío, error y éxito.

## Nombrado

- Nombres claros y legibles; la claridad manda sobre la brevedad.
- Archivos en kebab-case.
  - Lista: `vehicle-list.tsx`.
  - Componente: el nombre basta (`vehicle-card.tsx`).
  - Selector: sufijo `selector` (`vehicle-selector.tsx`).
  - Hook: prefijo `use` (`use-vehicle-list.ts`).
  - Vista: sufijo `.view` (`vehicle-list.view.tsx`).
  - Modelo: archivo `vehicle.model.ts`; el tipo del modelo en PascalCase (`Vehicle`).
- Interfaces con prefijo `I` (`IVehicle`).
- Constantes y objetos constantes reutilizables en `SCREAMING_SNAKE_CASE`.

## Principios de código

- Clean code y SOLID en la práctica: la vista no conoce la red, el hook no renderiza, la página no contiene la feature.
- Mejores prácticas de React y Next.js App Router.
- No llenar un archivo de métodos innecesarios; dividir cuando una responsabilidad lo pida.

## Estilos y layout

- Tailwind mobile-first: estilos base para pantalla pequeña; `md` y `lg` amplían.
- Tokens y componentes según `docs/design/design-system.md`.
- shadcn sobre Tailwind, temizado con esos tokens. Sin segunda paleta ni otra tipografía.
- Confirmaciones destructivas: diálogo de shadcn. Avisos de resultado: Sonner.
- Tras crear un componente reutilizable, anotarlo en `ui-registry.md` (indicar si vive en una feature o en `shared/`).

## SEO y metadatos

- Cada `page.tsx` define `metadata` o `generateMetadata`.
- Plantilla de título en el layout raíz.
- Open Graph por defecto.
- Un solo `h1` semántico en la vista.
- Títulos visibles al usuario en español.

## Dependencias

Solo las de `library-docs.md` de este proyecto.
