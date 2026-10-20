# Library docs — mobile-ui

Patrones de este proyecto. Orden de autoridad: documentación oficial → este archivo → conocimiento general.

## Antes de UI

Leer `docs/design/design-system.md`. No redefinir tokens aquí.

## Librerías aprobadas

| Librería | Uso en CarLedger |
| --- | --- |
| Expo | Runtime y tooling |
| React Native | UI nativa |
| TypeScript | Tipado |
| expo-router | Navegación |
| `@clerk/clerk-expo` | Auth, sesión, sign-in/sign-up |
| expo-secure-store | Backend de tokens si Clerk lo requiere; no auth propia |
| expo-image-picker | Foto de factura |
| NativeWind | Estilos Tailwind en React Native; tokens del design system |
| Primitivos estilo shadcn | Componentes base compatibles con NativeWind; viven en `shared/components/ui` |
| Lucide (`lucide-react-native`) | Única librería de iconos |
| Axios | Llamadas HTTP tipadas a `web-services` |
| TanStack Query | Consultas, caché, invalidaciones y mutaciones |
| React Hook Form | Estado de formularios |
| Zod | Validación de esquemas (obligatorio) |
| `@hookform/resolvers` | Conectar Zod con React Hook Form |
| Zustand | Estado cliente; stores en `lib/stores/` |
| Toast móvil (equivalente a Sonner) | Avisos de resultado |

No instalar otros paquetes sin actualizar esta lista. No compartir dependencias con `web-ui`.

Donde un spec diga `fetch`, la implementación usa Axios.

## Auth (Clerk)

- Sign-in / sign-up / sesión con `@clerk/clerk-expo`.
- Theming alineado a tokens del design system (primary `#2563EB`, surfaces, texto, radius).
- Guards en `shared/guards/` para rutas/tabs protegidos.
- `ApiContext` en `lib/`: lee el token de sesión de Clerk y lo aplica al interceptor Axios.
- No hay `EXPO_PUBLIC_AUTH_API_URL`. No implementar refresh propio.

## Cliente API (Axios)

- Instancia compartida en `lib/` con base URL de `web-services`.
- Token vía ApiContext + Clerk.
- Tipar respuestas `{ data, messages, statusCode }` (mismo sobre que `web-services`).
- Funciones en `features/<feature>/api/`: tipadas con el tipo de retorno.

## TanStack Query

- Hooks en `features/<feature>/hooks/`: envuelven la función Axios, gestionan caché, invalidación y mutaciones.
- Claves de query como constantes reutilizables.
- El smart component consume el hook; la view solo recibe props derivadas.

## Formularios

- React Hook Form + Zod + `@hookform/resolvers`.
- Mensajes de validación al usuario en español.

## Zustand

- Solo estado que no es del servidor.
- Datos de API: TanStack Query.
- Un store por archivo bajo `lib/stores/`.

## Iconos

- Solo `lucide-react-native`.

## Confirmaciones y avisos

- Acción destructiva: diálogo / alerta nativa o primitivo equivalente.
- Resultado de una acción: toast móvil equivalente a Sonner.

## Captura de foto

- `expo-image-picker` para adjuntos de gasto.
- Comprimir de forma razonable antes de subir; el contrato de subida lo define el spec de adjuntos en `web-services`.

## Estilos

- NativeWind + tokens del design system (theme object 1:1 con los mismos nombres semánticos).
- Primitivos estilo shadcn temizados con esos tokens.
- Layout táctil: objetivos ≥ 44 pt, acción principal al alcance del pulgar, selectores en hoja inferior.

## Variables de entorno (nombres orientativos)

| Variable | Uso |
| --- | --- |
| `EXPO_PUBLIC_CLERK_PUBLISHABLE_KEY` | Clerk (público) |
| `EXPO_PUBLIC_API_URL` | Base de `web-services` |

No embeber secretos en el binario.
