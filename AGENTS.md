# OpenAPI Linter with Azure API Center

## Project goal

Build a small ASP.NET Core Web API, generate an OpenAPI document from its endpoints, and verify linting locally with Spectral and in Azure API Center. This is a learning project. Week 2 focuses on C#/.NET and SQL fundamentals. Week 4 focuses on OpenAPI linting and API governance.

## Development environment

- macOS on Apple silicon, VS Code with Microsoft C# Dev Kit, and the .NET 10 SDK.
- Project name is `openapi-linter-with-api-center`. The app uses ASP.NET Core Minimal APIs.
- Use `http://localhost:5050` for local development. Set `applicationUrl` in the `http` profile in `Properties/launchSettings.json`. Run `dotnet run --launch-profile http` to select it explicitly.
- The starter template provides `GET /weatherforecast` and serves the generated spec at `/openapi/v1.json` in the Development environment.
- Keep generated `bin/` and `obj/` directories out of Git. Keep credentials and secrets out of source control.

## Current checkpoint

Check the repository before assuming any setup step is complete. An earlier project file named `..csproj` caused MSBuild error `MSB3024` because the output name resolved to `.`. The intended filename is `OpenApiLintDemo.csproj`. Verify `dotnet build` succeeds and both starter endpoints respond before changing the sample API.

## Implementation sequence

1. **Verify the starter API.** Build and run it, call `/weatherforecast`, and confirm the route appears under `paths` in `/openapi/v1.json`. Save one generated OpenAPI JSON file for the first linting exercise.
2. **Build a simple resource.** Replace the weather sample with a synthetic API registration request resource. Start with `POST /registration-requests` and `GET /registration-requests/{id}` using in-memory storage. Add input validation, explicit response types and status codes, and stable operation IDs.
3. **Complete the backend exercise.** Add the remaining CRUD operations, introduce SQL persistence through dependency injection, and use `async`/`await` for database I/O. Test a successful create, invalid input, and a missing record. Practice a two-minute English walkthrough covering the design, rationale, and one trade-off.
4. **Add local and CI linting.** Generate the OpenAPI JSON at build time with `Microsoft.Extensions.ApiDescription.Server`. Start with Spectral's `spectral:oas` ruleset, then add one custom rule. Verify a deliberate violation is reported and that fixing it clears the finding. Run build and lint in CI.
5. **Verify Azure API Center managed linting.** Use a sandbox API Center and synthetic data. Register the demo API and import its generated OpenAPI definition. Compare the portal findings with the local results. Use local Spectral for immediate PR feedback because Azure analysis runs asynchronously. Automate import after the manual flow works.

## How to collaborate

I'm new to starting a .NET project and want to write and understand the code myself. Use Codex as a guide and reviewer. Work one checkpoint at a time, explain unfamiliar .NET concepts in plain English, and give me a command or request I can run to verify each step. Explain what each suggested change does and why it belongs there. Make code changes when I explicitly ask for implementation. Keep the first pass simple and add abstractions when they solve a concrete problem.