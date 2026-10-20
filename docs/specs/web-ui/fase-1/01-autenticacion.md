# Spec: Autenticación (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-01` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | Instancia Clerk; `docs/design/design-system.md` |

## Objetivo

Integrar Clerk (sign-up, sign-in, sesión, recuperación de acceso) y proteger rutas en Next.js, con UI temizada al design system.

## Resultado esperado

El usuario autentica con Clerk, conserva la sesión y accede a las rutas protegidas. Los componentes de Clerk usan Appearance con tokens del design system. `ApiContext` adjunta el JWT de Clerk a las llamadas a `web-services`.

## Alcance

- Páginas o rutas de sign-up, sign-in y recuperación gestionadas por Clerk (`@clerk/nextjs`).
- Middleware / guards en `shared/guards/` para rutas autenticadas (`proxy.ts`).
- Appearance de Clerk alineada a `docs/design/design-system.md` (primary `#2563EB`, surfaces, tipografía Inter).
- `ApiContext` + Axios: Bearer = token de sesión de Clerk.
- Logout vía Clerk (`UserButton`).
- Layout autenticado (`AppShell`).

## Fuera de alcance

- Consentimiento Ley 1581 y perfil de dominio (spec `web-ui-02`).
- MFA (Fase 2 vía Clerk si se activa).
- Implementación de un `auth-service` propio.
- Edición de perfil avanzada.

## Tecnologías

Next.js App Router, TypeScript, `@clerk/nextjs`, Tailwind, shadcn, Lucide, design system.

## Contrato

- Auth: APIs y componentes de Clerk (no endpoints propios de CarLedger).
- Dominio: llamadas posteriores a `web-services` con Bearer de Clerk. Contrato: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

1. Montar ClerkProvider y Appearance con tokens del design system.
2. Pantallas de sign-in / sign-up (Clerk) + esqueleto de layout autenticado.
3. Guards: sin sesión → redirect a sign-in.
4. Tras sesión válida → redirect a lista de vehículos (el gate de perfil lo aplica `web-ui-02`).
5. Cablear `ApiContext` para inyectar el token en Axios.

## Validaciones

- Validación de formularios Clerk según reglas de la instancia.
- Mostrar errores de forma legible (sin stack traces).

## Estados

- Carga: botones deshabilitados / skeleton del shell.
- Error: mensaje bajo el formulario o toast (Sonner).
- Éxito: redirect a lista de vehículos o mensaje de “revisa tu correo” (flujo Clerk).
- Vacío: no aplica.

## Caché

No aplica (sesión en Clerk; no Redis en el browser).

## Seguridad

- No loguear tokens.
- Secret key de Clerk solo en servidor (`CLERK_SECRET_KEY`).
- Rutas de app autenticada exigen sesión Clerk.
- No reintroducir almacenamiento manual de JWT en `localStorage`.

## Criterios de aceptación

- [x] Sign-up y sign-in funcionan con Clerk.
- [x] Appearance respeta colores y tipografía del design system.
- [x] Rutas protegidas exigen sesión.
- [x] Logout cierra sesión y vuelve a sign-in (`UserButton`).
- [x] `ApiContext` envía Bearer de Clerk a `web-services`.
- [x] UI cumple design system (botones, campos, iconos Lucide).

## Pruebas mínimas

- Flujo feliz sign-up → (confirmación si aplica) → sign-in.
- Sign-in inválido.
- Acceso a `/vehicles` sin sesión → redirect.
