# Spec: Perfil de dominio (mobile-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-02` |
| Fase | 1 (MVP) |
| Proyecto | `mobile-ui` |
| Dependencias | `mobile-ui-01`, `web-services-02`, `web-services-03` (ciudades) |

## Objetivo

Tras el login de Clerk Expo, completar el perfil local: ciudad, teléfono y consentimiento Ley 1581, alineado a web (`web-ui-02`).

## Resultado esperado

Pantalla de onboarding post-login que usa `GET`/`PUT /users/me`. Sin perfil completo (`profileComplete = false`), no se entra a la lista de vehículos. Ciudades desde `GET /catalog/cities`.

## Alcance

- Formulario a una mano (NativeWind / design system).
- Cableado a `GET`/`PUT /api/v1/users/me` y `GET /catalog/cities`.
- Redirect a lista de vehículos tras éxito.
- Guard de perfil en tabs autenticados (equivalente a `ProfileGate` web).

## Fuera de alcance

- MFA.
- Verificación con foto (Fase 3).
- Edición posterior de perfil desde una pantalla de cuenta.

## Tecnologías

Expo, Clerk Expo, React Hook Form + Zod, TanStack Query, Axios, NativeWind.

## Contrato

Mismo que `web-ui-02`: `GET`/`PUT /api/v1/users/me`, `GET /catalog/cities`. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

1. Tras sesión válida, consultar perfil.
2. Si falta ciudad o consentimiento → onboarding.
3. `PUT` y continuar a lista de vehículos.
4. Sin datos inventados: empty/error reales del API.

## Validaciones

Consentimiento obligatorio; ciudad requerida; teléfono opcional.

## Estados

Carga → reintento → error → éxito (redirect).

## Caché

Invalidar `users/me` tras guardar.

## Seguridad

Bearer de Clerk vía ApiContext; no reenviar identidad en el body.

## Criterios de aceptación

- [ ] Gate post-login si el perfil está incompleto.
- [ ] Formulario usable a una mano.
- [ ] Cableado a `GET`/`PUT /users/me` y ciudades del catálogo.
- [ ] Tras guardar, acceso a lista de vehículos.

## Pruebas mínimas

- Usuario nuevo ve onboarding.
- Guardado válido abre la lista de vehículos.
- Perfil ya completo salta onboarding.
