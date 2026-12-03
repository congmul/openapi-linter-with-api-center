// What this Concurrent for? It is used to store the registration requests in a thread-safe manner, allowing multiple threads to add and retrieve requests without causing data corruption or race conditions.
using System.Collections.Concurrent;
using OpenApiLinter.Models;

namespace OpenApiLinter.Services;

public class RegistrationRequestService
{
    // Stores records by their IDs and supports access from simultaneous HTTP requests.
    private readonly ConcurrentDictionary<Guid, RegistrationRequest> _requests = new();

    public RegistrationRequest Create(string apiName, string description)
    {
        var request = new RegistrationRequest(
            Guid.NewGuid(),
            apiName,
            description,
            DateTimeOffset.UtcNow);

        _requests[request.Id] = request;

        return request;
    }

    public RegistrationRequest? GetById(Guid id)
    {
        return _requests.TryGetValue(id, out var request)
            ? request
            : null;
    }
}