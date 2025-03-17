// ***********************************************************************
// <copyright file="INotificationProcessor.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Contracts
{
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;

    /// <summary>
    /// Interface INotificationProcessor
    /// </summary>
    public interface INotificationProcessor
    {
        /// <summary>
        /// Process managed application notification message
        /// </summary>
        /// <param name="notificationMessage">Notification message</param>
        /// <param name="deploymentInformationTable">Table containing deployment information</param>
        /// <returns>Boolean value defining whether the notification was successfully processed</returns>
        Task<bool> ProcessManagedApplicationNotification(string notificationMessage, CloudTable deploymentInformationTable);
    }
}
