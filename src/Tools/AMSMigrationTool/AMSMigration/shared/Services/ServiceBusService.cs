using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using shared.Models;

namespace shared.Services
{
    public class ServiceBusService : IServiceBusService
    {
        private ServiceBusClient _serviceBusClient;
        private IMigrationConfiguration _configuration;
        private ILogger _logger;

        public ServiceBusService(ServiceBusClient serviceBusClient, IMigrationConfiguration configuration, ILogger<ServiceBusService> logger)
        {
            _serviceBusClient = serviceBusClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task QueueMessage(string message)
        {
            var sender = _serviceBusClient.CreateSender(_configuration.SERVICEBUS_QUEUE);

            // create a batch 
            using ServiceBusMessageBatch messageBatch = await sender.CreateMessageBatchAsync();

            if (!messageBatch.TryAddMessage(new ServiceBusMessage(message)))
            {
                // if it is too large for the batch
                throw new Exception($"The message is too large to fit in the batch.");
            }

            try
            {
                // Use the producer client to send the batch of messages to the Service Bus queue
                await sender.SendMessagesAsync(messageBatch);
                _logger.LogInformation($"A batch of messages has been published to the queue.");
            }
            finally
            {
                // Calling DisposeAsync on client types is required to ensure that network
                // resources and other unmanaged objects are properly cleaned up.
                await sender.DisposeAsync();
            }
        }
    }
}