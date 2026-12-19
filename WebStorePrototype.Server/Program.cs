using Keycloak.AuthServices.Authorization;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Redis.OM;
using Serilog;
using Serilog.Events;
using StackExchange.Redis;
using System.Text.Json;
using WebStorePrototype.Server.Extensions;
using WebStorePrototype.Server.Features.Behaviors;
using WebStorePrototype.Server.Models.Mapping;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Verbose()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, services, configuration) => configuration
    .MinimumLevel.Verbose()
    .WriteTo.Console());

try
{
    Log.Information("Starting web server");

    builder.Services.AddLogging();
    builder.Logging.AddSeq();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddAutoMapper(cfg => {

        cfg.AddProfile<CartProductProfile>();
        cfg.AddProfile<ComparedProductProfile>();
        cfg.AddProfile<FavoriteProductProfile>();
        cfg.AddProfile<ProductProfile>();
        cfg.AddProfile<ViewedProductProfile>();
        cfg.AddProfile<OrderProfile>();
        cfg.AddProfile<ReviewProfile>();
        cfg.AddProfile<StockProfile>();
    });

    builder.Services.AddSignalR();
    builder.Services.AddValidationBehavior();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.ParameterLocation.Header,
            Description = "Keycloak access token."
        });
        options.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document, null)] = new List<String>()
        });
    });
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddMemoryCache();
    builder.Services.AddHybridCache( options =>
    {
        options.MaximumPayloadBytes = 1024 * 1024 * 3; // 3 MB
        options.DefaultEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(5),
        };
    });
    var redisEndpoint = builder.Configuration["Redis:Endpoint"];
    if (!String.IsNullOrWhiteSpace(redisEndpoint))
    {
        builder.Services.AddStackExchangeRedisCache(x => x.ConfigurationOptions = new ConfigurationOptions()
        {
            EndPoints = { redisEndpoint },
            Password = builder.Configuration["Redis:Password"]
        });
    }
    else
    {
        // Local development without Redis configuration still starts; verification codes
        // that need Redis fail only when the feature is actually used.
        builder.Services.AddDistributedMemoryCache();
    }
    builder.Services.Configure<RabbitMQSettings>(builder.Configuration.GetSection("RabbitMQ"));
    builder.Services.Configure<CookieOptions>(options =>
    {
        options.Expires = DateTimeOffset.UtcNow.AddDays(30);
        options.SameSite = SameSiteMode.Lax;
        options.HttpOnly = false;
        options.Secure = true;
    });
    builder.Services.AddServiceHandlers();
    builder.Services.AddKeycloakService();
    builder.Services.AddKeycloakAPIServices(builder.Configuration);
    builder.Services.AddGeocodingAPIServices(builder.Configuration);
    builder.Services.AddRedisService(builder.Configuration);   
    builder.Services.AddVerificationServices(builder.Configuration, builder.Environment);
    builder.Services.AddPhoneRateLimiting();
    builder.Services.AddCRMServices(builder.Configuration);
    builder.Services.AddLiqPayApiServices(builder.Configuration);
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
    builder.Services.AddCors(opts => {
        opts.AddPolicy("AngularClient", policy =>
        {
            policy.WithOrigins(builder.Configuration["AngularClient:BaseUrl"]!)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    var rabbitMqSettings = builder.Configuration.GetSection("RabbitMQ").Get<RabbitMQSettings>()!;

    builder.Services.AddMassTransit(config =>
    {
        config.AddConsumers(typeof(Program).Assembly);

        // Bounded retries for email only. SMS delivery is not idempotent and is never retried.
        config.AddConfigureEndpointsCallback((context, name, cfg) =>
        {
            if (name.Contains("email", StringComparison.OrdinalIgnoreCase))
            {
                cfg.UseMessageRetry(retry => retry.Exponential(
                    retryLimit: 3,
                    minInterval: TimeSpan.FromSeconds(1),
                    maxInterval: TimeSpan.FromSeconds(10),
                    intervalDelta: TimeSpan.FromSeconds(2)));
            }
        });

        config.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(rabbitMqSettings.Host, rabbitMqSettings.Port, rabbitMqSettings.VirtualHost, h =>
            {
                h.Username(rabbitMqSettings.UserName);
                h.Password(rabbitMqSettings.Password);
                h.ConnectionName(rabbitMqSettings.Host);
            });
            cfg.ConfigureEndpoints(context);
        });
    });


    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminOnly", policy => policy.RequireRealmRoles("admin"));
    });
    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
    builder.Services.AddSignalR();
    builder.Services.AddScoped<IOwnerContext, OwnerContext>();

    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddExternalWebStoreDBLocalContext(builder.Configuration);  // for local development db
        builder.Services.AddExternalWebStoreDbDockerContext(builder.Configuration); // for docker development db

    }
    if (builder.Environment.IsProduction())
    {
        builder.Services.AddWebStoreDBLocalContext(builder.Configuration); // for production local db
        builder.Services.AddWebStoreDbDockerContext(builder.Configuration); // for docker db production
    }

    var app = builder.Build();

    app.UseDefaultFiles();
    app.MapStaticAssets();
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
        options.GetLevel = (httpContext, elapsed, ex) =>
           httpContext.Request.Path.StartsWithSegments("/health") ? LogEventLevel.Verbose : LogEventLevel.Information;
        
    });    

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseExceptionHandler("/error");
    }

    app.UseRouting();
    app.UseCors("AngularClient");
    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseRateLimiter();
    app.UseAuthorization();

    app.MapControllers();

    app.MapFallbackToFile("/index.html");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}