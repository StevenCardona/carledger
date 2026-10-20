# Spec: Adjuntos

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-09` |
| Fase | 1 (MVP) |
| Proyecto | `web-services` |
| Dependencias | `web-services-04` |

## Objetivo

Permitir adjuntar foto de factura o documento a un vehículo (y relacionarlo a un gasto cuando aplique) usando almacenamiento S3 compatible.

## Resultado esperado

`POST /attachments` sube el archivo, guarda metadatos en `attachments` y devuelve id/url usable desde gastos.

## Alcance

- Tabla `attachments` ya existe (metadatos: vehicle_id, tipo, storage_key, entidad relacionada opcional).
- Subida a bucket S3 compatible.
- Límite de tamaño (5 MB) y tipos MIME (jpeg, png, webp, pdf).
- Soft delete del metadato; borrado del objeto según política simple del MVP.
- URLs firmadas de corta duración.

## Fuera de alcance

- OCR.
- Verificación de documentos (Fase 3).
- Galería completa de medios.

## Tecnologías

ASP.NET Core, SDK S3 compatible, EF Core, OpenAPI. Paquetes de `library-docs.md`.

## Contrato

Detalle: [`docs/context/dominio/api.md`](../../../context/dominio/api.md).

| Método | Ruta |
| --- | --- |
| `POST` | `/attachments` (multipart) |
| `GET` | `/vehicles/{id}/attachments` |
| `GET` | `/attachments/{id}` |
| `DELETE` | `/attachments/{id}` |

## Interfaz y lógica

Validar ownership del vehículo → validar MIME/tamaño → subir → persistir → devolver id y URL firmada. Gastos referencian `attachmentId`.

## Validaciones

- Tamaño máximo 5 MB.
- MIME allowlist.
- `vehicleId` del propietario activo.
- Perfil completo.

## Estados

`201` creado; `400` archivo inválido; `401`/`403`; `404`; `413` si aplica.

## Caché

No aplica.

## Seguridad

- Acceso solo al propietario.
- URLs firmadas de corta duración si el bucket no es público.
- No ejecutar contenido subido; solo almacenamiento.

## Criterios de aceptación

- [x] Usuario sube una imagen y recibe `attachmentId`.
- [x] `GET /vehicles/{id}/attachments` lista los adjuntos del propietario.
- [x] Otro usuario no puede leer el adjunto.
- [x] Archivo no permitido se rechaza.
- [x] Un gasto puede referenciar el adjunto (`attachmentId` en spec 05).

## Pruebas mínimas

- Subida JPEG válida.
- MIME rechazado.
- Acceso cruzado.
