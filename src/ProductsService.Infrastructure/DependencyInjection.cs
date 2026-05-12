using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;
using ProductsService.Infrastructure.Caching;
using ProductsService.Infrastructure.DomainEvents;
using ProductsService.Infrastructure.Health;
using ProductsService.Infrastructure.Messaging;
using ProductsService.Infrastructure.Messaging.Handlers;
using ProductsService.Infrastructure.Persistence;
using ProductsService.Infrastructure.Settings;
using RabbitMQ.Client;
using StackExchange.Redis;
using System.Text;

namespace ProductsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMQ"));
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        var jwt = configuration.GetSection("Jwt").Get<JwtSettings>()
            ?? throw new InvalidOperationException("Jwt configuration section is missing.");

        // Redis
        var redisConnection = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Redis connection string is missing.");
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnection));
        services.AddScoped<ITagCacheService, RedisTagCacheService>();

        // Domain events
        services.AddScoped<IDomainEventPublisher, ProductDomainEventPublisher>();
        services.AddScoped<TagCacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<TagCreatedEvent>>(sp => sp.GetRequiredService<TagCacheInvalidationHandler>());
        services.AddScoped<IDomainEventHandler<TagUpdatedEvent>>(sp => sp.GetRequiredService<TagCacheInvalidationHandler>());
        services.AddScoped<IDomainEventHandler<TagDeletedEvent>>(sp => sp.GetRequiredService<TagCacheInvalidationHandler>());

        // Database
        services.AddDbContext<ProductsDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddSingleton<IConnectionFactory>(sp =>
        {
            var s = sp.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
            return new ConnectionFactory
            {
                HostName = s.Host,
                Port = s.Port,
                UserName = s.Username,
                Password = s.Password,
                RequestedConnectionTimeout = TimeSpan.FromSeconds(3)
            };
        });

        services.AddHealthChecks()
            .AddDbContextCheck<ProductsDbContext>()
            .AddCheck<RedisHealthCheck>("redis")
            .AddCheck<RabbitMqHealthCheck>("rabbitmq");

        // Repository
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ITagRepository, TagRepository>();

        // Message handlers
        services.AddKeyedScoped(typeof(IMessageHandler), StockDepletedHandler.RoutingKey, typeof(StockDepletedHandler));
        services.AddKeyedScoped(typeof(IMessageHandler), StockReplenishedHandler.RoutingKey, typeof(StockReplenishedHandler));

        // Background consumer
        services.AddHostedService<RabbitMqConsumer>();

        // JWT authentication
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    ValidateLifetime = true
                };
            });

        services.AddAuthorization(opts =>
            opts.AddPolicy("Admin", p => p.RequireRole("Admin")));

        return services;
    }
}
