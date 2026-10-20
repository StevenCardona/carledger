# Spec: Perfil de dominio (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-02` |
| Fase | 1 (MVP) |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-01`, `web-services-02` |

## Objetivo

Tras el login de Clerk, completar el perfil local que el dominio necesita: ciudad de residencia, teléfono y consentimiento Ley 1581.

## Resultado esperado

Pantalla de onboarding (o gate post-login) que lee `GET /users/me` y guarda con `PUT /users/me`. Sin perfil completo (ciudad + consentimiento), las rutas de vehículos redirigen aquí.

## Alcance

- Formulario (ciudad DANE, teléfono, checkbox de consentimiento) con design system.
- Cableado a `GET`/`PUT /api/v1/users/me`.
- Redirect tras éxito a la lista de vehículos.
- `ApiContext` ya envía Bearer de Clerk (`web-ui-01`).
- Lista de ciudades temporal mínima hasta que exista `GET /catalog/cities` (`web-services-03`).

## Fuera de alcance

- Edición avanzada de perfil / foto.
- MFA.
- Captura de identidad con cédula (Fase 3).
- Sustituir la lista temporal de ciudades (queda pendiente al cerrar `web-services-03`; ver `docs/pendientes/frontend.md`).

## Tecnologías

Next.js App Router, TypeScript, Clerk, React Hook Form + Zod, TanStack Query, Axios, design system.

## Contrato

Consume `GET /api/v1/users/me` y `PUT /api/v1/users/me`. Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

## Interfaz y lógica

1. Tras sesión Clerk válida, consultar perfil de dominio.
2. Si falta ciudad o consentimiento → mostrar onboarding (`/onboarding`).
3. Enviar `PUT` y, si OK, continuar a `/vehicles`.
4. Estados: carga, error con reintento, éxito.
5. `ProfileGate` en el layout de `(app)` bloquea rutas de vehículos si el perfil está incompleto.

## Validaciones

- Consentimiento obligatorio (bool true).
- Ciudad requerida (id válido).
- Teléfono opcional con formato razonable.

## Estados

- Carga: skeleton del formulario.
- Error: mensaje + reintento.
- Éxito: redirect a lista de vehículos.
- Vacío: no aplica (el perfil se crea JIT en backend).

## Caché

Invalidar query de `users/me` tras `PUT`.

## Seguridad

- No reenviar identidad de Clerk en el body; el backend usa el JWT.
- No loguear tokens.

## Criterios de aceptación

- [x] Gate post-login si falta ciudad o consentimiento.
- [x] Formulario cumple design system.
- [x] Cableado a `GET`/`PUT /users/me`.
- [x] Tras guardar, acceso a lista de vehículos.

## Pruebas mínimas

- Usuario nuevo → ve onboarding.
- Envío sin consentimiento → error de validación.
- Envío válido → redirect a vehículos.
