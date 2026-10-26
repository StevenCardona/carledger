> **Reglas que prevalecen** (diseño final §11): F2-07 — CSV, Excel y PDF del dataset periodo/vehículo.

# Spec: Exportación de movimientos

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-f2-06` |
| Fase | 2 |
| Proyecto | `web-services` |
| Dependencias | `web-services-05`, `web-services-06`, `web-services-07`, `web-services-10` |

## Objetivo

Entregar un dataset del periodo (gastos, tanqueos, ingresos, summary) listo para que el cliente genere PDF/Excel o para descarga tabular.

## Resultado esperado

Endpoint autenticado que, dado vehículo (o flota del usuario) y rango, devuelve JSON estructurado o archivo (CSV/Excel) de movimientos del periodo.

## Alcance

- `GET /vehicles/{id}/export?from=&to=&format=json|csv` (y/o `GET /exports/fleet?...`).
- Incluir: filas de expenses (con categoría), fuel-logs, incomes, totales alineados al summary.
- Formato JSON siempre; CSV mínimo viable; Excel opcional si la librería aprobada lo permite (`library-docs.md`).

## Fuera de alcance

- Generación de PDF en servidor (puede quedar en cliente web).
- Envío por correo.
- Contabilidad multi-empresa / NIIF.

## Tecnologías

ASP.NET Core; CSV nativo o librería aprobada en `library-docs.md` antes de instalar.

## Contrato

Publicar en `api.md` (content-types, columnas CSV).

## Interfaz y lógica

Misma autorización que listados; ensamblar filas; streaming si el volumen es alto.

## Validaciones

Rango válido; ownership; límite de rango (p. ej. máx. 2 años) para evitar abusos.

## Estados

`200`; `400`; `401`/`403`; `404`.

## Caché

No cachear exportaciones personalizadas (o TTL muy corto).

## Seguridad

JWT + ownership; no exportar vehículos ajenos.

## Criterios de aceptación

- [ ] Export JSON coincide con listados del periodo + totales del summary.
- [ ] CSV descargable con columnas documentadas.
- [ ] Rango inválido o excesivo → 400.
- [ ] Contrato en `api.md`.

## Pruebas mínimas

- Mes con movimientos.
- Mes vacío.
- Vehículo ajeno.
