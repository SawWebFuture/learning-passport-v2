// <copyright file="IAlertsManagementService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MCTMonitoring.Models.PullAlerts.AlertManagementRP;

    /// <summary>
    /// IAlertsManagementService defines functions
    /// which are used to interact with Azure AlertsManagement.
    /// </summary>
    public interface IAlertsManagementService
    {
        /// <summary>
        /// Calls  AlertsManagementService api to fetch alerts.
        /// </summary>
        /// <param name="uri">Resource Uri.</param>
        /// <param name="accessToken">Jwt token.</param>
        /// <returns>List of alerts.</returns>
        public Task<IList<Alert>> GetAlertsAsync(string uri, string accessToken);
    }
}
