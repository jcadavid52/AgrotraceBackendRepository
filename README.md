# AgroTrace Backend

Plantilla de API .NET 10 con **arquitectura hexagonal (puertos y adaptadores)**, MediatR y EF Core. No contiene un contexto de negocio específico: el único feature incluido es un ejemplo (`Samples`) marcado para eliminar.

## Estructura y dependencias

```
AgroTrace.Domain          ── (sin dependencias)
AgroTrace.Application     ──> Domain
AgroTrace.Infrastructure  ──> Application ──> Domain
AgroTrace.Api             ──> Application + Infrastructure  (composition root)
```

```
   HTTP ──> Api ──> MediatR ──> Handler (Application)
                                  │
                                  ├──> Dominio (aggregates, reglas, Puertos)
                                  │        IRepository / IReadRepository / IUnitOfWork
                                  │        ISpecification / IClock / IDomainEvent
                                  └──> Infrastructure (adaptadores)
                                           EF Core, Outbox, Cache, Email, Identidad
```

**Reglas que no se deben romper:**

- El Dominio no referencia a ningún otro proyecto ni conoce EF, MediatR ni ASP.NET.
- Los contratos de persistencia (`IRepository`, `IReadRepository`, `IUnitOfWork`, `ISpecification`) viven en **Domain**; Application solo los consume.
- Application define puertos de casos de uso (`ICurrentUser`, `ICacheService`, `IEventPublisher`, etc.); Infrastructure los implementa.
- Los DTOs de respuesta no se usan en el Dominio. Las proyecciones optimizadas se modelan como puertos de Application.
- Api solo compone dependencias y expone HTTP; no contiene lógica de negocio.

## Capas

| Proyecto | Contenido principal |
|---|---|
| `AgroTrace.Domain` | `Entity`, `AggregateRoot`, `ValueObject`, `AuditableAggregateRoot`, `SoftDeletableAggregateRoot`, eventos de dominio, excepciones, repositorios y especificaciones. |
| `AgroTrace.Application` | MediatR, marcadores `ICommand`/`IQuery`, behaviours de validación, logging y transacción, excepciones de aplicación y features. |
| `AgroTrace.Infrastructure` | **Solo adaptadores de salida**, agrupados por capacidad y tecnología (ver abajo). |
| `AgroTrace.Api` | **Adaptadores de entrada y composición**: controladores, middlewares, health checks, OpenAPI/Scalar, mapeo de errores a ProblemDetails, workers (`OutboxDispatcherWorker`), arranque (`DatabaseInitializerHostedService`) y adaptadores de contexto HTTP (`CurrentUser`, `TenantProvider`, `CorrelationIdAccessor`). |

### Puertos y adaptadores

- **Puertos de entrada**: los casos de uso de Application, invocados vía `ISender` de MediatR. Los controladores y workers de Api los llaman.
- **Puertos de salida**: interfaces que Application necesita (`IOutboxStore`, `IDatabaseHealth`, `ICacheService`, `IEventPublisher`, `ICurrentUser`, etc.) y `IRepository`/`IUnitOfWork` en Domain. Infrastructure y Api los implementan.
- **Adaptadores de entrada** (Api): leen peticiones HTTP o disparan tareas periódicas y ejecutan un caso de uso.
- **Adaptadores de salida** (Infrastructure, y los de contexto HTTP en Api): implementan un puerto de salida contra una tecnología concreta.

Regla: Application no referencia EF Core ni ASP.NET; Infrastructure no referencia ASP.NET.

### Adaptadores de salida en Infrastructure

Cada puerto de salida tiene su carpeta por tecnología. Para cambiar de proveedor, añades una carpeta nueva y cambias un registro en `DependencyInjection.cs`.

```text
Infrastructure/
  Persistence/
    PersistenceOptions.cs                    configuración compartida
    Sql/EntityFramework/                  adaptador SQL actual (InMemory / SqlServer)
      AppDbContext.cs, Repositories/, Outbox/, Interceptors/, ...
    NoSql/MongoDb/                        futuro: IRepository con MongoDB
  Caching/InMemory/MemoryCacheService.cs  ICacheService con IMemoryCache
  Caching/Redis/                          futuro: ICacheService con Redis
  Email/Logging/LoggingEmailSender.cs     IEmailSender que solo registra en log
  Email/SendGrid/                         futuro: IEmailSender con SendGrid
  Messaging/RabbitMq/                     futuro: IMessageBus con RabbitMQ
  Clock/SystemClock.cs                    IClock del sistema
```

El consumidor de mensajes (RabbitMQ) va en Api, porque es un adaptador de entrada.

## Estructura del repositorio

Además de `src/`, la raíz contiene archivos de configuración del repositorio, del build, de contenedores y de la plantilla:

| Archivo | Para qué sirve |
|---|---|
| `AgroTrace.slnx` | Solución que agrupa los cuatro proyectos. `dotnet build AgroTrace.slnx` compila todo. |
| `global.json` | Fija la versión del SDK de .NET (`10.0.303`) para todo el equipo y para CI. `rollForward: latestFeature` permite parches de esa misma versión. |
| `Directory.Build.props` | Propiedades comunes a todos los proyectos: `net10.0`, `Nullable`, `ImplicitUsings` y `TreatWarningsAsErrors`, de modo que cualquier advertencia rompe el build. |
| `Directory.Packages.props` | Versiones de los paquetes NuGet centralizadas. Cada versión se declara una sola vez y los `.csproj` solo referencian el paquete. |
| `.config/dotnet-tools.json` | Herramientas locales del repositorio, como `dotnet-ef`. `dotnet tool restore` las instala con la versión exacta. |
| `.editorconfig` | Reglas de estilo para el IDE y los analizadores: indentación, codificación, finales de línea y `using`. |
| `.gitattributes` | Normaliza los finales de línea (CRLF) y marca qué archivos son texto o binarios. |
| `.gitignore` | Excluye de Git los archivos generados (`bin/`, `obj/`, `.vs/`) y los archivos de usuario (`*.user`). |
| `Dockerfile` | Construye la imagen de la API en dos etapas: compila y publica con el SDK, y luego copia el resultado a una imagen `aspnet` ligera. |
| `.dockerignore` | Excluye de la imagen `bin/`, `obj/`, `.git/`, `.vs/` y `README.md`, para que el contexto de build sea más pequeño. |
| `docker-compose.yml` | Levanta la API junto con SQL Server 2022 y configura `PersistenceOptions__*` por variables de entorno. |
| `.github/workflows/ci.yml` | Pipeline de GitHub Actions: restaura y compila la solución en cada push y pull request. No ejecuta tests, porque el repositorio no los incluye. |
| `.template.config/template.json` | Define la plantilla `dotnet new agrohex`. `sourceName` es el texto que se reemplaza por el nombre del nuevo proyecto y `exclude` evita copiar `bin/`, `obj/`, `.vs/` y `.git/`. |

## Ejecutar

```powershell
dotnet build AgroTrace.slnx
dotnet run --project src/AgroTrace.Api
```

- Scalar UI: `/scalar`
- OpenAPI JSON: `/openapi/v1.json`
- Health: `/health` (live) y `/ready` (base de datos)
- Ejemplo: `POST /api/v1/samples` con `{ "name": "Prueba" }`, luego `GET /api/v1/samples/{id}`

## Configuración

`PersistenceOptions` en `appsettings.json`:

| Clave | Valores | Descripción |
|---|---|---|
| `Provider` | `InMemory` (default) / `SqlServer` | Proveedor de EF Core. |
| `ConnectionString` | cadena | Obligatoria con `SqlServer`. |
| `DatabaseName` | cadena | Nombre de la BD en memoria. |
| `AutomaticMigrations` | `true`/`false` | Aplica migraciones al arrancar con SqlServer. |
| `AutomaticSeedData` | `true`/`false` | Ejecuta los `IDataSeeder` registrados. |
| `OutboxPollingIntervalSeconds` | entero | Frecuencia del despachador de eventos. |

Con SqlServer, crea la migración inicial desde el proyecto Api:

```powershell
dotnet tool restore
dotnet ef migrations add Initial --project src/AgroTrace.Infrastructure --startup-project src/AgroTrace.Api
dotnet ef database update --project src/AgroTrace.Infrastructure --startup-project src/AgroTrace.Api
```

## Secretos

La cadena de conexión y el nombre de la base de datos no van en el repositorio. `appsettings.json` deja `ConnectionString` vacía, y el valor real llega por una de estas vías, de mayor a menor prioridad:

1. Variables de entorno (`PersistenceOptions__ConnectionString`). Es lo que usa Docker y lo que se configura en el servidor de despliegue.
2. User secrets, solo en el entorno `Development`, para ejecutar la API fuera de Docker.
3. `appsettings.json`.

### Desarrollo local con user-secrets

```powershell
dotnet user-secrets set "PersistenceOptions:ConnectionString" "Server=localhost,1433;Database=AgroTrace;User Id=sa;Password=<contraseña>;TrustServerCertificate=True" --project src\AgroTrace.Api
dotnet user-secrets set "PersistenceOptions:DatabaseName" "AgroTraceDatabase" --project src\AgroTrace.Api
dotnet user-secrets list --project src\AgroTrace.Api
```

Los secretos se guardan fuera del repositorio, en el perfil de usuario. Para borrarlos: `dotnet user-secrets remove "<clave>" --project src\AgroTrace.Api` o `dotnet user-secrets clear --project src\AgroTrace.Api`.

### Docker con archivo `.env`

`docker-compose.yml` lee `MSSQL_SA_PASSWORD` y `PERSISTENCE_CONNECTION_STRING` del archivo `.env`, que está en `.gitignore`. Para crearlo:

```powershell
Copy-Item .env.example .env
```

Después rellena los valores. Si falta alguna variable, `docker compose` se detiene con un mensaje que indica cuál falta. `GHCR_OWNER` es el usuario u organización de GitHub, en minúsculas. Si no la defines, la imagen local se etiqueta como `ghcr.io/local/AgroTrace-api` y no se publica nada; la variable solo hace falta para publicar o para `docker compose pull`.

### Imagen publicada en GHCR

El workflow `.github/workflows/docker-publish.yml` construye la imagen y la publica en `ghcr.io/<owner>/AgroTrace-api` en cada push a `master` (etiqueta `latest`) y en cada tag `v*`. El `<owner>` lo toma automáticamente de GitHub.

- La primera publicación deja el paquete privado. Para hacerlo público: en GitHub, ve a **Packages → AgroTrace-api → Package settings → Change visibility**.
- Para usar la imagen publicada en lugar de construirla: `docker compose pull` y luego `docker compose up`.
- Para fijar una versión: define `IMAGE_TAG=v1.0.0` en `.env`.

### Producción

No uses archivos ni user-secrets. Define `PersistenceOptions__ConnectionString` como secreto o variable de entorno en la plataforma de despliegue (por ejemplo, secretos de GitHub Actions, Application settings de Azure App Service o un `Secret` de Kubernetes).

## Tests

El proyecto `tests/AgroTrace.Tests` contiene tres tipos de prueba:

| Carpeta | Qué comprueba | Herramientas |
|---|---|---|
| `Unit/` | Entidades, validadores y handlers de forma aislada. Las dependencias se sustituyen con NSubstitute. | xUnit, Shouldly, NSubstitute |
| `Integration/` | Peticiones HTTP reales contra la API con EF Core InMemory. | `WebApplicationFactory<Program>` |
| `Architecture/` | Reglas de dependencias entre capas y convenciones de nombres. | NetArchTest.Rules |

Los objetos de prueba se construyen con builders en `Builders/` (`SampleItemBuilder`, `CreateSampleItemCommandBuilder`, `CreateSampleItemRequestBuilder`). Para crear un builder nuevo, copia la estructura de `SampleItemBuilder`: valores por defecto válidos y métodos `With...` que devuelven `this`.

Las pruebas de integración usan el entorno `Test`, definido en `src/AgroTrace.Api/appsettings.Test.json`: InMemory, sin datos de ejemplo y sin despacho automático del outbox. Cada fábrica usa una base InMemory con nombre único, para que las pruebas no compartan datos.

```powershell
dotnet test
```

CI solo compila la solución. Para ejecutar las pruebas en cada push, añade un paso `dotnet test AgroTrace.slnx --no-restore --configuration Release` en `.github/workflows/ci.yml`.

## Multitenancy (opcional)

`ITenantProvider` devuelve el tenant del claim `tenant_id` del JWT autenticado (también acepta `tenantId` y `tid`). No se lee la cabecera `X-Tenant-Id` del cliente: cualquier persona podría falsificarla. Si no hay usuario autenticado o el claim falta, devuelve `null`. Inyéctalo en los handlers o en los filtros de EF cuando añadas aislamiento por tenant.

## Añadir un feature

1. Crea el aggregate y sus eventos en `Domain`.
2. Añade el comando/query, handler y validador en `Application/Features`.
3. Si necesitas un puerto nuevo: la interfaz de salida va en `Application/Ports/Out` (o en `Domain` si es persistencia) y el adaptador en `Infrastructure` o `Api`, según sea tecnología o contexto HTTP. Los contratos de entrada (`ICommand`, `IQuery`) están en `Application/Ports/In`.
4. Registra la implementación en el `DependencyInjection.cs` correspondiente.
5. Expón el caso de uso con un controlador en `Api/Controllers` usando `[Route("api/v1/[controller]")]`; coloca los DTOs de entrada en `Api/Contracts`, agrupados por feature.

Para convertir esto en un proyecto nuevo:

```powershell
dotnet new install .
dotnet new agrohex -n MiProyecto
```

`sourceName` es `AgroTrace`, así que `dotnet new` sustituye ese nombre por `MiProyecto` en namespaces, rutas y archivos.

Docker (construye la imagen con el `Dockerfile` y levanta la API junto con SQL Server definidos en `docker-compose.yml`):

```powershell
docker compose up --build
```
