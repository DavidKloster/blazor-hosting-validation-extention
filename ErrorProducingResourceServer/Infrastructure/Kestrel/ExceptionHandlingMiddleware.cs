using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

public sealed class ExceptionHandlingMiddleware(ProblemDetailBuilder problemDetailBuilder) : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        => exception switch
        {
            FluentValidation.ValidationException fv => HandleFluentValidationExceptionAsync(httpContext, fv, cancellationToken),
            ValidationException da => HandleDataAnnotationsValidationExceptionAsync(httpContext, da, cancellationToken),
            _ => ValueTask.FromResult(false)
        };

    private async ValueTask<bool> HandleDataAnnotationsValidationExceptionAsync(
        HttpContext httpContext,
        ValidationException exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var problem = problemDetailBuilder.BuildDataAnnotationsValidationException(exception);

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken: cancellationToken);

        return true;
    }

    private async ValueTask<bool> HandleFluentValidationExceptionAsync(
        HttpContext httpContext,
        FluentValidation.ValidationException exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var problem = problemDetailBuilder.BuildFluentValidationException(exception);

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken: cancellationToken);

        return true;
    }
}