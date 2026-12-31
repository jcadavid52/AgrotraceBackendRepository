using System.Text.Json.Serialization;
using AgroTrace.Api.HealthChecks;
using AgroTrace.Api.Middleware;
using AgroTrace.Api.Services;
using AgroTrace.Api.Startup;
using AgroTrace.Api.Workers;
using AgroTrace.Api.Consumers;
using AgroTrace.Application.Ports.Out;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

namespace AgroTrace.Api.Extensions;

public static class ApiExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
        services.AddOpenApi();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, EntraIdCurrentUser>();
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<ICorrelationIdAccessor, CorrelationIdAccessor>();
        services.AddScoped<CorrelationIdMiddleware>();
        services.AddScoped<RequestLoggingMiddleware>();

        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

        var jwt = configuration.GetSection("Jwt");
        var signingKey = jwt["Key"] ?? "dev-only-key-change-this-in-production-1234567890";

        var entraIdOptions = configuration.GetSection(EntraIdOptions.SectionName).Get<EntraIdOptions>() ?? new EntraIdOptions();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = $"{entraIdOptions.Instance}{entraIdOptions.TenantId}/v2.0";
                options.Audience = entraIdOptions.Audience;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = $"https://sts.windows.net/{entraIdOptions.TenantId}/",
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                };
            });

        services.AddAuthorization();

        services.Configure<MqttOptions>(configuration.GetSection(MqttOptions.SectionName));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddFixedWindowLimiter("default", limiter =>
            {
                limiter.PermitLimit = 100;
                limiter.Window = TimeSpan.FromMinutes(1);
                limiter.QueueLimit = 0;
            });
        });

        services.AddHostedService<DatabaseInitializerHostedService>();
        services.AddHostedService<OutboxDispatcherWorker>();
        services.AddHostedService<MqttTemperatureConsumer>();

        services
            .AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: new[] { "live" })
            .AddCheck<DatabaseHealthCheck>("database", tags: new[] { "ready" });

        return services;
    }
}
