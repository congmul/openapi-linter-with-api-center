# Project Folder Structure

This project uses controller-based ASP.NET Core APIs. Files are grouped by responsibility so application startup, HTTP handling, data definitions, and application operations are easier to understand separately.

## Current structure

```text
openapi-linter-with-api-center/
├── Controllers/
│   ├── RegistrationRequestsController.cs
│   └── WeatherForecastController.cs
├── Contracts/
│   └── CreateRegistrationRequest.cs
├── Models/
│   ├── RegistrationRequest.cs
│   └── WeatherForecast.cs
├── Services/
│   └── RegistrationRequestService.cs
├── Properties/
│   └── launchSettings.json
├── doc/
│   ├── folder-structure.md
│   └── project-files-explained.md
├── Program.cs
├── OpenApiLinter.csproj
├── OpenApiLinter.http
├── appsettings.json
├── appsettings.Development.json
├── AGENTS.md
└── README.md
```

The registration controller, contract, model, and service files are currently empty placeholders. Their responsibilities below describe the intended implementation. The weather controller and model contain the existing sample API.

## Responsibilities

### Controllers — HTTP requests and responses

Controllers define routes and handle HTTP concerns. They accept request data, call application services, and select response status codes and bodies.

`RegistrationRequestsController.cs` will handle:

- `POST /registration-requests`: accept a request and return `201 Created`.
- `GET /registration-requests/{id}`: return a resource with `200 OK`, or `404 Not Found` when it does not exist.

The controller should delegate application operations to the service as those operations are introduced. It should not contain SQL queries.

`WeatherForecastController.cs` currently handles `GET /weatherforecast`. Keep it as a working reference while learning the controller structure.

### Contracts — data exchanged with API clients

Contracts describe the shape of incoming requests and outgoing responses.

`CreateRegistrationRequest.cs` will define the fields a client supplies, such as `ApiName` and `Description`. The client does not choose the server-generated ID or creation time.

A separate response contract can be added later if we need to control which model fields are exposed. For the first implementation, returning the registration model directly is sufficient.

### Models — application data

Models represent data used inside the application.

`RegistrationRequest.cs` will represent a registration request with its ID, API name, description, and creation timestamp. `WeatherForecast.cs` already defines the weather response data.

A model is a role in the application, not a C# keyword. A model can be implemented as a `record` or a `class`. Putting a type here does not automatically create a database table.

### Services — application operations

`RegistrationRequestService.cs` will perform operations such as creating a registration request and finding one by ID. The first version will use in-memory storage, so data will disappear when the application restarts.

The service will return application data. The controller will translate the result into an HTTP response. For example, the service can return `null` for a missing record, and the controller can return `NotFound()`.

When implemented, the service must be registered with dependency injection in `Program.cs`. Dependency injection lets ASP.NET Core supply the service to a controller's constructor. Simply placing a file in `Services` does not register it. We will choose its lifetime deliberately so the in-memory data can be shared across requests.

### Program.cs — assemble and start the application

`Program.cs` configures the application, registers services, connects routes, and starts the server.

The current controller setup includes:

```csharp
builder.Services.AddControllers();
```

This registers the framework services needed for controllers. It belongs before `builder.Build()`.

```csharp
app.MapControllers();
```

This connects routes declared with controller attributes. It belongs after `builder.Build()` and before `app.Run()`.

ASP.NET Core discovers eligible controller classes; you do not register each controller individually. The `Controllers` folder is an organizational convention, not the mechanism for discovery.

The existing `AddOpenApi()` and `MapOpenApi()` setup generates and exposes the OpenAPI document. It does not itself add a Swagger UI.

### Properties — local launch configuration

`Properties/launchSettings.json` defines local launch profiles, including the listening URL and environment name. Use the project's `http` profile with:

```bash
dotnet run --launch-profile http
```

### doc — learning notes and project documentation

This folder contains explanations and reference material. See [Project Files Explained](project-files-explained.md) for the startup code and supporting file details. That document records the initial project names and settings; the tree above reflects the current names.

### Other root files

| File | Purpose |
| --- | --- |
| `OpenApiLinter.csproj` | Build settings, target framework, and package references. |
| `OpenApiLinter.http` | Saved HTTP requests for manual testing. |
| `appsettings.json` | Base application settings. |
| `appsettings.Development.json` | Settings applied in the Development environment. |
| `README.md` | Project overview and getting-started instructions. |
| `AGENTS.md` | Project goals and collaboration instructions for coding agents. |

Generated `bin/` and `obj/` folders contain build output and intermediate files. Keep them out of Git.

## Intended registration request flow

```text
Client sends POST /registration-requests with JSON
    ↓
ASP.NET Core binds JSON to CreateRegistrationRequest
    ↓
RegistrationRequestsController calls RegistrationRequestService
    ↓
Service creates and stores a RegistrationRequest
    ↓
Controller returns HTTP 201 with the resource
```

Request validation will be added explicitly. A folder or a record declaration alone does not enforce rules such as requiring a nonblank API name.

## Folders and namespaces

Folders organize files on disk. Namespaces organize types in C# code. Matching them is a useful convention, but creating a folder does not automatically declare a namespace.

For example, a model file declares:

```csharp
namespace OpenApiLinter.Models;
```

A controller can then refer to its types by adding:

```csharp
using OpenApiLinter.Models;
```

Keep filenames consistent with their types, such as `WeatherForecast.cs` containing `WeatherForecast`. C# type names are case-sensitive.

## How the structure can grow

Start with these folders and one registration service. When SQL persistence is introduced, add a `Data` folder for database access as needed. Introduce interfaces or repositories when they solve a concrete problem rather than creating an extra layer for every class immediately.

After implementing each small step, verify compilation from the project root:

```bash
dotnet build
```

Empty placeholder files do not create endpoints or register services. Once the registration endpoints are implemented, verify their HTTP responses and their entries in `/openapi/v1.json` too.
