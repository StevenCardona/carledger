# Library docs — web-ui

Patrones de este proyecto. Orden de autoridad: documentación oficial → este archivo → conocimiento general.

## Antes de UI

Leer `docs/design/design-system.md`. No redefinir tokens aquí.

## Librerías aprobadas

| Librería | Uso en CarLedger |
| --- | --- |
| Next.js (App Router) | Framework web |
| React | UI |
| TypeScript | Tipado |
| `@clerk/nextjs` | Auth, sesión, proxy/middleware, componentes de sign-in/sign-up |
| `@clerk/ui` | Tema shadcn oficial para Clerk Appearance |
| `@clerk/localizations` | Textos de Clerk en español (`esES`) |
| Tailwind CSS | Estilos a partir de tokens del design system; mobile-first |
| shadcn/ui | Primitivos de UI sobre Tailwind; viven en `shared/components/ui` |
| `cn` | Utilidad de className de shadcn (pares de clsx + tailwind-merge) |
| `class-variance-authority` | Variantes de componentes shadcn |
| `radix-ui` | Primitivos Radix usados por shadcn |
| Lucide (`lucide-react`) | Única librería de iconos |
| Axios | Llamadas HTTP tipadas a `web-services` |
| TanStack Query | Consultas, caché, invalidaciones y mutaciones |
| React Hook Form | Estado de formularios |
| Zod | Validación de esquemas (obligatorio) |
| `@hookform/resolvers` | Conectar Zod con React Hook Form |
| Zustand | Estado cliente (UI / preferencias); stores en `lib/stores/` |
| Sonner | Avisos de resultado (toasts) |
| `nuqs` | Estado tipado en search params (acciones de UI, p. ej. `?action=add-expense`); `NuqsAdapter` en `AppProviders` |

No instalar otros paquetes sin actualizar esta lista. No compartir dependencias con `mobile-ui`.

Pares de shadcn (`cn`, `class-variance-authority`, `radix-ui`, `tw-animate-css`) se instalan con el CLI de shadcn; no son librerías de producto independientes.

Donde un spec diga `fetch`, la implementación usa Axios.

## Auth (Clerk)

- Sign-in / sign-up / sesión con `@clerk/nextjs`. Localización base `esES` con override en `lib/clerk/localization.ts` (títulos/subtítulos más humanos).
- Appearance API: tema `shadcn` de `@clerk/ui` + tokens del design system (`color.brand.primary` `#2563EB`, surfaces, texto, radius, Inter). Sin segunda paleta. Helper en `lib/clerk/appearance.ts`. El header de SignIn/SignUp (título/subtítulo) es visible; no hay tabs propias de modo auth.
- Pie del `AppShell`: `SidebarAccount` (nombre + email; toda la fila abre `UserButton`).
- Rutas e ítems de navegación reutilizables en `shared/layout/navigation.ts` (`APP_ROUTES`, `SIDEBAR_NAV_ITEMS`, `MOBILE_NAV_ITEMS`).
- Next.js 16: `proxy.ts` con `clerkMiddleware` (no `middleware.ts`). Guards de UI en `shared/guards/`.
- `ApiProvider` en `lib/api/api-context.tsx`: registra el getter de token Clerk en `apiAgent` y monta TanStack Query.
- No hay base URL de auth-service. No renovar JWT a mano.

## Cliente API (`apiAgent`)

- Punto de entrada: `lib/api/api-agent.ts` (singleton `apiAgent`).
- Axios con base URL de `web-services`; interceptores de request (Bearer) y unwrap del sobre `{ data, messages, statusCode }`.
- Métodos tipados: `get` / `put` / `post` / `patch` / `delete` → `Promise<T>` (payload ya desempaquetado).
- Errores de API (mensaje del sobre) centralizados en el agent.
- Funciones en `features/<feature>/api/`: solo llaman al agent con URL (+ body); tipadas con el tipo de retorno.

## TanStack Query

- Hooks en `features/<feature>/hooks/`: envuelven la función de `api/`, gestionan caché, invalidación y mutaciones.
- Claves de query como constantes reutilizables.
- El smart component consume el hook; la view solo recibe props derivadas.

## Formularios

- React Hook Form + Zod + `@hookform/resolvers`.
- Esquemas Zod en la feature (p. ej. `features/<feature>/types/` o junto al formulario).
- Mensajes de validación al usuario en español.

## Zustand

- Solo estado que no es del servidor (UI global, preferencias).
- Datos de API: TanStack Query.
- Un store por archivo bajo `lib/stores/`.

## URL state (`nuqs`)

- Acciones de UI en el detalle (p. ej. abrir modal de gasto) viven en search params tipados, no en rutas hijas.
- `NuqsAdapter` envuelve la app en `lib/providers.tsx`.
- Constantes/href (server-safe): `features/vehicles/shared/constants/vehicle-actions.ts`. Parser nuqs (client): `features/vehicles/shared/constants/vehicle-action-parsers.ts` (`?action=add-expense`).

## Iconos

- Solo `lucide-react`.

## Confirmaciones y avisos

- Acción destructiva: diálogo de shadcn.
- Resultado de una acción: Sonner.

## Estilos

- Tailwind + tokens del design system (CSS variables o extensión del tema 1:1).
- shadcn temizado con esos tokens.
- Mobile-first: clases base para móvil; breakpoints `md` / `lg` para ampliar.

## Variables de entorno (nombres orientativos)

| Variable | Uso |
| --- | --- |
| `NEXT_PUBLIC_CLERK_PUBLISHABLE_KEY` | Clerk (público) |
| `CLERK_SECRET_KEY` | Clerk (servidor; sin prefijo público) |
| `NEXT_PUBLIC_CLERK_SIGN_IN_URL` | Ruta de sign-in (`/sign-in`) |
| `NEXT_PUBLIC_CLERK_SIGN_UP_URL` | Ruta de sign-up (`/sign-up`) |
| `NEXT_PUBLIC_CLERK_SIGN_IN_FALLBACK_REDIRECT_URL` | Destino tras sign-in (`/vehicles`) |
| `NEXT_PUBLIC_CLERK_SIGN_UP_FALLBACK_REDIRECT_URL` | Destino tras sign-up (`/vehicles`) |
| `NEXT_PUBLIC_API_URL` | Base de `web-services` |

No exponer secretos con prefijo `NEXT_PUBLIC_`.
