
using Asp.Versioning;
using DonationHub.Api.Authorization;
using DonationHub.Api.ExceptionHandling;
using DonationHub.Api.Options;
using DonationHub.Application.Common;
using DonationHub.Application.DependencyInjection;
using DonationHub.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace DonationHub.Api.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Controllers
        services.AddControllers();

        // Infrastructure & Application
        services.AddInfrastructureServices(configuration);
        services.AddApplicationServices(configuration);

        // API Versioning + OpenAPI
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = false;
                options.ReportApiVersions = true;

                options.ApiVersionReader =
                    new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();

        // Rate Limit Options
        services
            .AddOptions<RateLimitOptions>()
            .Bind(configuration.GetSection(RateLimitOptions.SectionName))
            .Validate(
                options =>
                    options.Global.PermitLimit > 0 &&
                    options.Global.WindowMinutes > 0 &&
                    options.Auth.PermitLimit > 0 &&
                    options.Auth.WindowMinutes > 0 &&
                    options.Donations.PermitLimit > 0 &&
                    options.Donations.WindowMinutes > 0,
                "Rate limit values must be positive.")
            .ValidateOnStart();

        var rateLimitSettings = configuration
            .GetSection(RateLimitOptions.SectionName)
            .Get<RateLimitOptions>() ?? new RateLimitOptions();

        // Rate Limiting
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                var response = context.HttpContext.Response;

                var retrySeconds =
                    rateLimitSettings.Global.WindowMinutes * 60;

                if (context.Lease.TryGetMetadata(
                    MetadataName.RetryAfter, out var retryAfter))
                {
                    retrySeconds = (int)Math.Ceiling(
                        retryAfter.TotalSeconds);
                }

                response.StatusCode =
                    StatusCodes.Status429TooManyRequests;

                response.ContentType = "application/problem+json";

                response.Headers.RetryAfter =
                    retrySeconds.ToString(
                        CultureInfo.InvariantCulture);

                var problemDetails = new ProblemDetails
                {
                    Type = "https://httpstatuses.com/429",
                    Title = "Too Many Requests",
                    Status = StatusCodes.Status429TooManyRequests,
                    Detail = "Rate limit exceeded. Try again later."
                };

                problemDetails.Extensions["code"] =
                    "Common.RateLimited";

                await response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);
            };

            // Global: 100 requests per minute per IP
            options.GlobalLimiter =
                PartitionedRateLimiter.Create<HttpContext, string>(
                    context =>
                    {
                        // Exclude Stripe Webhook
                        if (context.Request.Path.StartsWithSegments(
                            "/api/v1/webhooks/stripe"))
                        {
                            return RateLimitPartition.GetNoLimiter<string>(
                                "stripe-webhook");
                        }

                        var ip =
                            context.Connection.RemoteIpAddress?.ToString()
                            ?? "unknown";

                        return RateLimitPartition.GetFixedWindowLimiter(
                            ip,
                            _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit =
                                    rateLimitSettings.Global.PermitLimit,

                                Window = TimeSpan.FromMinutes(
                                    rateLimitSettings.Global.WindowMinutes),

                                AutoReplenishment = true,
                                QueueLimit = 0
                            });
                    });

            // Auth: 10 requests per minute per IP
            options.AddPolicy("auth", context =>
            {
                var ip =
                    context.Connection.RemoteIpAddress?.ToString()
                    ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(
                    ip,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit =
                            rateLimitSettings.Auth.PermitLimit,

                        Window = TimeSpan.FromMinutes(
                            rateLimitSettings.Auth.WindowMinutes),

                        AutoReplenishment = true,
                        QueueLimit = 0
                    });
            });

            // Donations: 20 requests per minute per authenticated user
            options.AddPolicy("donations", context =>
            {
                var userId =
                    context.User.FindFirst(
                        ClaimTypes.NameIdentifier)?.Value
                    ?? context.User.FindFirst("sub")?.Value
                    ?? "anonymous";

                return RateLimitPartition.GetFixedWindowLimiter(
                    userId,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit =
                            rateLimitSettings.Donations.PermitLimit,

                        Window = TimeSpan.FromMinutes(
                            rateLimitSettings.Donations.WindowMinutes),

                        AutoReplenishment = true,
                        QueueLimit = 0
                    });
            });
        });

        // CORS Options
        services
            .AddOptions<CorsOptions>()
            .Bind(configuration.GetSection(CorsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var corsOptions = configuration
            .GetSection(CorsOptions.SectionName)
            .Get<CorsOptions>()!;

        // CORS Policy
        services.AddCors(options =>
        {
            options.AddPolicy("DonationHubCors", policy =>
            {
                policy
                    .WithOrigins(corsOptions.AllowedOrigins)
                    .WithMethods(corsOptions.AllowedMethods)
                    .WithHeaders(corsOptions.AllowedHeaders);
            });
        });

        // Authorization
        services.AddAuthorization(options =>
        {
            options.AddPolicy("CampaignOwnership", policy =>
                policy.Requirements.Add(new CampaignOwnershipRequirement()));
        });

        services.AddScoped<
            IAuthorizationHandler,
            CampaignOwnershipHandler>();

        // Exception Handling
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        // Localization
        services.AddLocalization(options =>
        {
            options.ResourcesPath = "Resources";
        });

        var supportedCultures = new[]
        {
            new CultureInfo("en"),
            new CultureInfo("ar")
        };

        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture =
                new RequestCulture("en");

            options.SupportedCultures =
                supportedCultures;

            options.SupportedUICultures =
                supportedCultures;

            options.RequestCultureProviders =
                new IRequestCultureProvider[]
                {
                    new AcceptLanguageHeaderRequestCultureProvider()
                };
        });

        // Cache Options
        services.AddOptions<CacheOptions>()
            .BindConfiguration(CacheOptions.SectionName)
            .Validate(
                options =>
                    options.CategoriesExpirationMinutes > 0 &&
                    options.CampaignsExpirationMinutes > 0 &&
                    options.CampaignDetailsSlidingExpirationMinutes > 0 &&
                    options.CampaignDetailsAbsoluteExpirationMinutes > 0 &&
                    options.CampaignDetailsAbsoluteExpirationMinutes >=
                        options.CampaignDetailsSlidingExpirationMinutes &&
                    options.SuccessStoriesExpirationMinutes > 0,
                "Cache expiration values must be positive and absolute expiration must be greater than or equal to sliding expiration.")
            .ValidateOnStart();

        return services;
    }
}
