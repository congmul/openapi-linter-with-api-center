# Understanding the .NET Project Files

This project is a **Minimal API**: an ASP.NET Core web app that defines HTTP endpoints directly in code. Start with three files: `Program.cs`, the `.csproj` file, and `launchSettings.json`.

## 1. Program.cs — application startup and request handling

[`Program.cs`](../Program.cs) is the entry point of the application. C# allows startup code directly in this file without an explicit `Main()` method.

### Prepare the application

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Creates the application builder. It prepares configuration, logging, and a place to register services the app needs. `args` contains command-line arguments.

```csharp
builder.Services.AddOpenApi();
```

Registers the services that generate an OpenAPI document: a machine-readable description of endpoints, inputs, and responses. Services are capabilities made available to the application. Database access can be registered here later.

```csharp
var app = builder.Build();
```

Builds the app using the setup above. After this, you configure how it handles HTTP requests.

### Expose the OpenAPI document

```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
```

Exposes the generated OpenAPI document at `/openapi/v1.json`, but only when the app runs in the `Development` environment.

- `AddOpenApi()` registers the document-generation capability.
- `MapOpenApi()` creates the HTTP endpoint where you can retrieve the document.

### Configure middleware

```csharp
app.UseHttpsRedirection();
```

Adds **middleware**: code that participates in processing incoming requests. This middleware redirects HTTP requests to HTTPS when an HTTPS destination is configured.

### Define an endpoint

The following is an abbreviated version of the weather endpoint:

```csharp
app.MapGet("/weatherforecast", () =>
{
    // Generate sample forecasts here.
    return forecast;
})
.WithName("GetWeatherForecast");
```

- `MapGet` handles HTTP **GET** requests.
- `"/weatherforecast"` is the URL path.
- `() => { ... }` is the function that runs for each matching request.
- The returned forecast array is serialized into JSON.
- `WithName(...)` names the endpoint and supplies its OpenAPI operation ID.

In the actual implementation, `Enumerable.Range(1, 5)` produces five numbers. `Select` uses each number to create a forecast with a future date, a random temperature, and a random summary. `ToArray()` collects the results into an array.

### Start the server

```csharp
app.Run();
```

Starts the web server and keeps it listening for requests.

### Define the response data

```csharp
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
```

Declares the data structure for each forecast. A `record` is a C# type convenient for representing data. `string?` means `Summary` may be a string or `null`. The `TemperatureF` property calculates Fahrenheit from Celsius.

Although this declaration appears after `app.Run()`, it defines a type; it is not a startup step.

## 2. OpenApiLintDemo.csproj — project build settings

[`OpenApiLintDemo.csproj`](../OpenApiLintDemo.csproj) describes the project and its dependencies.

| Setting | Meaning |
| --- | --- |
| `Sdk="Microsoft.NET.Sdk.Web"` | Uses the build tooling for ASP.NET Core web applications. |
| `TargetFramework` → `net10.0` | Targets .NET 10. |
| `Nullable` → `enable` | Enables compiler checks that help catch potential null-reference mistakes. |
| `ImplicitUsings` → `enable` | Automatically imports common namespaces, so fewer `using` statements are needed. |
| `PackageReference` | Adds an external package; this project uses `Microsoft.AspNetCore.OpenApi`. |
| `RootNamespace` → `_` | Sets the default namespace used by some tooling; `_` is an unusual value in the initial project. |

You generally do not need to list every `.cs` file here. The SDK automatically includes C# source files in the project directory.

## 3. Properties/launchSettings.json — local launch settings

[`Properties/launchSettings.json`](../Properties/launchSettings.json) defines local launch profiles.

The `http` profile specifies:

- The listening URL.
- The `Development` environment, which enables the OpenAPI endpoint.
- Whether to open a browser automatically.

Select that profile with:

```bash
dotnet run --launch-profile http
```

At the time of the initial explanation, the file used port `5111`, while the project instructions specified `5050`. To follow those instructions, set the `http` profile's `applicationUrl` to `http://localhost:5050` and update the address in `OpenApiLintDemo.http` too. Use the configured port when testing.

## 4. Other files and generated folders

| File or folder | Purpose |
| --- | --- |
| [`appsettings.json`](../appsettings.json) | Base application configuration. Initially controls logging and allowed host names. |
| [`appsettings.Development.json`](../appsettings.Development.json) | Development-specific configuration. Matching settings override the base file in Development. |
| [`OpenApiLintDemo.http`](../OpenApiLintDemo.http) | Saved HTTP requests for manually testing the API with a compatible editor extension. |
| [`.gitignore`](../.gitignore) | Tells Git which files to ignore, including build output. |
| `bin/` | Generated compiled application output. |
| `obj/` | Generated intermediate files used during restore and compilation. |

Keep generated `bin/` and `obj/` directories, credentials, and secrets out of source control.

## 5. How this connects to the linting POC

```text
Program.cs endpoints
    → generated /openapi/v1.json
    → Spectral / Azure API Center analysis
```

The API implementation supplies the endpoint information. The OpenAPI generator describes that API as JSON. Spectral and Azure API Center can analyze that document against API rules.

## 6. Verify the starter API

From the project root, run:

```bash
dotnet build
dotnet run --launch-profile http
```

In another terminal, call both endpoints. These commands use the initial port `5111`; replace it with `5050` if you update the launch profile:

```bash
curl http://localhost:5111/weatherforecast
curl http://localhost:5111/openapi/v1.json
```

The first should return forecast JSON. The second should contain `/weatherforecast` under `paths`. That confirms the API and its generated description are connected.
