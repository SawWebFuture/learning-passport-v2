// <copyright file="CTAsyncInitialization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.TaskFunctionApp.Functions;

using System.Threading.Tasks;

using Microsoft.Azure.Functions.Worker;

using Microsoft.Extensions.Logging;

using Microsoft.Learning.Mlx.SAL.Helpers;

/// <summary>
/// Function responsible for all one-time setup related tasks.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="CTAsyncInitialization"/> class.
/// </remarks>
public class CTAsyncInitialization(ILogger<CTAsyncInitialization> logger, OrganizationHelper organizationHelper)
{
    private readonly ILogger<CTAsyncInitialization> logger = logger;
    private readonly OrganizationHelper organizationHelper = organizationHelper;

    /// <summary>
    /// Queue triggered function for running all one-time startup related tasks.
    /// </summary>
    /// <param name="input">Input.</param>
    /// <returns>The HTTP response.</returns>
    [Function(nameof(CTAsyncInitialization))]
    public async Task RunAsync(
        [QueueTrigger(nameof(CTAsyncInitialization))] string input)
    {
        this.logger.LogInformation("Async initialization started.");
        await this.organizationHelper.CreateDefaultOrganizationConfigAsync()
            .ConfigureAwait(false);
    }
}