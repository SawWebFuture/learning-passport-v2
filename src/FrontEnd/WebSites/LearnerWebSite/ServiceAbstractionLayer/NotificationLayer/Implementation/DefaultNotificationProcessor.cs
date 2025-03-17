// ***********************************************************************
// <copyright file="DefaultNotificationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Handling notification for Forum scenarios</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using Microsoft.Learning.Mlx.DAL.Models;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Handling notification for Default scenarios that do not fall under an entity
    /// </summary>
    public class DefaultNotificationProcessor : INotificationProcessor
    {
        /// <summary>
        /// Handling notification for default scenarios that do not fall under an entity
        /// </summary>
        /// <param name="action">Action enumerator to generated notification per scenario</param>
        /// <param name="json">Specific details required for generating the notification for the given scenario</param>
        /// <returns>Returns the notification identifier for the generated notification</returns>
        public int GenerateNotification(NotificationDataStructures.Action action, JObject json)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the past notifications for the given action
        /// </summary>
        /// <param name="action">Action enumerator</param>
        /// <param name="json">JSON containing values for filtering the past notifications</param>
        /// <returns>Returns the past notifications for the given action</returns>
        public NotificationResponseEntity GetPreviousNotifications(NotificationDataStructures.Action action, JObject json)
        {
            throw new NotImplementedException();
        }
    }
}