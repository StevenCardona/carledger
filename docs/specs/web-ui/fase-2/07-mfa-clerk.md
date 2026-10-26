> **Reglas que prevalecen** (diseño final §11): F2-09 — MFA TOTP/SMS solo Clerk; sin backend propio.

# Spec: MFA vía Clerk (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-07` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-01` (Clerk); configuración MFA en el dashboard de Clerk |

## Objetivo

Activar segundo factor (TOTP y/o SMS) en el flujo de autenticación web usando las capacidades de Clerk, sin backend propio de MFA.

## Resultado esperado

Usuarios pueden enrollar y usar MFA según lo habilitado en Clerk. Appearance sigue el design system. `web-services` sigue validando solo el JWT (sin cambios de dominio obligatorios).

## Alcance

- Habilitar MFA en la instancia Clerk del producto.
- UI de enroll/desafío con componentes o flujos de Clerk (UserProfile / pantallas hosted o custom según skill Clerk del repo).
- Documentar en contexto qué factores están activos (TOTP, SMS).
- Verificar que el JWT post-MFA sigue siendo aceptado por `web-services`.

## Fuera de alcance

- MFA implementado en `web-services`.
- Biometría nativa (móvil).
- Cambios al modelo `users` por MFA.

## Tecnologías

Next.js, `@clerk/nextjs`, design system / Clerk Appearance.

## Contrato

Sin endpoints nuevos de CarLedger. Identidad: Clerk.

## Interfaz y lógica

1. Configurar MFA en Clerk.
2. Exponer enroll en cuenta (UserButton / UserProfile o ruta dedicada).
3. Probar sign-in con desafío MFA.
4. Confirmar llamadas a `/api/v1/users/me` tras MFA.

## Validaciones

Reglas de Clerk; mensajes de error legibles.

## Estados

Enroll, desafío, éxito, error de código.

## Caché

No aplica.

## Seguridad

No almacenar secretos TOTP en CarLedger; no loguear códigos SMS.

## Criterios de aceptación

- [ ] Usuario puede activar TOTP (y/o SMS si está habilitado).
- [ ] Sign-in exige el segundo factor cuando aplica.
- [ ] Tras MFA, el portal carga perfil y vehículos con el JWT.
- [ ] Appearance alineada al design system.

## Pruebas mínimas

- Enroll TOTP + login.
- Código inválido.
- Usuario sin MFA sigue entrando si la política lo permite.
