using Microsoft.AspNetCore.Mvc;
using OpenApiLinter.Contracts;
using OpenApiLinter.Models;
using OpenApiLinter.Services;

namespace OpenApiLinter.Controllers;

[ApiController]
[Route("registration-requests")]
public class RegistrationRequestsController : ControllerBase
{
    private readonly RegistrationRequestService _service;

    public RegistrationRequestsController(
        RegistrationRequestService service)
    {
        _service = service;
    }

    [HttpPost(Name = "CreateRegistrationRequest")]
    [ProducesResponseType(typeof(RegistrationRequest), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<RegistrationRequest> Create(
        // Reads request JSON into the input record.
        [FromBody] CreateRegistrationRequest input)
    {
        var request = _service.Create(input.ApiName, input.Description);

        return CreatedAtAction(
            nameof(GetById),
            new { id = request.Id },
            request);
    }

    [HttpGet("{id:guid}", Name = "GetRegistrationRequestById")]
    [ProducesResponseType(typeof(RegistrationRequest), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<RegistrationRequest> GetById(Guid id)
    {
        var request = _service.GetById(id);

        if (request is null)
        {
            return NotFound();
        }

        return Ok(request);
    }
}