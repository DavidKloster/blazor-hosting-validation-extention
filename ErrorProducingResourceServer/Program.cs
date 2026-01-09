using ErrorProducingResourceServer.Infrastructure.Kestrel;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<ExceptionHandlingMiddleware>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddProblemDetails();

// Add CORS policy for Blazor WASM
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorWasm", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5000",
                "http://localhost:5079",
                "http://wamsmsm",
                "http://wamsmsm:80"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Register problem details with custom error types
builder.AddProblemDetails(registry =>
{
    registry
        .Register("duplicate-email", "Email address already exists.", 409,
            "The provided email address is already registered in the system.")
        .Register("insufficient-funds", "Insufficient account balance.", 400,
            "The account does not have sufficient funds to complete this transaction.")
        .Register("rate-limit-exceeded", "Rate limit exceeded.", 429,
            "Too many requests. Please try again later.");
});

builder.AddProblemTypeDescriptions();

builder.AddValidationMiddleware();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();

// Enable CORS before HTTPS redirection to handle preflight requests
app.UseCors("AllowBlazorWasm");

// Only use HTTPS redirection in production or when explicitly configured
if (!app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("UseHttpsRedirection"))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.MapProblemTypeDescriptions();

app.Run();
