using Ocelot.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;

var builder = WebApplication.CreateBuilder(args);

// Cargar configuración de Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration).AddPolly(); // QoSOptions (timeout + circuit breaker) per route
builder.Services.AddHealthChecks();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("Retry-After"));
});

var app = builder.Build();

app.UseCors("AllowAll");

// Probes answer before Ocelot (it is a terminal middleware). The gateway has no DB/broker, so live == ready.
app.UseHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.UseHealthChecks("/health/ready", new HealthCheckOptions { Predicate = _ => false });

await app.UseOcelot();

Console.WriteLine("🚪 API Gateway running on port 8080");

app.Run();