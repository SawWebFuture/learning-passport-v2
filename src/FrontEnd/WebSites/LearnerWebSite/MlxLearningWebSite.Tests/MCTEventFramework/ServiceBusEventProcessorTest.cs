// ***********************************************************************
// <copyright file="ServiceBusEventProcessorTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.MCTEventFramework
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Azure.Messaging.ServiceBus;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.MCTEventFramework.Implementation;
    using Moq;
    using Xunit;

    public class ServiceBusEventProcessorTest
    {
        private readonly ServiceBusEventProcessor serviceBusEventProcessor;
        private readonly Mock<ServiceBusClient> mockServiceBusClient;
        private readonly Mock<ServiceBusSender> mockServiceBusSender;

        public ServiceBusEventProcessorTest()
        {
            mockServiceBusClient = new Mock<ServiceBusClient>();
            mockServiceBusSender = new Mock<ServiceBusSender>();
            //// mockServiceBusMessageBatch = new Mock<ServiceBusMessageBatch>();
            serviceBusEventProcessor = new ServiceBusEventProcessor(new Mock<ILogger<ServiceBusEventProcessor>>().Object, mockServiceBusClient.Object);
        }

        [Fact]
        public async Task SendMessageAsync_WhenSuccess()
        {
            BinaryData message = new BinaryData("Hello world!");

            mockServiceBusClient.Setup(client => client.CreateSender(It.IsAny<string>())).Returns(mockServiceBusSender.Object);
            mockServiceBusSender.Setup(sender => sender.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()));

            await serviceBusEventProcessor.SendMessageAsync(message, message.ToString(), true);

            mockServiceBusClient.Verify(client => client.CreateSender(It.IsAny<string>()), Times.Once());
            mockServiceBusSender.Verify(sender => sender.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()), Times.Once());
        }

        [Fact]
        public async Task SendMessageAsync_WhenException()
        {
            BinaryData message = new BinaryData("Hello world!");

            mockServiceBusClient.Setup(client => client.CreateSender(It.IsAny<string>())).Throws(new Exception());
            mockServiceBusSender.Setup(sender => sender.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()));

            await serviceBusEventProcessor.SendMessageAsync(message, message.ToString(), true);

            mockServiceBusClient.Verify(client => client.CreateSender(It.IsAny<string>()), Times.Once());
            mockServiceBusSender.Verify(sender => sender.SendMessageAsync(It.IsAny<ServiceBusMessage>(), It.IsAny<CancellationToken>()), Times.Never());
        }

        //// Commenting the below test case, because `ServiceBusMessageBatch` is not mockable https://github.com/Azure/azure-sdk-for-net/issues/16142
        // [Fact]
        // public async Task SendMessageBatchToTopicAsync_WhenSuccess()
        // {
        //    // create a message that we can send. UTF-8 encoding is used when providing a string.
        //    List<string> messages = new List<string>();
        //    messages.Add("First");
        //    messages.Add("Second");

        // mockServiceBusClient.Setup(client => client.CreateSender(It.IsAny<string>())).Returns(mockServiceBusSender.Object);
        //    //// mockServiceBusSender.Setup(sender => sender.CreateMessageBatchAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockServiceBusMessageBatch.Object);
        //    //// mockServiceBusMessageBatch.Setup(messageBath => messageBath.TryAddMessage(It.IsAny<ServiceBusMessage>())).Returns(true);
        //    mockServiceBusSender.Setup(sender => sender.SendMessagesAsync(It.IsAny<ServiceBusMessageBatch>(), It.IsAny<CancellationToken>()));

        // await serviceBusEventProcessor.SendMessageBatchToTopicAsync(messages, true, topicName);

        // mockServiceBusClient.Verify(client => client.CreateSender(It.IsAny<string>()), Times.Once);
        //    //// mockServiceBusSender.Verify(sender => sender.CreateMessageBatchAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        //    //// mockServiceBusMessageBatch.Verify(messageBath => messageBath.TryAddMessage(It.IsAny<ServiceBusMessage>()), Times.Exactly(2));
        //    mockServiceBusSender.Verify(sender => sender.SendMessagesAsync(It.IsAny<ServiceBusMessageBatch>(), It.IsAny<CancellationToken>()), Times.Once);
        // }
    }
}
