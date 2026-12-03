using System.ComponentModel.DataAnnotations;

namespace OpenApiLinter.Contracts;

public record CreateRegistrationRequest(
    [Required] [StringLength(100)] string ApiName,
    [Required] [StringLength(500)] string Description);