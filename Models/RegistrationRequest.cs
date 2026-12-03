namespace OpenApiLinter.Models;

public record RegistrationRequest(
    Guid Id,
    string ApiName,
    string Description,
    DateTimeOffset CreatedAt);