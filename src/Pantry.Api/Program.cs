var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(new ServiceInfo("Pantry API", "v1", "running")))
    .WithName("GetServiceInfo")
    .WithTags("Meta");

app.MapHealthChecks("/health").WithTags("Meta");

app.MapGet("/api/v1/ping", () => Results.Ok(new { message = "pong" }))
    .WithName("Ping")
    .WithTags("Meta");

app.Run();

public sealed record ServiceInfo(string Name, string Version, string Status);

/// <summary>
/// Marker for integration tests (WebApplicationFactory&lt;Program&gt;).
/// </summary>
public partial class Program;
