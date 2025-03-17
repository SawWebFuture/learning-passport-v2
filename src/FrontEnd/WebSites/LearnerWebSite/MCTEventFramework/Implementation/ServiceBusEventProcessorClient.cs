// <copyright file="ServiceBusEventProcessorClient.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Implementation
{
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.EventType;
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;

    /// <summary>
    /// Service Bus Client to send events.
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.MCTEventFramework.Interface.IEventProcessorClient" />
    public class ServiceBusEventProcessorClient : IEventProcessorClient
    {
        /// <summary>
        /// The topic name
        /// </summary>
        private readonly string topicName;

        /// <summary>
        /// The event processor
        /// </summary>
        private readonly IEventProcessor eventProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceBusEventProcessorClient"/> class.
        /// </summary>
        /// <param name="eventProcessor">The event processor.</param>
        public ServiceBusEventProcessorClient(IEventProcessor eventProcessor)
        {
            this.eventProcessor = eventProcessor;
            topicName = ConfigHelper.ServiceBusTopicName;
        }

        /// <summary>
        /// Sends the course start event.
        /// </summary>
        /// <param name="courseStartEvent">The course start event.</param>
        public void SendCourseStartEvent(CourseStartEvent courseStartEvent)
        {
            this.eventProcessor.SendEventMessage(new EventMessage(EventType.Course.COURSE_START.ToString(), courseStartEvent), ConfigHelper.SendCourseStartEvent, topicName);
        }

        /// <summary>
        /// Sends the module completion event.
        /// </summary>
        /// <param name="moduleCompletion">The module completion.</param>
        public void SendModuleCompletionEvent(ModuleCompletionEvent moduleCompletion)
        {
            this.eventProcessor.SendEventMessage(new EventMessage(EventType.Course.MODULE_COMPLETION.ToString(), moduleCompletion), ConfigHelper.SendModuleCompletionEvent, topicName);
        }

        /// <summary>
        /// Sends the course completion event.
        /// </summary>
        /// <param name="courseCompletionEvent">The course completion event.</param>
        public void SendCourseCompletionEvent(CourseCompletionEvent courseCompletionEvent)
        {
            this.eventProcessor.SendEventMessage(new EventMessage(EventType.Course.COURSE_COMPLETION.ToString(), courseCompletionEvent), ConfigHelper.SendCourseCompletionEvent, topicName);
        }

        /// <summary>
        /// Sends the login event.
        /// </summary>
        /// <param name="loginEvent">The login event.</param>
        public void SendLoginEvent(LoginEvent loginEvent)
        {
            this.eventProcessor.SendEventMessage(new EventMessage(EventType.User.LOGIN.ToString(), loginEvent), ConfigHelper.SendLoginEvent, topicName);
        }

        /// <summary>
        /// Sends the login event.
        /// </summary>
        /// <param name="homePageViewEvent">The home page view event.</param>
        public void SendHomePageViewEvent(HomePageViewEvent homePageViewEvent)
        {
            this.eventProcessor.SendEventMessage(new EventMessage(EventType.PageView.HOME_PAGE_VIEW.ToString(), homePageViewEvent), ConfigHelper.SendLoginEvent, topicName);
        }
    }
}
