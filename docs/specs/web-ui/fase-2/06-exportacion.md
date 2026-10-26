> **Reglas que prevalecen** (diseño final §11): F2-07 — Descarga CSV/Excel/PDF según API.

# Spec: Exportación (web-ui)

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-ui-f2-06` |
| Fase | 2 |
| Proyecto | `web-ui` |
| Dependencias | `web-ui-10`, `web-services-f2-06` |

## Objetivo

Exportar movimientos del periodo desde el Home/dashboard o el detalle, usando el dataset del API (CSV/Excel/JSON) y, si aplica, PDF generado en cliente.

## Resultado esperado

Acción “Exportar” en Home (`/`) y/o detalle: elige formato → descarga archivo. Totales alineados al summary del periodo seleccionado.

## Alcance

- Botón/menú de exportación con periodo actual (mes/año o from/to del dashboard).
- Descarga CSV (mínimo) vía API; Excel si el API lo ofrece; PDF opcional en cliente a partir del JSON.
- Ámbito: un vehículo o flota según el selector del Home.

## Fuera de alcance

- Envío por correo.
- Plantillas contables personalizadas.

## Tecnologías

Next.js, design system, cliente API; librería PDF solo si está en `library-docs.md`.

## Contrato

Export de `web-services-f2-06`.

## Interfaz y lógica

Click → request con from/to → blob download. Empty periodo: mensaje, no archivo vacío engañoso (o CSV solo cabeceras documentado).

## Validaciones

Errores de rango del API visibles.

## Estados

Idle, generando, error, éxito (toast).

## Caché

No cachear blobs de export.

## Seguridad

Ruta autenticada; no filtrar exports ajenos.

## Criterios de aceptación

- [ ] CSV descarga y coincide con movimientos del periodo.
- [ ] Totales alineados al summary.
- [ ] Flota y un vehículo según selector.
- [ ] Sin datos inventados en el archivo.

## Pruebas mínimas

- Mes con datos.
- Mes vacío.
- Error de red.
