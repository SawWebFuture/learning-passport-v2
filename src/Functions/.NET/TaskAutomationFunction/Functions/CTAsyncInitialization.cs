// <copyright file="CTAsyncInitialization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace TaskAutomationFunction.Functions;

using System.Threading.Tasks;

using Microsoft.Azure.WebJobs;

using Microsoft.Extensions.Logging;

using Microsoft.Learning.Mlx.SAL.Helpers;

/// <summary>
/// Function responsible for all one-time setup related tasks.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="CTAsyncInitialization"/> class.
/// </remarks>
public class CTAsyncInitialization(OrganizationHelper organizationHelper)
{
    private readonly OrganizationHelper organizationHelper = organizationHelper;

    /// <summary>
    /// Queue triggered function for running all one-time startup related tasks.
    /// </summary>
    /// <param name="logger">ILogger instance.</param>
    /// <returns>The HTTP response.</returns>
    [FunctionName("CTAsyncInitialization")]
    public async Task RunAsync(
        [QueueTrigger(nameof(CTAsyncInitialization))]
        ILogger logger)
    {
        logger.LogInformation("Async initialization started.");
        await this.organizationHelper.CreateDefaultOrganizationConfigAsync();
    }
}