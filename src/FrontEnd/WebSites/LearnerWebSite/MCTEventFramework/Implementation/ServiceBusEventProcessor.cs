// <copyright file="ServiceBusEventProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

// Keeping this outside of Microsoft namespace https://github.com/Azure/azure-sdk-for-net/issues/10630
using Azure.Messaging.ServiceBus;

namespace Microsoft.Learning.Mlx.MCTEventFramework.Implementation
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Service Bus EventProcessor class.
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.MCTEventFramework.Interface.IEventProcessor" />
    public class ServiceBusEventProcessor : IEventProcessor
    {
        /// <summary>
        /// The default topic name.
        /// </summary>
        private const string DefaultTopicName = "MCTEvents";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ServiceBusEventProcessor> logger;

        /// <summary>
        /// The service bus client
        /// </summary>
        private readonly ServiceBusClient serviceBusClient;

        /// <summary>
        /// Using single ServiceBusSender for each topic.
        /// </summary>
        private readonly ConcurrentDictionary<string, ServiceBusSender> serviceBusSender;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceBusEventProcessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="serviceBusClient">The service bus client.</param>
        public ServiceBusEventProcessor(ILogger<ServiceBusEventProcessor> logger, ServiceBusClient serviceBusClient)
        {
            this.logger = logger;
            this.serviceBusClient = serviceBusClient;
            this.serviceBusSender = new ConcurrentDictionary<string, ServiceBusSender>();
        }

        /// <summary>
        /// Sends the event message.
        /// </summary>
        /// <param name="eventMessage">The event message.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
         /// <param name="topicName">Name of the topic.</param>
        public void SendEventMessage(EventMessage eventMessage, bool isEnabled, string topicName = DefaultTopicName)
        {
            this.SendMessage(new BinaryData(eventMessage.ToString()), eventMessage.LogEvent(), isEnabled, topicName);
        }

        /// <summary>
        /// Sends the message.
        /// </summary>
        /// <param name="messageTosend">The message tosend.</param>
        /// <param name="logEvent">Log the event in App Insight</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        public void SendMessage(BinaryData messageTosend, string logEvent, bool isEnabled, string topicName = DefaultTopicName)
        {
            _ = Task.Run(async () =>
            {
                await this.SendMessageAsync(messageTosend, logEvent, isEnabled, topicName);
            });
        }

        /// <summary>
        /// Sends the message asynchronous.
        /// </summary>
        /// <param name="inputmessage">The inputmessage.</param>
        /// <param name="logEvent">Log the event in App Insight</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public async Task SendMessageAsync(BinaryData inputmessage, string logEvent, bool isEnabled, string topicName = DefaultTopicName)
        {
            try
            {
                if (isEnabled)
                {
                    // create a sender for the topic
                    ServiceBusSender sender = GetSender(topicName);
                    await sender.SendMessageAsync(new ServiceBusMessage(inputmessage));
                    AppInsightsTelemetryHelper.TrackEvents(logEvent);
                }
            }
            catch (Exception ex)
            {
                // Logging the error, and continuing. Retry is already provided by the client.
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.Events));
            }
        }

        /// <summary>
        /// Sends the message batch to topic.
        /// </summary>
        /// <param name="batchMessages">The batch messages.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        public void SendMessageBatchToTopic(List<string> batchMessages, bool isEnabled, string topicName = DefaultTopicName)
        {
            _ = Task.Run(async () =>
            {
                await this.SendMessageBatchToTopicAsync(batchMessages, isEnabled, topicName);
            });
        }

        /// <summary>
        /// Sends the message batch to topic asynchronous.
        /// </summary>
        /// <param name="batchMessages">The batch messages.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="Exception">Message {messageCount - messages.Count} is too large and cannot be sent.</exception>
        public async Task SendMessageBatchToTopicAsync(List<string> batchMessages, bool isEnabled, string topicName = DefaultTopicName)
        {
            try
            {
                if (isEnabled && batchMessages.Count > 0)
                {
                    // create a sender for the topic
                    ServiceBusSender sender = GetSender(topicName);

                    // get the messages to be sent to the Service Bus topic
                    Queue<ServiceBusMessage> messages = this.CreateMessages(batchMessages);

                    // total number of messages to be sent to the Service Bus topic
                    int messageCount = messages.Count;

                    // start a new batch
                    using ServiceBusMessageBatch messageBatch = await sender.CreateMessageBatchAsync();

                    // while all messages are not sent to the Service Bus topic
                    while (messages.Count > 0)
                    {
                        // add as many messages as possible to the current batch
                        if (messageBatch.TryAddMessage(messages.Peek()))
                        {
                            // dequeue the message from the .NET queue once the message is added to the batch
                            messages.Dequeue();
                        }
                        else
                        {
                            // if the first message can't fit, then it is too large for the batch
                            Exception ex = new Exception($"Message {messageCount - messages.Count} is too large and cannot be sent.");
                            logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.Events));

                            // remove the message, and continue with other messages
                            messages.Dequeue();
                        }

                        // now, send the batch
                        await sender.SendMessagesAsync(messageBatch);

                        // if there are any remaining messages in the .NET queue, the while loop repeats
                    }
                }
            }
            catch (Exception ex)
            {
                // Logging the error, and continuing. Retry is already provided by the client.
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.Events));
            }
        }

        /// <summary>
        /// Creates the messages.
        /// </summary>
        /// <param name="batchMessages">The batch messages.</param>
        /// <returns>Message in queue.</returns>
        private Queue<ServiceBusMessage> CreateMessages(List<string> batchMessages)
        {
            // create a queue containing the messages and return it to the caller
            Queue<ServiceBusMessage> messages = new Queue<ServiceBusMessage>();
            foreach (string message in batchMessages)
            {
                messages.Enqueue(new ServiceBusMessage(message));
            }

            return messages;
        }

        /// <summary>
        /// Create a single ServiceBusSender for each topic.
        /// </summary>
        /// <param name="topicName">Name of the topic.</param>
        /// <returns>serviceBusSender for the topic</returns>
        private ServiceBusSender GetSender(string topicName)
        {
            if (serviceBusSender.ContainsKey(topicName))
            {
                return serviceBusSender.GetValueOrDefault(topicName);
            }
            else
            {
                ServiceBusSender sender = serviceBusClient.CreateSender(topicName);
                serviceBusSender.TryAdd(topicName, sender);
                return sender;
            }   
        }
    }
}
