namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

/// <summary>
/// Describes the metadata for a specific problem type, including its recommended HTTP status code, title, and an
/// optional reference URI.
/// </summary>
/// <remarks>This record is typically used to describe problem details in HTTP APIs, following the RFC 7807
/// standard for problem details. It can be used to standardize error responses and provide clients with consistent
/// error information.</remarks>
/// <param name="RecommendedStatusCode">The recommended HTTP status code for the problem type, represented as a string (for example, "404").</param>
/// <param name="Title">A short, human-readable summary of the problem type.</param>
/// <param name="StatusCode">The HTTP status code associated with the problem type.</param>
/// <param name="Reference">An optional URI that provides additional documentation or reference information about the problem type. May be null
/// if no reference is available.</param>
public sealed record ProblemTypeDescriptor(
    string RecommendedStatusCode,
    string Title,
    int StatusCode,
    string? Reference = null)
{
    public string ToTypeUri(HttpRequest request) =>
        $"{request.Scheme}://{request.Host}/problems/{RecommendedStatusCode}";
}