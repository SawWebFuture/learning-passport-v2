using AspNetCoreRateLimit;
using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Azure.Cosmos;
using Microsoft.OpenApi.Models;
using migrationApi.Authorization;
using shared;
using shared.Models;
using shared.Services;
using System.Configuration;
using System.Net;

namespace migrationApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var environment = builder.Environment.EnvironmentName;
            builder.Configuration.AddJsonFile($"appsettings.{environment}.json", optional: true).AddEnvironmentVariables();

            // Add services to the container.
            var configuration = builder.Configuration.Get<MigrationConfiguration>() ?? new MigrationConfiguration();
            builder.Services.AddSingleton<IMigrationConfiguration>(configuration);
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddCors(p => p.AddPolicy("corsapp", builder =>
            {
                builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
            }));

            builder.Services.AddHealthChecks();

            builder.Services.AddSingleton(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
                var serviceBusNamespace = $"{configuration.SERVICEBUS_NAMESPACE}.servicebus.windows.net";

                return new ServiceBusClient(serviceBusNamespace, new DefaultAzureCredential(), new ServiceBusClientOptions
                {
                    TransportType = ServiceBusTransportType.AmqpWebSockets
                });
            });

            builder.Services.AddSingleton(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
                string? cosmosDbEndpoint = configuration.COSMOS_DB_ENDPOINT;
                string? cosmosDbConnectionString = configuration.COSMOS_DB_CONNECTION_STRING;

                var options = new CosmosClientOptions
                {
                    SerializerOptions = new CosmosSerializationOptions
                    {
                        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase,
                    }
                };

                if (!string.IsNullOrEmpty(cosmosDbEndpoint))
                {
                    return new CosmosClient(cosmosDbEndpoint, new DefaultAzureCredential(), options);
                }
                else if (!string.IsNullOrEmpty(cosmosDbConnectionString))
                {
                    return new CosmosClient(cosmosDbConnectionString, options);
                }
                else
                {
                    throw new Exception("Missing Cosmos DB connection variables. At least one of 'COSMOS_DB_ENDPOINT' or 'COSMOS_DB_CONNECTION_STRING' must be declared.");
                }
            });

            builder.Services.AddSingleton<ISqlService, SqlService>();
            builder.Services.AddSingleton<IServiceBusService, ServiceBusService>();
            builder.Services.AddSingleton<ICosmosService>(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
                string? cosmosDbContainer = configuration.COSMOS_DB_CONTAINER;
                var cosmosClient = serviceProvider.GetRequiredService<CosmosClient>();
                var logger = serviceProvider.GetRequiredService<ILogger<CosmosService>>();

                if (!string.IsNullOrEmpty(cosmosDbContainer))
                {
                    return new CosmosService(cosmosClient, logger, cosmosDbContainer);
                }
                else
                {
                    throw new Exception("Missing Cosmos DB connection variables. 'COSMOS_DB_CONTAINER' must be declared.");
                }
            });
            builder.Services.AddSingleton<IBatchService, BatchService>();
            builder.Services.AddSingleton<IMonitoringService, MonitoringService>();
            builder.Services.AddSingleton<StorageService>();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("ApiKeyPolicy", policy =>
                {
                    policy.AddAuthenticationSchemes(new[] { JwtBearerDefaults.AuthenticationScheme });
                    policy.Requirements.Add(new ApiKeyRequirement());
                });
            });

            builder.Services.AddScoped<IAuthorizationHandler, ApiKeyHandler>();

            builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "AMS Migration API", Version = "v1" });

                var xmlFilePath = Path.Combine(AppContext.BaseDirectory, "migrationApi.xml");
                c.IncludeXmlComments(xmlFilePath);

                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Name = "X-API-KEY",
                    Type = SecuritySchemeType.ApiKey,
                    Description = "API Key Authentication"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" }
                        },
                        new List<string>()
                    },
                });
            });
            builder.Services.AddSwaggerGenNewtonsoftSupport();

            // Add rate limiting
            AddRateLimiting(builder.Services, builder.Configuration);

            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                var azureAdConfig = builder.Configuration.GetSection("AzureAd");
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "AMS Migration API");
                c.OAuthClientId(azureAdConfig["ClientId"]);
            });

            // Rate limiting
            app.UseClientRateLimiting();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors("corsapp");

            app.MapControllers();

            app.UseHealthChecks("/health");

            app.Run();
        }

        private static void AddRateLimiting(IServiceCollection services, IConfigurationRoot configurationManager)
        {
            services.AddMemoryCache();
            services.AddSingleton<IClientPolicyStore, MemoryCacheClientPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();

            services.Configure<ClientRateLimitOptions>(options =>
            {
                options.QuotaExceededResponse = new QuotaExceededResponse()
                {
                    Content = string.Concat("{{ \"message\": \"", Constants.RateLimiting.ThresholdExceededMessage, "\", \"details\": \"", Constants.RateLimiting.ThresholdExceededDetails, "\" }}"),
                    StatusCode = (int)HttpStatusCode.TooManyRequests,
                    ContentType = Constants.RateLimiting.ApplicationJson
                };
            });

            services.Configure<ClientRateLimitOptions>(configurationManager.GetSection("ClientRateLimiting"));

            services.AddSingleton<IRateLimitConfiguration, ClientRateLimitConfiguration>();
        }

    }
}
