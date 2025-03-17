// <copyright file="EventMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models
{
    using System;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
    using Newtonsoft.Json.Linq;
    
    /// <summary>
    /// Model to send events.
    /// </summary>
    public class EventMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EventMessage"/> class.
        /// </summary>
        /// <param name="eventType">Type of the event.</param>
        /// <param name="messageBody">The message body.</param>
        public EventMessage(string eventType, IMessageBody messageBody)
        {
            this.EventType = eventType;
            this.MessageId = DateTime.UtcNow.Ticks;
            this.MessageBody = messageBody;
        }

        /// <summary>
        /// Gets or sets the type of the event.
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
        public string EventType { get; set; }

        /// <summary>
        /// Gets or sets the message body.
        /// </summary>
        /// <value>
        /// The message body.
        /// </value>
        public IMessageBody MessageBody { get; set; }

        /// <summary>
        /// Gets the message identifier.
        /// </summary>
        /// <value>
        /// The message identifier.
        /// </value>
        public long MessageId { get; }

        /// <summary>
        /// Logs the event to AppInsight.
        /// </summary>
        /// <returns>Log the event</returns>
        public string LogEvent()
        {
            string eventMessage = string.Format("{{\"EventType\": \"{0}\",\"MessageId\": \"{1}\",\"MessageBody\": {2}}}", EventType, MessageId, MessageBody.LogNonPIIData());
            JObject json = JObject.Parse(eventMessage);
            return json.ToString();
        }

        /// <summary>
        /// Event Message
        /// </summary>
        /// <returns> Serialized String</returns>
        public override string ToString()
        {
            string eventMessage = string.Format("{{\"EventType\": \"{0}\",\"MessageId\": \"{1}\",\"MessageBody\": {2}}}", EventType, MessageId, MessageBody.ToJsonString());
            JObject json = JObject.Parse(eventMessage);
            return json.ToString();
        }
    }
}
