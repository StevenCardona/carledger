> **Reglas que prevalecen** (diseño final §11): F2-01 + F2-02 — URL /h/{slug} 12 chars; defaults ocultar placa (últimos 3), montos, proveedores; niveles Autodeclarado/Con soporte; is_public adjuntos; 410 al revocar; QR; visitas.

# Spec: Hoja de vida compartible

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-04` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-04`, `web-services-05`, `web-services-06`, `web-services-09`, `web-services-10` |

## Objetivo

Permitir al dueño generar un enlace de solo lectura con el historial resumido del vehículo para compra/venta.

## Resultado esperado

Crear/revocar tokens de compartición; endpoint público (o con token) que devuelve hoja de vida sin datos del propietario (correo, teléfono, clerk id).

## Alcance

- Tabla o entidad `vehicle_share_links` (token, vehicleId, expiresAt, revokedAt, createdByUserId).
- `POST /vehicles/{id}/share-links`, `DELETE /share-links/{id}` (autenticado).
- `GET /public/vehicle-history/{token}` (sin JWT de usuario; rate limit).
- Payload: identidad del vehículo (marca/modelo/año/placa opcional configurable), odómetro, resumen de mantenimientos/gastos/tanqueos (agregado o lista acotada), adjuntos solo si se marca “incluir facturas” (default no).

## Fuera de alcance

- Insignias de verificación (Fase 3).
- Transferencia de propiedad (`web-services-f2-05`).
- PDF (puede reutilizar export `web-services-f2-06` después).

## Tecnologías

ASP.NET Core, EF Core, migración; rate limiting.

## Contrato

Publicar en `api.md` (rutas autenticadas + pública).

## Interfaz y lógica

Al crear: generar token opaco; al leer: validar vigencia/revocación; proyectar DTO público.

## Validaciones

Solo el dueño crea/revoca; expiración requerida o default (p. ej. 30 días).

## Estados

`201`/`200`; `401`/`403`; `404`; `410` si expirado/revocado; `429` en público.

## Caché

Opcional short TTL en lectura pública.

## Seguridad

Token no adivinable; no exponer PII del dueño; HTTPS; rate limit en GET público.

## Criterios de aceptación

- [ ] El dueño crea y revoca un enlace.
- [ ] El GET público muestra historial sin PII del dueño.
- [ ] Enlace expirado/revocado no sirve datos.
- [ ] Contrato en `api.md` + migración.

## Pruebas mínimas

- Crear → leer → revocar → 410.
- Usuario ajeno no crea link de vehículo ajeno.
