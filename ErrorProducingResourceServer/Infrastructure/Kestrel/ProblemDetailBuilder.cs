using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;

namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

/// <summary>
/// Provides methods for building standardized problem details responses for validation exceptions in HTTP APIs.
/// </summary>
/// <remarks>This class is intended to facilitate consistent error responses for validation failures, following
/// the RFC 7807 problem details specification. It supports both FluentValidation and DataAnnotations validation
/// exceptions, and includes detailed error information in the response extensions. Instances of this class are
/// typically used within middleware or controllers to generate error responses for client requests.</remarks>
/// <param name="httpContextAccessor">The accessor used to obtain the current HTTP context for generating problem details.</param>
/// <param name="registry">The registry containing problem type descriptors used to populate problem details metadata.</param>
public class ProblemDetailBuilder(IHttpContextAccessor httpContextAccessor, ProblemTypeRegistry registry)
{
    private const string ValidationErrorCode = "validation-error";
    HttpContext httpContext => httpContextAccessor.HttpContext!;
    public ProblemDetails BuildFluentValidationException(FluentValidation.ValidationException exception)
    {
        var descriptor = registry.Get(ValidationErrorCode)!;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Type = descriptor.ToTypeUri(httpContext.Request),
            Title = descriptor.Title,
            Status = descriptor.StatusCode,
            Detail = "See the errors property for details.",
            Instance = httpContext.Request.Path,
        };

        problemDetails.Extensions["errors"] = exception.Errors
            .GroupBy(e => e.PropertyName.ToJsonPointer())
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );


        return problemDetails;
    }

    public ProblemDetails BuildDataAnnotationsValidationException(System.ComponentModel.DataAnnotations.ValidationException exception)
    {
        var descriptor = registry.Get(ValidationErrorCode)!;

        var problemDetails = new ProblemDetails
        {
            Type = descriptor.ToTypeUri(httpContext.Request),
            Title = descriptor.Title,
            Status = descriptor.StatusCode,
            Detail = "See the errors property for details.",
            Instance = httpContext.Request.Path,
        };

        if (exception.ValidationResult != null)
        {
            var errors = new Dictionary<string, string[]>();
            foreach (var memberName in exception.ValidationResult.MemberNames)
            {
                errors[memberName.ToJsonPointer()] = new[] { exception.ValidationResult.ErrorMessage ?? "Validation error" };
            }
            problemDetails.Extensions["errors"] = errors;
        }

        return problemDetails;
    }

}
