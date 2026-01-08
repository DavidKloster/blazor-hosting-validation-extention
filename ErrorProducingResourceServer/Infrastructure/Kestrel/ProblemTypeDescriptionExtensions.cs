namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

/// <summary>
/// Provides extension methods for configuring and exposing problem type description services and endpoints in an
/// ASP.NET Core application.
/// </summary>
/// <remarks>These extension methods enable registration of problem type description services with the dependency
/// injection container and mapping of endpoints for retrieving problem type metadata. Use these methods during
/// application startup to make problem type descriptions available to other components and to expose standardized
/// endpoints for clients.</remarks>
public static class ProblemTypeDescriptionExtensions
{
    /// <summary>
    /// Registers services required for problem type description support with the application's dependency injection
    /// container.
    /// </summary>
    /// <remarks>Call this method during application startup to enable problem type description services. This allows
    /// other components to resolve and use <see cref="ProblemTypeDescriptionService"/> via dependency injection.</remarks>
    /// <param name="builder">The <see cref="WebApplicationBuilder"/> instance to configure.</param>
    /// <returns>The same <see cref="WebApplicationBuilder"/> instance so that additional configuration calls can be chained.</returns>
    public static WebApplicationBuilder AddProblemTypeDescriptions(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<ProblemTypeDescriptionService>();
        return builder;
    }
    /// <summary>
    /// Adds endpoints to the specified <see cref="WebApplication"/> for retrieving problem type descriptions by code or
    /// listing all available problem types.
    /// </summary>
    /// <remarks>This method registers two GET endpoints: '/problems/{code}' for retrieving a specific problem type
    /// description by its code, and '/problems' for listing all registered problem types. These endpoints are typically
    /// used to provide clients with metadata about problem types, such as those used in RFC 7807 problem details
    /// responses.</remarks>
    /// <param name="app">The <see cref="WebApplication"/> instance to which the problem type description endpoints will be mapped.</param>
    /// <returns>The <see cref="WebApplication"/> instance with the problem type description endpoints configured.</returns>
    public static WebApplication MapProblemTypeDescriptions(this WebApplication app)
    {
        app.MapGet("/problems/{code}", (string code, ProblemTypeDescriptionService service, HttpContext context) =>
        {
            var descriptor = service.GetByStatusCode(code);

            if (descriptor is null)
            {
                return Results.NotFound(new
                {
                    type = $"{context.Request.Scheme}://{context.Request.Host}/problems/not-found",
                    title = "Problem type not found",
                    status = StatusCodes.Status404NotFound,
                    detail = $"The problem type '{code}' is not registered.",
                    instance = context.Request.Path.Value
                });
            }

            return Results.Ok(new
            {
                type = descriptor.ToTypeUri(context.Request),
                title = descriptor.Title,
                status = descriptor.StatusCode,
                detail = descriptor.Reference
            });
        })
        .WithName("GetProblemType");

        app.MapGet("/problems", (ProblemTypeDescriptionService service, HttpContext context) =>
        {
            var descriptors = service.GetAll()
                .Select(d => new
                {
                    type = d.ToTypeUri(context.Request),
                    title = d.Title,
                    status = d.StatusCode,
                    detail = d.Reference
                });

            return Results.Ok(descriptors);
        })
        .WithName("GetAllProblemTypes");

        return app;
    }
}