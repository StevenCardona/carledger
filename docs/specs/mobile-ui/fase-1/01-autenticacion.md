# Spec: Autenticación (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-01` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | Instancia Clerk (misma app que web); `docs/design/design-system.md` |

## Objetivo

Integrar Clerk Expo (sign-up, sign-in, sesión) y proteger navegación en Expo, con UI táctil alineada al design system.

## Resultado esperado

Sesión gestionada por `@clerk/clerk-expo`. Rutas protegidas con expo-router y guards. Un solo login conceptual con web (misma instancia Clerk). `ApiContext` adjunta el JWT a `web-services`. Proyecto independiente: sin código compartido con `web-ui`. Tras sesión válida, el gate de perfil (`mobile-ui-02`) decide si va a onboarding o a la lista.

## Alcance

- Pantallas de sign-up / sign-in / recuperación vía Clerk Expo.
- Guards en `shared/guards/` para tabs/rutas autenticadas.
- Theming de Clerk alineado a tokens del design system.
- `ApiContext` + Axios: Bearer = token de sesión de Clerk.
- Logout vía Clerk.

## Fuera de alcance

- MFA, biometría (Fase 2 si se activa en Clerk).
- Auth propia o `auth-service`.
- Código compartido con `web-ui`.
- Consentimiento Ley 1581 (spec `mobile-ui-02`).

## Tecnologías

Expo, expo-router, TypeScript, `@clerk/clerk-expo`, NativeWind, Lucide, design system.

## Contrato

- Auth: Clerk Expo.
- Dominio: `web-services` con Bearer de Clerk. Contrato: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

1. ClerkProvider + theming design system.
2. UI de auth (layout a una mano).
3. Guard: sin sesión no entra a tabs protegidos.
4. Tras sesión → `mobile-ui-02` (perfil) decide onboarding vs lista.
5. Cablear `ApiContext` para el token en Axios.

## Validaciones

- Reglas de Clerk para credenciales.
- Formularios propios: React Hook Form + Zod.
- Errores legibles.

## Estados

Carga (botón / skeleton), error, éxito (navegación), mensaje “revisa tu correo” si Clerk lo muestra.

## Caché

No aplica.

## Seguridad

- Sesión vía Clerk; no tokens propios en AsyncStorage en claro.
- No loguear tokens.
- App independiente; no reutilizar storage de web.

## Criterios de aceptación

- [ ] Sign-up + sign-in funcionan en dispositivo/emulador con Clerk.
- [ ] Sesión sobrevive al reinicio de la app.
- [ ] Logout cierra sesión Clerk.
- [ ] Sin sesión no se entra a tabs protegidos.
- [ ] `ApiContext` envía Bearer de Clerk a `web-services`.
- [ ] UI alineada al design system (iconos Lucide, targets ≥ 44 pt).

## Pruebas mínimas

- Flujo feliz.
- Sign-in inválido.
- Reinicio de app con sesión.
