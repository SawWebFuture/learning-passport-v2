// <copyright file="GlobalConfigServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Global Config Service Internal
    /// </summary>
    public class GlobalConfigServiceInternal : IGlobalConfigServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of RestrictedCourseGroupCopyAsyncProcessor class.
        /// </summary>
        private readonly RestrictedCourseGroupCopyAsyncProcessor restrictedCourseGroupCopyAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalConfigServiceInternal"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="asyncOrchestrator">Instance of Async Operation Orchestrator injected via Dependency Injection</param>
        /// <param name="restrictedCourseGroupCopyAsyncProcessor">Instance of Restricted Course Group Async Processor injected via Dependency Injection</param>
        public GlobalConfigServiceInternal(IDataAccessFactory dataAccessFactory, AsyncOperationOrchestrator asyncOrchestrator, RestrictedCourseGroupCopyAsyncProcessor restrictedCourseGroupCopyAsyncProcessor)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.asyncOrchestrator = asyncOrchestrator;
            this.restrictedCourseGroupCopyAsyncProcessor = restrictedCourseGroupCopyAsyncProcessor;
        }

        /// <inheritdoc/>
        public GlobalSettings GetGlobalSettings()
        {
            IGlobalConfig globalConfigDAO = dataAccessFactory.GetGlobalConfigInstance();
            return globalConfigDAO.GetGlobalSettings();
        }

        /// <inheritdoc/>
        public async Task<GlobalSettings> UpdateGlobalSettingsAsync(GlobalSettings newSettings)
        {
            IGlobalConfig globalConfigDAO = dataAccessFactory.GetGlobalConfigInstance();
            var currentSettings = await globalConfigDAO.GetGlobalSettingsAsync();
            bool restrictedGroupUpdated = currentSettings.RestrictedGroup != newSettings.RestrictedGroup;

            globalConfigDAO.UpdateGlobalSettings(newSettings);

            if (restrictedGroupUpdated)
            {
                RestrictCourseInGroupMessage restrictCourseInGroupMessage = new RestrictCourseInGroupMessage { AdminUserId = 1 };
                await asyncOrchestrator.ProcessAsync(restrictedCourseGroupCopyAsyncProcessor, restrictCourseInGroupMessage, AsyncTaskActionType.RestrictedCourseGroupCopy);
            }

            return newSettings;
        }
    }
}
