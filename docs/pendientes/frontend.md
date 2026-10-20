# Pendientes — frontend (`web-ui` / `mobile-ui`)

Solo lo que aún falta implementar.

## Proxy solo mira sesión Clerk

- **Qué:** [`web-ui/proxy.ts`](../../web-ui/proxy.ts) exige sesión; el perfil completo se decide en el cliente tras `GET /users/me`.
- **Validar:** el guard de onboarding no deja navegar a vehículos con perfil incompleto; el API niega datos de negocio con `403` `PROFILE_INCOMPLETE`.
- **Consecuencia:** puede haber un instante de paint o redirect; los datos de negocio no deben salir si el API responde `403`.

## Texto legal Ley 1581

- **Qué:** el checkbox de consentimiento es obligatorio en el formulario.
- **Validar:** redacción de la política de tratamiento y enlace visible (pregunta abierta en el tracker).
- **Consecuencia:** el consentimiento técnico queda registrado; el copy legal puede no ser el definitivo.

## Edición posterior de perfil

- **Qué:** foto, cédula y edición avanzada siguen fuera de alcance (`web-ui-02`).
- **Validar:** cuando exista una pantalla de cuenta, reutilizar `PUT /users/me` o un contrato ampliado.
- **Consecuencia:** hoy solo se completa el perfil en el onboarding; no hay flujo de cambio de ciudad/teléfono desde otra ruta.

## Editar costo recurrente

- **Qué:** el API publica `PUT /recurring-costs/{id}`; el portal solo lista y da de alta (`web-ui-09`).
- **Validar:** formulario de edición o acción en `/vehicles/[id]/reminders` que llame al PUT.
- **Consecuencia:** un costo recurrente mal cargado solo se corrige vía API o recreándolo.

## Panel de marketing en login (estático)

- **Qué:** [`web-ui/features/auth/components/auth-marketing-panel.view.tsx`](../../web-ui/features/auth/components/auth-marketing-panel.view.tsx) muestra cifras y un vehículo inventados (copy de venta).
- **Validar:** dejarlo como ilustración de marketing **o** sustituir por copy sin números inventados.
- **Consecuencia:** no afecta pantallas autenticadas (esas ya leen solo del API).

## Estado reglamentario en detalle

- **Qué:** existe `RegulatoryStatusRow` sin uso; SOAT / tecnomecánica / impuesto dependen de `GET /reference/rules` (`web-services-11`).
- **Validar:** cablear chips del detalle cuando el spec 11 esté publicado.
- **Consecuencia:** hoy el detalle no muestra “estado reglamentario” derivado de reglas.

## Móvil (`mobile-ui` Fase 1)

- **Qué:** specs 01–10 en `docs/specs/mobile-ui/fase-1/`; ninguno implementado.
- **Validar:** mismo candado `profileComplete`, mismos contratos, sin datos de ejemplo en pantalla.
- **Consecuencia:** la Fase 1 (MVP) no cierra sin la app móvil.
