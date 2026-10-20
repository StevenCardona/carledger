# Code standards — web-services

## Mentalidad

- Una unidad de dominio por spec; no mezclar gastos con pantallas de login (la identidad es Clerk).
- Validar en el borde; reglas de negocio en casos de uso de Application.
- Toda consulta filtrada por el usuario autenticado y la propiedad activa del vehículo.
- Clean Architecture, SOLID y clean code sin sobreingeniería: preferir piezas pequeñas y mantenibles a un solo bloque difícil de cambiar.
- Todo el código (archivos, carpetas, tipos, comentarios XML públicos) en inglés.
- Un tipo por archivo. Nombres legibles y largos si hace falta.

## C#

- Nullable reference types habilitados.
- Validación de entrada (FluentValidation sobre los `Input`) antes de persistir.
- Asincronía con `async`/`await`.
- Soft delete: no borrar filas físicas en el MVP; marcar `deleted_at`.
- Moneda COP por defecto en valores monetarios; fecha en cada evento.
- Odómetro: rechazar valores menores al último registrado del vehículo (salvo el flujo de corrección del spec).

## Capas y organización

Solución bajo `web-services/src/`. Prefijo de proyectos: `CarLedger.WebServices.*`. Seis capas de Clean Architecture.

| Proyecto | Posee |
| --- | --- |
| `CarLedger.WebServices.Common` | `Result<T>`, mensajes (`Code`, `Text`) y el estado que la Web API traduce a HTTP. Sin ASP.NET ni EF. |
| `CarLedger.WebServices.Domain` | Entidades en `Entities/{Context}/` (Identity, Geography, Catalog, Vehicles, Expenses, Incomes, Operations, Reference, Common), constantes, puertos (`IRepository<T>`, `IReadOnlyRepository<T>`, `IUnitOfWork`, caché, almacenamiento). Sin EF, sin HTTP, sin SDKs. |
| `CarLedger.WebServices.Application` | Features → casos de uso (CRUD, summary, adjuntos). Lógica, cálculos, validación y orquestación de puertos. |
| `CarLedger.WebServices.Persistence` | `CoreDbContext`, `Configurations/{Context}/` (espejo del dominio), `Seed/`, `Repositories/`, `UnitOfWork/`, `Migrations/`. Esquema `core`. |
| `CarLedger.WebServices.Infrastructure` | Adaptadores externos: Redis, S3, validación JWT (JWKS de Clerk). |
| `CarLedger.WebServices.WebApi` | DI, rutas `/api/v1`, Swagger, controladores y presenters opcionales. Sin reglas de negocio. |

Target framework: **.NET 8**.

### Dependencias

- Web API → Application, Persistence, Infrastructure, Common (Persistence e Infrastructure solo para registrar DI).
- Application → Domain, Common.
- Persistence → Domain, Common.
- Infrastructure → Domain, Common.
- Domain → Common.

Los controladores dependen de la interfaz del caso de uso. No llaman a Redis, S3 ni al `DbContext` directamente. Application **nunca** inyecta `DbContext`.

### Persistencia: `IRepository<T>`, `IReadOnlyRepository<T>`, `IUnitOfWork`

Puertos en `Domain/Ports/` (o `Domain/Repositories/`). Implementaciones en `Persistence/Repositories/` y `Persistence/UnitOfWork/`.

| Puerto | Uso |
| --- | --- |
| `IReadOnlyRepository<TEntity>` | Solo lectura (listados, detalle, queries). Sin `Add` / `Update` / `Remove`. |
| `IRepository<TEntity>` | Mutaciones (`Add`, `Update`, `Remove` / soft-delete). Los casos de uso de escritura inyectan este. |
| `IUnitOfWork` | `SaveChangesAsync`. Un commit por caso de uso al final del flujo feliz. |

- Caso de uso de **lectura**: inyecta `IReadOnlyRepository<Vehicle>` (y otros `IReadOnlyRepository<T>` que necesite) en el constructor; los usa en `ExecuteAsync`.
- Caso de uso de **escritura**: inyecta `IRepository<Vehicle>` + `IUnitOfWork`; tras mutar, `await unitOfWork.SaveChangesAsync(cancellationToken)`.
- DI open-generic en `AddPersistence(...)`: `IRepository<>` → `Repository<>`, `IReadOnlyRepository<>` → implementación de solo lectura o la misma clase si el contrato lo permite, `IUnitOfWork` → `UnitOfWork`. Web API llama `AddPersistence` y `AddApplication` desde `Program.cs`.
- Preferir el genérico antes de crear `IVehicleRepository`. Solo un puerto específico si un query no cabe en el genérico.

Ejemplo escritura:

```csharp
public sealed class CreateVehicleUseCase(
    IRepository<Vehicle> vehicleRepository,
    IUnitOfWork unitOfWork) : ICreateVehicleUseCase
{
    public async Task<Result<CreateVehicleOutput>> ExecuteAsync(
        CreateVehicleInput input,
        CancellationToken cancellationToken)
    {
        // validate → map → vehicleRepository.Add(...) → unitOfWork.SaveChangesAsync(...)
    }
}
```

Ejemplo lectura:

```csharp
public sealed class ListVehiclesUseCase(
    IReadOnlyRepository<Vehicle> vehicleReadRepository) : IListVehiclesUseCase
{
    public async Task<Result<ListVehiclesOutput>> ExecuteAsync(
        ListVehiclesInput input,
        CancellationToken cancellationToken)
    {
        // queries via vehicleReadRepository only
    }
}
```

### Application por feature

Ejemplo: `Vehicles/UseCases/CreateVehicle/`

| Pieza | Nombre fijo |
| --- | --- |
| Interfaz | `ICreateVehicleUseCase` |
| Implementación | `CreateVehicleUseCase` |
| Entrada | `CreateVehicleInput` |
| Salida | `CreateVehicleOutput` |
| Validador | `CreateVehicleInputValidator` |

Contrato:

```csharp
Task<Result<CreateVehicleOutput>> ExecuteAsync(CreateVehicleInput input, CancellationToken cancellationToken);
```

- `Result<T>` lleva `Data`, `Messages` y un estado. Fallos esperados vuelven en ese resultado.
- Excepciones solo para fallos inesperados; un manejador de la Web API los convierte al mismo sobre con `500` y texto genérico.
- Modelos compartidos dentro de la feature: carpeta hermana (`Vehicles/Models/`). Entre features: Common o Domain según corresponda.

### Web API por feature

```text
Api/V1/Vehicles/
  VehiclesController.cs
  Presenters/   # solo si hace falta transformar Output → contrato público
```

Rutas del spec bajo `/api/v1` (ej. `GET /api/v1/vehicles`). No crear carpetas `Presenters/` vacías. Este servicio no emite ni renueva JWT (Clerk).

Swagger (Swashbuckle): en Development, UI en `/swagger` con esquema Bearer JWT (token de Clerk) para probar rutas protegidas.

## Respuestas HTTP

Sobre fijo:

```json
{
  "data": {},
  "messages": [{ "code": "VEHICLE_NOT_FOUND", "text": "Vehicle was not found." }],
  "statusCode": 404
}
```

- `data` es `null` cuando no hay carga útil.
- `messages` es siempre un arreglo (vacío si no hay nada que decir).
- El `statusCode` del cuerpo coincide con el código HTTP de la respuesta.

Códigos: `200`/`201` éxito, `400` validación, `401` no autenticado, `403` no autorizado, `404` no encontrado, `409` conflicto, `429` límite, `500` error interno (mensaje genérico).

## Auth en este servicio

- Validar JWT de sesión de **Clerk** con el JWKS del Authority de Clerk.
- No emitir ni renovar tokens.
- Mapear el subject (`sub`) del token al usuario de dominio.
- Rechazar `401` si el token falta o es inválido; `403` si el usuario no es propietario activo del vehículo.

## Caché

- Patrón cache-aside.
- Claves: `cl:{entorno}:{dominio}:{id}`.
- Invalidar al escribir el dato que alimenta la clave (ver spec de datos de referencia y caché).

## Dependencias

Solo las de `library-docs.md` de este proyecto.
