// <copyright file="IEventProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Interface
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models;

    /// <summary>
    /// Interface for events processing.
    /// </summary>
    public interface IEventProcessor
    {
        /// <summary>
        /// The default topic name.
        /// </summary>
        private const string DefaultTopicName = "MCTEvents";

        /// <summary>
        /// Sends the event message.
        /// </summary>
        /// <param name="eventMessage">The event message.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        void SendEventMessage(EventMessage eventMessage, bool isEnabled, string topicName = DefaultTopicName);

        /// <summary>
        /// Sends the message.
        /// </summary>
        /// <param name="messageTosend">The message tosend.</param>
        /// <param name="logEvent">Log the event in App Insight</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        void SendMessage(BinaryData messageTosend, string logEvent, bool isEnabled, string topicName = DefaultTopicName);

        /// <summary>
        /// Sends the message asynchronous.
        /// </summary>
        /// <param name="inputmessage">The inputmessage.</param>
        /// <param name="logEvent">Log the event in App Insight</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task SendMessageAsync(BinaryData inputmessage, string logEvent, bool isEnabled, string topicName = DefaultTopicName);

        /// <summary>
        /// Sends the message batch to topic.
        /// </summary>
        /// <param name="batchMessages">The batch messages.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        void SendMessageBatchToTopic(List<string> batchMessages, bool isEnabled, string topicName = DefaultTopicName);

        /// <summary>
        /// Sends the message batch to topic asynchronous.
        /// </summary>
        /// <param name="batchMessages">The batch messages.</param>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        /// <param name="topicName">Name of the topic.</param>
        /// <exception cref="Exception">Message {messageCount - messages.Count} is too large and cannot be sent.</exception>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Task SendMessageBatchToTopicAsync(List<string> batchMessages, bool isEnabled, string topicName = DefaultTopicName);
    }
}
