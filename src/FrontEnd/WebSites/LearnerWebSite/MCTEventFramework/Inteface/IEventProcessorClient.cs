// <copyright file="IEventProcessorClient.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Interface
{
    using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;

    /// <summary>
    /// Interface for sending message from MCT to the client
    /// </summary>
    public interface IEventProcessorClient
    {
        /// <summary>
        /// Sends the course start event.
        /// </summary>
        /// <param name="courseStartEvent">The course start event.</param>
        void SendCourseStartEvent(CourseStartEvent courseStartEvent);

        /// <summary>
        /// Sends the module completion event.
        /// </summary>
        /// <param name="moduleCompletion">The module completion.</param>
        void SendModuleCompletionEvent(ModuleCompletionEvent moduleCompletion);

        /// <summary>
        /// Sends the course completion event.
        /// </summary>
        /// <param name="courseCompletionEvent">The course completion event.</param>
        void SendCourseCompletionEvent(CourseCompletionEvent courseCompletionEvent);

        /// <summary>
        /// Sends the login event.
        /// </summary>
        /// <param name="loginEvent">The login event.</param>
        void SendLoginEvent(LoginEvent loginEvent);

        /// <summary>
        /// Sends the home page view event.
        /// </summary>
        /// <param name="homePageViewEvent">The home page view event.</param>
        void SendHomePageViewEvent(HomePageViewEvent homePageViewEvent);
    }
}
