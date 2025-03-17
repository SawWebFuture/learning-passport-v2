// <copyright file="INotificationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces
{
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Notification Processor contract
    /// </summary>
    public interface INotificationProcessor
    {
        /// <summary>
        /// Function signature for notification generation
        /// </summary>
        /// <param name="action">Action enumerator for deciding the generation process</param>
        /// <param name="json">Specific details for the notification for the specific scenario</param>
        /// <returns>Returns the notification identifier for the generated notification</returns>
        int GenerateNotification(NotificationDataStructures.Action action, JObject json);

        /// <summary>
        /// Gets the past notifications for the given action
        /// </summary>
        /// <param name="action">Action enumerator</param>
        /// <param name="json">JSON containing values for filtering the past notifications</param>
        /// <returns>Returns the past notifications for the given action</returns>
        NotificationResponseEntity GetPreviousNotifications(NotificationDataStructures.Action action, JObject json);
    }
}
