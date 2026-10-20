# Code standards — mobile-ui

## Mentalidad

- Captura rápida: un gasto o tanqueo en menos de 15 segundos.
- Uso a una mano: la acción principal vive en la zona del pulgar; el tamaño y el alcance mandan sobre la densidad de la web.
- Las rutas en `app/` (expo-router) son pantallas ligeras que montan la feature.
- Identidad y sesión: **Clerk** (`@clerk/clerk-expo`). No hay `auth-service`.
- Antes de cualquier componente o pantalla: leer `docs/design/design-system.md`.
- Dentro de un spec: esqueleto y estados vacíos primero; **ningún payload de ejemplo en pantalla**; cableado después.
- Código (archivos, identificadores, comentarios, JSDoc) en inglés. Textos de producto visibles al usuario en español, según el design system.
- Proyecto independiente de `web-ui`; no compartir código.

## TypeScript / Expo

- Strict mode. Sin `any`.
- expo-router para navegación.
- Named exports para componentes.
- Tipo de retorno explícito en lo exportado.
- JSDoc solo en funciones exportadas que no se entienden solas.
- Sesión gestionada por Clerk Expo; `expo-secure-store` solo como backend de tokens si Clerk lo requiere, nunca como auth propia ni tokens en AsyncStorage en claro.
- Cliente HTTP propio de este proyecto; no importar código de `web-ui`.

## Organización

```text
app/                          rutas (expo-router) y layouts
features/<feature>/
  <feature>.tsx               entrada: compone la feature
  components/<funcion>/       agrupados por función
  hooks/                      solo React Query
  api/                        solo Axios, respuestas tipadas
  types/
  constants/
shared/
  components/ui/              primitivos estilo shadcn
  layout/                     shell, headers, chrome táctil
  guards/                     auth gates / redirects
lib/
  stores/                     Zustand
  axios / api-context         cliente HTTP + ApiContext + QueryClient
  clerk/                      Appearance / token getter
types/                        tipos globales (sobre de API, sesión)
```

| Carpeta | Posee |
| --- | --- |
| `app/` | Rutas y layouts de expo-router. Monta la feature; no contiene la lógica de la feature. |
| `features/<feature>/` | Entrada de la feature, componentes por función, hooks, API tipada, tipos y constantes locales. |
| `shared/layout/` | Chrome de UI reutilizable. |
| `shared/guards/` | Gates de navegación autenticada (leen sesión de Clerk). |
| `shared/components/ui/` | Primitivos estilo shadcn + NativeWind. |
| `lib/stores/` | Stores de Zustand (estado cliente, sin markup). |
| `lib/` | Instancia Axios, ApiContext, QueryClient, helpers de Clerk. |
| `types/` | Tipos globales del frontend. |

Una feature puede exportar un componente para que otra lo use. Lo que no pertenece a una sola feature va en `shared/`. shadcn no corre en React Native: se usan primitivos estilo shadcn compatibles con NativeWind, temizados con los mismos tokens del design system.

Sin lógica de dominio duplicada del backend.

### Smart / view

Cada componente con lógica y markup se parte en dos archivos:

- `vehicle-list.tsx`: smart. Hooks, handlers y estado. No arma el layout.
- `vehicle-list.view.tsx`: vista nativa. Recibe props; no llama Axios ni React Query.

Un componente solo visual puede ser un único archivo. Si un archivo mezcla responsabilidades o crece sin necesidad, se divide. Una función exportada por archivo en `api/` y en `hooks/` cuando el recurso no es el mismo.

### Flujo de datos en una pantalla

```text
app screen → feature entry → smart component → hook (React Query) → api (Axios + token Clerk)
                                          → view component (UI nativa)
```

## Auth (Clerk) y ApiContext

- `@clerk/clerk-expo` para sign-in, sign-up y sesión.
- Appearance / theming alineado a tokens del design system.
- `ApiContext` en `lib/`: obtiene el token de sesión de Clerk y lo inyecta en Axios hacia `web-services`.
- Guards en `shared/guards/` bloquean tabs/rutas sin sesión.
- No implementar login propio contra un API de auth.

## Datos

- Axios: funciones tipadas con el tipo de retorno. Bearer = token de Clerk vía ApiContext.
- TanStack Query: consulta, caché, invalidación y mutaciones en el hook.
- Claves de query como constantes reutilizables (`SCREAMING_SNAKE_CASE`).
- Donde un spec diga `fetch`, la implementación usa Axios.

## Formularios y validación

- React Hook Form + Zod + `@hookform/resolvers`.
- Mensajes de error visibles al usuario en español.

## Estado cliente

- Zustand solo para estado de UI / cliente que no es servidor.
- Datos de servidor: TanStack Query.
- Stores en `lib/stores/`.

## Iconos

- Única fuente: `lucide-react-native`. No mezclar otras librerías de iconos.

## Estados de cada pantalla

El esqueleto repite la estructura del layout final, no un spinner genérico. El vacío (éxito sin datos) es un estado aparte, como ya definen los specs.

1. Cargando: esqueleto.
2. Éxito: contenido.
3. Primer fallo: un segundo intento automático.
4. El segundo intento falla: el usuario puede pulsar recargar.
5. Esa recarga también falla: se muestra la información del error.

Toda pantalla contempla: carga (esqueleto), vacío, error y éxito.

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

- Clean code y SOLID en la práctica: la vista no conoce la red, el hook no renderiza, la pantalla no contiene la feature.
- Mejores prácticas de React Native y Expo.
- No llenar un archivo de métodos innecesarios; dividir cuando una responsabilidad lo pida.

## UX a una mano

- Acción principal en la zona inferior (alcance del pulgar).
- Objetivos táctiles de al menos 44 pt.
- Selectores en hoja inferior (bottom sheet), no en listas densas de escritorio.
- Formularios cortos: captura de gasto o tanqueo en menos de 15 segundos.
- El tamaño y el alcance mandan sobre la densidad de la web.

## Estilos

- Mismos tokens semánticos que el design system; layout táctil propio (sin ancho de escritorio ni navbar web).
- NativeWind (Tailwind para React Native) + primitivos estilo shadcn temizados con esos tokens.
- Sin segunda paleta ni otra tipografía.
- Confirmaciones destructivas: diálogo / alerta nativa o primitivo equivalente. Avisos de resultado: toast móvil equivalente a Sonner.
- Tras crear un componente reutilizable, anotarlo en `ui-registry.md` (indicar si vive en una feature o en `shared/`).

## Dependencias

Solo las de `library-docs.md` de este proyecto.
