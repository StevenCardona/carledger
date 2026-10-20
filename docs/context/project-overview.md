# Project overview — CarLedger

## Qué es

CarLedger es una app (móvil + web) para llevar la contabilidad de uno o varios vehículos: mantenimientos, combustible, gastos fijos anuales, ingresos (taxi, plataformas, contratos) y recordatorios. Responde dos preguntas: **¿cuánto me cuesta o me genera este carro al mes?** y **¿qué historial real tiene si lo voy a comprar o vender?**

El diferenciador a largo plazo es la base de datos de costos reales de tenencia por modelo en Colombia.

Fuente de alcance: [`docs/dds.md`](../dds.md).

## Para quién

| Usuario | Valor |
| --- | --- |
| Dueño con un carro particular | Costo mensual real, costo por km, recordatorios (SOAT, tecnomecánica, impuesto, aceite) |
| Dueño de flota / carros productivos | Rentabilidad por carro y comparativo entre carros |
| Comprador de carro usado | Hoja de vida verificable (Fase 2+) |
| Vendedor | Historial documentado que justifica mejor precio |

## Flujo principal del MVP

1. El usuario se registra e inicia sesión con **Clerk** (web o móvil) y confirma el correo según el flujo de Clerk.
2. Las apps obtienen el JWT de sesión de Clerk y lo envían a `web-services`.
3. Da de alta uno o más vehículos (catálogo, clase, servicio, actividad).
4. Registra gastos, tanqueos e ingresos con odómetro y fecha.
5. Consulta el resumen del vehículo (utilidad, costo por km, consumo) y los recordatorios.
6. En web, revisa reportes mensuales y anuales con más detalle.

## Pantallas del MVP

1. Login y registro (Clerk, temizado con el design system).
2. Lista de mis vehículos (tarjeta con utilidad o costo del mes).
3. Detalle del vehículo: resumen, línea de tiempo, próximos vencimientos.
4. Agregar gasto (captura rápida: monto, categoría, odómetro, foto).
5. Agregar tanqueo (galones, precio, odómetro, tanque lleno).
6. Agregar ingreso.
7. Recordatorios.
8. Reportes mensuales y anuales (web con más detalle; móvil resumen corto).

**Principio de UX:** registrar un tanqueo o gasto debe tomar menos de 15 segundos.

## En alcance (Fase 1 = MVP)

En el DDS, Fase 1 es el MVP. Estado de implementación: ver [`progress-tracker.md`](progress-tracker.md).

- Registro, login, sesión y recuperación de acceso vía **Clerk**.
- Un usuario tiene N vehículos; un vehículo tiene un solo propietario activo.
- Catálogo de marca, modelo, año y versión (seed).
- Clasificación en tres ejes: clase, tipo de servicio y actividad.
- Gastos, combustible, ingresos, recordatorios y costos recurrentes.
- Odómetro en cada evento.
- Dashboard por vehículo: costo del mes, ingresos, utilidad, costo por km, consumo.
- Foto de factura o documento (S3 compatible).
- Redis cache-aside para catálogo, reglas y resúmenes.
- Datos de referencia (pico y placa, SOAT, impuesto, gasolina) cargados por un administrador.
- `web-ui` (consulta y reportes) y `mobile-ui` (captura rápida).
- `web-services` como único backend de dominio.

**Hecho hoy:** portal `web-ui` 01–10 y API `web-services` 01–10 (datos reales en pantallas autenticadas).
**Pendiente para cerrar Fase 1:** `web-services-11`, Redis diferido, webhook Clerk, y todo `mobile-ui` 01–10.

## Fuera de alcance (Fase 1)

- MFA (TOTP / SMS) — activable después vía Clerk si el producto lo pide.
- Insights (comparador, proyecciones, simulador, bot).
- Hoja de vida pública, transferencia de propiedad, exportación PDF/Excel.
- Notificaciones push.
- Verificación de identidad o vehículo con foto.
- Gateway o BFF unificado.
- Monorepo o paquete compartido entre Next.js y Expo.
- Panel web de administración de reglas (solo API o carga controlada).
- Proyecto `auth-service` propio (reemplazado por Clerk).

## Criterios de éxito del MVP

1. Un usuario puede registrarse, confirmar correo e iniciar sesión en web y móvil con Clerk.
2. Puede dar de alta un vehículo y registrar gasto, tanqueo e ingreso en menos de 15 segundos por captura.
3. El resumen del vehículo muestra utilidad, costo por km y consumo con datos reales del periodo.
4. Los recordatorios por fecha y por km son visibles en el detalle del vehículo.
5. Redis puede vaciarse y el sistema sigue funcionando desde PostgreSQL.
6. La UI sigue `docs/design/design-system.md` sin una segunda paleta o tipografía.
