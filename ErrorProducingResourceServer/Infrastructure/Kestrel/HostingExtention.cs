using Microsoft.AspNetCore.Diagnostics;

namespace ErrorProducingResourceServer.Infrastructure.Kestrel;

public static class HostingExtention
{
    /// <summary>
    /// Adds validation and exception handling middleware services to the application's dependency injection container.
    /// </summary>
    /// <remarks>This method registers services required for centralized exception handling and problem detail
    /// responses. Call this method during application startup to enable validation middleware support.</remarks>
    /// <param name="builder">The <see cref="WebApplicationBuilder"/> instance to configure. Cannot be null.</param>
    /// <returns>The same <see cref="WebApplicationBuilder"/> instance so that additional configuration calls can be chained.</returns>
    public static WebApplicationBuilder AddValidationMiddleware(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IExceptionHandler, ExceptionHandlingMiddleware>();
        builder.Services.AddSingleton<ProblemDetailBuilder>();
        return builder;
    }

    /// <summary>
    /// Adds problem details support and exception handling middleware to the specified web application builder.
    /// </summary>
    /// <remarks>This method registers services required for standardized problem details responses and
    /// exception handling in the application. It should be called during application startup before building the
    /// application.</remarks>
    /// <param name="builder">The web application builder to configure with problem details and exception handling services.</param>
    /// <param name="configure">An optional delegate to configure the problem type registry. If null, the default registry configuration is
    /// used.</param>
    /// <returns>The same <see cref="WebApplicationBuilder"/> instance so that additional configuration calls can be chained.</returns>
    public static WebApplicationBuilder AddProblemDetails(
    this WebApplicationBuilder builder,
    Action<ProblemTypeRegistry>? configure = null)
    {
        // Create and configure registry
        var registry = new ProblemTypeRegistry();
        configure?.Invoke(registry);

        // Register as singleton
        builder.Services.AddSingleton(registry);

        // Register middleware components
        builder.Services.AddExceptionHandler<ExceptionHandlingMiddleware>();
        builder.Services.AddScoped<ProblemDetailBuilder>();

        return builder;
    }

}
