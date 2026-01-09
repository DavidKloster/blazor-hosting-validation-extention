using System.Collections.Concurrent;

namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

public sealed class ProblemTypeRegistry
{
    private readonly ConcurrentDictionary<string, ProblemTypeDescriptor> _registry = new();

    public ProblemTypeRegistry()
    {
        RegisterDefaults();
    }

    /// <summary>
    /// Registers a new problem type descriptor with the specified code, title, status code, and optional description.
    /// </summary>
    /// <remarks>If a problem type with the specified code already exists, this method does not overwrite the
    /// existing descriptor.</remarks>
    /// <param name="code">The unique code that identifies the problem type. Cannot be null or empty.</param>
    /// <param name="title">The short, human-readable title for the problem type. Cannot be null or empty.</param>
    /// <param name="statusCode">The HTTP status code associated with the problem type.</param>
    /// <param name="description">An optional detailed description of the problem type. May be null.</param>
    /// <returns>The current <see cref="ProblemTypeRegistry"/> instance, enabling method chaining.</returns>
    public ProblemTypeRegistry Register(string code, string title, int statusCode, string? description = null)
    {
        var descriptor = new ProblemTypeDescriptor(code, title, statusCode, description);
        _registry.TryAdd(code, descriptor);
        return this;
    }

    public ProblemTypeDescriptor? Get(string code) =>
        _registry.TryGetValue(code, out var descriptor) ? descriptor : null;

    public IEnumerable<ProblemTypeDescriptor> GetAll() => _registry.Values;

    private void RegisterDefaults()
    {
        Register("validation-error", "One or more validation errors occurred.", 400,
            "The request contains validation errors. Check the 'errors' extension for field-specific details.");

        Register("not-found", "The requested resource was not found.", 404,
            "The resource identified by the request URI does not exist.");

        Register("unauthorized", "Authentication is required.", 401,
            "The request requires valid authentication credentials.");

        Register("forbidden", "Access to the resource is forbidden.", 403,
            "The authenticated user does not have permission to access this resource.");

        Register("conflict", "The request conflicts with the current state.", 409,
            "The request could not be completed due to a conflict with the current resource state.");

        Register("internal-error", "An internal server error occurred.", 500,
            "An unexpected error occurred while processing the request.");
    }
}