namespace OpenApiLinter.Contracts;

public record CreateRegistrationRequest(
    string ApiName,
    string Description
);