using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using ProductsService.API.Extensions;
using ProductsService.Application;
using ProductsService.Infrastructure;
using ProductsService.Infrastructure.Persistence;
using Prometheus;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

await DbSeeder.SeedAsync(app.Services);

app.UseAuthentication();
app.UseAuthorization();
app.UseHttpMetrics();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.MapMetrics();
app.MapScalarApiReference();
app.MapOpenApi();
app.MapEndpoints();

await app.RunAsync();
