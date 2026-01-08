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
