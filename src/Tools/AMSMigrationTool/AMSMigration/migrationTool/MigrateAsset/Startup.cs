using Azure.Identity;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using shared.Models;
using shared.Services;

namespace MigrateAsset
{
    internal class Startup
    {
        IConfiguration Configuration { get; }

        public Startup()
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("local.appsettings.json", optional: true)
                .AddEnvironmentVariables();

            Configuration = builder.Build();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            var configuration = Configuration.Get<MigrationConfiguration>() ?? new MigrationConfiguration();
            services.AddSingleton<IMigrationConfiguration>(configuration);

            services.AddLogging(builder =>
            {
                builder
                    .AddFilter("Microsoft", LogLevel.Warning)
                    .AddFilter("System", LogLevel.Warning)
                    .AddFilter("MigrateAsset", LogLevel.Debug)
                    .AddConsole()
                    .AddApplicationInsights();
            });

            services.AddApplicationInsightsTelemetryWorkerService();

            services.AddSingleton(serviceProvider =>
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

            services.AddSingleton(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
                string? serviceBusFqdn = $"{configuration.SERVICEBUS_NAMESPACE}.servicebus.windows.net";

                return new ServiceBusClient(serviceBusFqdn, new DefaultAzureCredential(), new ServiceBusClientOptions()
                {
                    TransportType = ServiceBusTransportType.AmqpWebSockets
                });
            });

            services.AddTransient(serviceProvider =>
            {
                var configuration = serviceProvider.GetRequiredService<IMigrationConfiguration>();
                var servicebus = serviceProvider.GetRequiredService<ServiceBusClient>();

                return servicebus.CreateReceiver(configuration.SERVICEBUS_QUEUE, new ServiceBusReceiverOptions()
                {
                    ReceiveMode = ServiceBusReceiveMode.ReceiveAndDelete
                });
            });

            services.AddSingleton<ISqlService, SqlService>();
            services.AddSingleton<IServiceBusService, ServiceBusService>();
            services.AddSingleton<IBatchService, BatchService>();
            services.AddSingleton<ICosmosService>(serviceProvider =>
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
        }
    }
}
