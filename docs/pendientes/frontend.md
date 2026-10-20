# Pendientes — frontend (`web-ui` / `mobile-ui`)

Cosas a validar o cerrar después del candado post-login (gate de perfil de dominio).

## Proxy solo mira sesión Clerk

- **Qué:** [`web-ui/proxy.ts`](../../web-ui/proxy.ts) exige sesión; el perfil completo se decide en el cliente tras `GET /users/me`.
- **Validar:** el guard de onboarding no deja navegar a vehículos con perfil incompleto; el API niega datos de negocio cuando exista el filtro de backend.
- **Consecuencia:** puede haber un instante de paint o redirect; los datos de negocio no deben salir si el API responde `403`.

## Texto legal Ley 1581

- **Qué:** el checkbox de consentimiento es obligatorio en el formulario.
- **Validar:** redacción de la política de tratamiento y enlace visible (pregunta abierta en el tracker).
- **Consecuencia:** el consentimiento técnico queda registrado; el copy legal puede no ser el definitivo.

## Edición posterior de perfil

- **Qué:** foto, cédula y edición avanzada siguen fuera de alcance (`web-ui-02`).
- **Validar:** cuando exista una pantalla de cuenta, reutilizar `PUT /users/me` o un contrato ampliado.
- **Consecuencia:** hoy solo se completa el perfil en el onboarding; no hay flujo de cambio de ciudad/teléfono desde otra ruta.

## Móvil (`mobile-ui-02`)

- **Qué:** el mismo candado post-login (ciudad + consentimiento) en Expo.
- **Validar:** misma regla de `profileComplete` y mismo contrato `GET`/`PUT /users/me`.
- **Consecuencia:** sin este spec, la app móvil puede entrar a la lista con solo sesión Clerk.

## Lista de ciudades temporal — resuelto

- **Qué:** el onboarding web usa `GET /catalog/cities` (DIVIPOLA) vía `useCatalogCities`.
- **Estado:** cerrado tras `web-services-03`; eliminada la constante fija de Bogotá.
