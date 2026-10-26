# Spec: Catalogo y clasificacion

> **Fase 1 (única).** Fuente: `docs/carledger-diseno-final.md`. Estado implementación: **hecho parcial (faltan concepts)**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `web-services-03` |
| Fase | 1 |
| Proyecto | `web-services` |
| Dependencias | web-services-02 |

## Objetivo

Catalogo marcas/modelos/trims/clases/ciudades; categorias gasto objetivo; conceptos.

## Resultado esperado

GET catalogos; GET /catalog/expense-concepts; categorias fuel|maintenance|documents|other.

## Alcance

- Lectura catalogo seed Colombia + DIVIPOLA.
- Migracion categorias antiguas is_active=false.
- Redis catalog diferido a 11.

## Fuera de alcance

CRUD admin catalogo UI.

## Tecnologías

ASP.NET Core, EF Core, OpenAPI

## Contrato

GET /catalog/*; GET /catalog/expense-concepts.

Publicar/actualizar en `docs/context/dominio/api.md` y `modelo-de-datos.md` al implementar.

## Interfaz y lógica

Solo dominio Application / Persistence / Infrastructure según el caso. Sin UI.

## Validaciones

Según diseño final citado en Objetivo/Alcance. Mensajes 422 en español del diseño cuando aplique.

## Estados

`200` / `201` / `400` / `401` / `403` / `404` / `422` según operación.

## Caché

Invalidar summary/dashboard/catalog/rules según mutaciones (claves F1-02 / diseño §7). Sin Redis: PostgreSQL.

## Seguridad

JWT Clerk. Acceso por propietario hasta spec 16; desde 16 `IVehicleAccessService`.

## Criterios de aceptación

Siete conceptos; cuatro categorias activas.

## Pruebas mínimas

Integración del contrato; migración con reversa si hay esquema.