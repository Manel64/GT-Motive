# GT Motive Renting Microservice

Prueba técnica para **GT Motive**, desarrollada a partir de la plantilla de arquitectura hexagonal proporcionada.

El objetivo de la solución es implementar un microservicio .NET para la gestión básica de una flota de renting y, especialmente, dejar el proyecto correctamente **dockerizado**, de forma que pueda ejecutarse tanto desde Visual Studio como desde Docker.

---

## 1. Objetivo funcional

El microservicio permite:

- Crear vehículos.
- Consultar los vehículos disponibles para alquiler.
- Alquilar un vehículo a una persona.
- Devolver un vehículo previamente alquilado.

Además, se aplican las reglas de negocio solicitadas:

- Una persona no puede tener más de un vehículo alquilado simultáneamente.
- No se pueden incorporar a la flota vehículos con más de 5 años desde su fecha de fabricación.
- Un vehículo alquilado no puede volver a alquilarse hasta que haya sido devuelto.
- Un alquiler ya finalizado no puede devolverse de nuevo.

---

## 2. Arquitectura

La solución sigue la arquitectura hexagonal de la plantilla suministrada.

Estructura principal:

```text
Host
  ↓
Api
  ↓
ApplicationCore
  ↓
Domain

Infrastructure implementa los puertos definidos por Domain/ApplicationCore.
```

### Domain

Contiene el núcleo del negocio:

- Entidades.
- Value Objects.
- Interfaces/puertos.
- Reglas de dominio.

Principales elementos:

```text
Vehicles
├── Vehicle
├── VehicleId
├── LicensePlate
├── ManufacturingDate
├── IVehicleFactory
└── IVehicleRepository

Rentals
├── Rental
├── RentalId
├── PersonId
├── IRentalFactory
└── IRentalRepository

Interfaces
├── IUnitOfWork
└── IDateTimeProvider
```

### ApplicationCore

Contiene los casos de uso de la aplicación.

```text
CreateVehicle
GetAvailableVehicles
RentVehicle
ReturnVehicle
```

Cada caso de uso trabaja mediante puertos/interfaces y no depende directamente de la tecnología de persistencia ni de HTTP.

### Infrastructure

Contiene los adaptadores concretos de infraestructura:

- Factories.
- Proveedor de fecha/hora.
- Repositorios InMemory.
- Unit of Work InMemory.
- Logging y componentes de infraestructura heredados de la plantilla.

La persistencia utilizada para esta prueba es **InMemory**, para permitir ejecutar el proyecto sin necesidad de instalar SQL Server, MongoDB u otra dependencia externa.

### Api

Implementa los adaptadores HTTP.

Se utiliza:

- ASP.NET Core Web API.
- MediatR.
- Request Handlers.
- Presenters.
- Output Ports.
- DataAnnotations para validación de entrada.
- Swagger / OpenAPI.

### Host

Es el punto de entrada ejecutable del microservicio.

Responsabilidades principales:

- Arranque de ASP.NET Core.
- Dependency Injection.
- Configuración de Swagger.
- Configuración de logging.
- Configuración del pipeline HTTP.
- Integración con Docker / Visual Studio Container Tools.

---

## 3. Flujo de una petición

Ejemplo simplificado para crear un vehículo:

```text
HTTP POST /api/vehicles
        ↓
VehiclesController
        ↓
MediatR
        ↓
CreateVehicleRequestHandler
        ↓
CreateVehicleInput
        ↓
CreateVehicleUseCase
        ↓
IVehicleFactory
        ↓
IVehicleRepository
        ↓
IUnitOfWork
        ↓
ICreateVehicleOutputPort
        ↓
CreateVehiclePresenter
        ↓
HTTP 201 Created
```

---

## 4. Endpoints

### Crear vehículo

```http
POST /api/vehicles
```

Ejemplo:

```json
{
  "licensePlate": "1234ABC",
  "brand": "Toyota",
  "model": "Corolla",
  "manufacturingDate": "2024-05-10"
}
```

Respuesta esperada:

```http
201 Created
```

Ejemplo de respuesta:

```json
{
  "id": "b21b814d-9cbc-4ff2-8f28-1e3f72be28fc",
  "licensePlate": "1234ABC",
  "brand": "Toyota",
  "model": "Corolla",
  "manufacturingDate": "2024-05-10T00:00:00",
  "isAvailable": true
}
```

---

### Obtener vehículos disponibles

```http
GET /api/vehicles/available
```

Respuesta esperada:

```http
200 OK
```

Ejemplo:

```json
[
  {
    "id": "b21b814d-9cbc-4ff2-8f28-1e3f72be28fc",
    "licensePlate": "1234ABC",
    "brand": "Toyota",
    "model": "Corolla",
    "manufacturingDate": "2024-05-10T00:00:00"
  }
]
```

---

### Alquilar vehículo

```http
POST /api/rentals
```

Ejemplo:

```json
{
  "vehicleId": "b21b814d-9cbc-4ff2-8f28-1e3f72be28fc",
  "personId": "PERSON-001"
}
```

Respuesta esperada:

```http
201 Created
```

Ejemplo:

```json
{
  "rentalId": "c641bb13-4e09-48ac-8785-c5d7203248ab",
  "vehicleId": "b21b814d-9cbc-4ff2-8f28-1e3f72be28fc",
  "personId": "PERSON-001",
  "rentedAt": "2026-08-17T12:00:00+00:00",
  "isActive": true
}
```

---

### Devolver vehículo

```http
POST /api/rentals/{rentalId}/return
```

Ejemplo:

```http
POST /api/rentals/c641bb13-4e09-48ac-8785-c5d7203248ab/return
```

Respuesta esperada:

```http
200 OK
```

Ejemplo:

```json
{
  "rentalId": "c641bb13-4e09-48ac-8785-c5d7203248ab",
  "vehicleId": "b21b814d-9cbc-4ff2-8f28-1e3f72be28fc",
  "personId": "PERSON-001",
  "rentedAt": "2026-08-17T12:00:00+00:00",
  "returnedAt": "2026-08-17T13:00:00+00:00",
  "isActive": false
}
```

---

## 5. Reglas de negocio

### Antigüedad máxima del vehículo

La fecha de fabricación se encapsula en el Value Object:

```text
ManufacturingDate
```

La regla aplicada es:

```text
Antigüedad > 5 años → vehículo no admitido
Antigüedad = 5 años → permitido
Fecha futura         → no permitida
```

### Un alquiler activo por persona

Antes de crear un nuevo alquiler se consulta:

```text
IRentalRepository.HasActiveRental(PersonId)
```

Si devuelve `true`, se impide la operación.

### Disponibilidad del vehículo

La entidad `Vehicle` encapsula los cambios de estado mediante:

```text
Rent()
Return()
```

No se modifica directamente la propiedad de disponibilidad desde otras capas.

---

## 6. Requisitos

La solución se ha desarrollado respetando la versión de la plantilla entregada:

```text
.NET SDK 6.0.404
Target Framework: net6.0
Visual Studio 2022
Docker Desktop
```

> La versión de .NET se mantiene para conservar compatibilidad con la plantilla original de la prueba técnica.

Para verificar los SDK instalados:

```powershell
dotnet --list-sdks
```

El SDK esperado debe incluir:

```text
6.0.404
```

---

## 7. Ejecución local

Desde la raíz del repositorio:

```powershell
dotnet restore src\microservice.sln
dotnet build src\microservice.sln
```

También puede abrirse directamente:

```text
src\microservice.sln
```

en Visual Studio 2022.

### Proyecto de inicio

Seleccionar:

```text
GtMotive.Estimate.Microservice.Host
```

como proyecto de inicio.

La aplicación puede ejecutarse mediante:

```text
IIS Express
```

o mediante el perfil Docker.

### Swagger

Una vez iniciada la aplicación, Swagger está disponible en:

```text
/swagger
```

Por ejemplo:

```text
https://localhost:44312/swagger
```

El puerto puede variar según la configuración local de Visual Studio.

---

## 8. Docker

La dockerización utiliza un Dockerfile multi-stage basado en imágenes oficiales de Microsoft:

```text
mcr.microsoft.com/dotnet/sdk
mcr.microsoft.com/dotnet/aspnet
```

### Construcción manual

Desde la raíz del repositorio:

```powershell
docker build `
  -f src/GtMotive.Estimate.Microservice.Host/Dockerfile `
  -t gtmotive-renting .
```

### Ejecución manual

```powershell
docker run --rm -p 8080:80 `
  -e ASPNETCORE_ENVIRONMENT=Development `
  gtmotive-renting
```

Swagger:

```text
http://localhost:8080/swagger
```

### Visual Studio

El proyecto Host está configurado para usar contenedores Linux.

Configuración relevante:

```xml
<DockerDefaultTargetOS>Linux</DockerDefaultTargetOS>
<DockerfileContext>..\..</DockerfileContext>
```

El perfil Docker se define en:

```text
GtMotive.Estimate.Microservice.Host
└── Properties
    └── launchSettings.json
```

con:

```json
{
  "commandName": "Docker"
}
```

Esto permite seleccionar Docker como opción de ejecución desde Visual Studio.

---

## 9. .dockerignore

El repositorio incluye `.dockerignore` para reducir el contexto de construcción y evitar incluir archivos innecesarios.

Elementos principales ignorados:

```text
**/.git
**/.vs
**/.vscode
**/bin
**/obj
**/TestResults
**/*.user
**/*.suo
**/*.nupkg
```

---

## 10. Tests

La prueba incluye los tres niveles solicitados.

### Unit Tests

Proyecto:

```text
GtMotive.Estimate.Microservice.UnitTests
```

Ejemplo implementado:

```text
RentVehicleUseCaseTests
```

Comprueba de forma aislada que una persona que ya tiene un alquiler activo no pueda alquilar otro vehículo.

Se utilizan mocks para sustituir las dependencias externas del caso de uso.

---

### Functional Tests

Proyecto:

```text
GtMotive.Estimate.Microservice.FunctionalTests
```

Ejemplo implementado:

```text
RentVehicleFunctionalTests
```

Comprueba el flujo integrado de creación y alquiler utilizando los componentes reales de:

```text
ApplicationCore
Domain
Infrastructure
```

sin realizar llamadas HTTP contra el Host.

Entre otras comprobaciones:

```text
Rental.IsActive       == true
Vehicle.IsAvailable   == false
HasActiveRental(...)  == true
```

---

### Infrastructure Tests

Proyecto:

```text
GtMotive.Estimate.Microservice.InfrastructureTests
```

Ejemplo implementado:

```text
CreateVehicleEndpointTests
```

Comprueba la recepción HTTP y validación del modelo enviando una petición inválida a:

```http
POST /api/vehicles
```

y verificando:

```http
400 Bad Request
```

---

## 11. Ejecutar los tests

Desde la raíz:

```powershell
dotnet test src\microservice.sln
```

También pueden ejecutarse desde:

```text
Visual Studio
→ Prueba
→ Explorador de pruebas
```

Actualmente la solución incluye tests verdes en:

```text
UnitTests
FunctionalTests
InfrastructureTests
```

---

## 12. Verificación completa de la solución

Secuencia recomendada:

```powershell
dotnet restore src\microservice.sln

dotnet build src\microservice.sln

dotnet test src\microservice.sln

docker build `
  -f src/GtMotive.Estimate.Microservice.Host/Dockerfile `
  -t gtmotive-renting .

docker run --rm -p 8080:80 `
  -e ASPNETCORE_ENVIRONMENT=Development `
  gtmotive-renting
```

Después:

```text
http://localhost:8080/swagger
```

---

## 13. Circuito funcional recomendado

Para validar manualmente la aplicación desde Swagger:

### 1. Crear un vehículo

```http
POST /api/vehicles
```

### 2. Consultar disponibles

```http
GET /api/vehicles/available
```

El vehículo creado debe aparecer.

### 3. Alquilar

```http
POST /api/rentals
```

### 4. Consultar disponibles de nuevo

```http
GET /api/vehicles/available
```

El vehículo alquilado ya no debe aparecer.

### 5. Devolver

```http
POST /api/rentals/{rentalId}/return
```

### 6. Consultar disponibles de nuevo

```http
GET /api/vehicles/available
```

El vehículo debe volver a estar disponible.

---

## 14. Decisiones técnicas

### Arquitectura hexagonal

Se ha mantenido la separación entre negocio, casos de uso, infraestructura y presentación.

El objetivo es permitir sustituir adaptadores externos sin modificar el núcleo de negocio.

### MediatR

MediatR se utiliza en la capa API como mecanismo de desacoplamiento entre controllers y handlers.

El handler delega la ejecución en los casos de uso de ApplicationCore.

### Presenters / Output Ports

Los casos de uso no conocen conceptos HTTP.

Los Presenters de la API implementan los Output Ports y convierten el resultado de negocio en:

```text
200 OK
201 Created
400 Bad Request
404 Not Found
```

según corresponda.

### Persistencia InMemory

Se ha escogido una implementación InMemory para mantener el ejercicio autocontenido.

Ventajas para esta prueba:

- No requiere instalar una base de datos.
- Facilita la ejecución local.
- Facilita la ejecución dentro del contenedor.
- Mantiene el foco en arquitectura y reglas de negocio.

Los puertos permiten sustituir posteriormente esta implementación por MongoDB, SQL Server u otro mecanismo de persistencia.

### IDateTimeProvider

Se utiliza una abstracción del tiempo:

```text
IDateTimeProvider
```

para evitar acoplar los casos de uso directamente a:

```csharp
DateTime.UtcNow
```

Esto facilita tests deterministas.

### Factories

La creación concreta de entidades está delegada a factories implementadas en Infrastructure:

```text
IVehicleFactory → VehicleFactory
IRentalFactory  → RentalFactory
```

---

## 15. Consideraciones de seguridad y repositorio

Antes de publicar el repositorio se recomienda comprobar que no se incluyen:

```text
Personal Access Tokens
Passwords
API Keys
Connection Strings privadas
Secrets
```

El repositorio no debe contener credenciales necesarias para realizar el build o ejecutar el contenedor.

---

## 16. Estructura simplificada

```text
.
├── .dockerignore
├── README.md
├── global.json
│
├── src
│   ├── microservice.sln
│   │
│   ├── GtMotive.Estimate.Microservice.Domain
│   ├── GtMotive.Estimate.Microservice.ApplicationCore
│   ├── GtMotive.Estimate.Microservice.Infrastructure
│   ├── GtMotive.Estimate.Microservice.Api
│   └── GtMotive.Estimate.Microservice.Host
│       └── Dockerfile
│
└── test
    ├── unit
    ├── functional
    └── infrastructure
```

---

## 17. Estado de la implementación

```text
[OK] Crear vehículos
[OK] Consultar vehículos disponibles
[OK] Alquilar vehículos
[OK] Devolver vehículos

[OK] Máximo un alquiler activo por persona
[OK] Antigüedad máxima de 5 años

[OK] Arquitectura hexagonal
[OK] Swagger / OpenAPI
[OK] Persistencia InMemory

[OK] Unit Test
[OK] Functional Test
[OK] Infrastructure Test

[OK] Ejecución local
[OK] Dockerfile
[OK] Ejecución en Docker
[OK] Integración de Docker con Visual Studio
```

---

## 18. Entrega

La entrega de la prueba se realiza mediante un repositorio Git público.

Antes de entregar se recomienda ejecutar:

```powershell
dotnet build src\microservice.sln
dotnet test src\microservice.sln
docker build -f src/GtMotive.Estimate.Microservice.Host/Dockerfile -t gtmotive-renting .
```

y verificar que todos los comandos finalizan correctamente.

---

## Autor Manel Jiménez Bautista

Prueba técnica desarrollada para el proceso de selección de **GT Motive**.
