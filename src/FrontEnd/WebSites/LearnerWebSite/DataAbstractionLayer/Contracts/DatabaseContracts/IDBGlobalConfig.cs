// <copyright file="IDBGlobalConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IGlobalConfig
    /// </summary>
    public interface IDBGlobalConfig
    {
        /// <summary>
        /// Gets the global config
        /// </summary>
        /// <returns>GlobalConfig object</returns>
        GlobalConfig GetGlobalConfig();

        /// <summary>
        /// Gets the global config
        /// </summary>
        /// <returns>Task object. The result of the task contains the global config object</returns>
        Task<GlobalConfig> GetGlobalConfigAsync();

        /// <summary>
        /// Gets the global settings
        /// </summary>
        /// <returns>GlobalSettings object</returns>
        GlobalSettings GetGlobalSettings();

        /// <summary>
        /// Gets the instance level settings
        /// (restricted user access, restricted course access)
        /// </summary>
        /// <returns>Task object. The result of the task contains the global settings object</returns>
        Task<GlobalSettings> GetGlobalSettingsAsync();

        /// <summary>
        /// Updates the global settings
        /// </summary>
        /// <param name="settings">New global settings</param>
        void UpdateGlobalSettings(GlobalSettings settings);

        /// <summary>
        /// Gets the deployment version metadata
        /// </summary>
        /// <returns>The deployment version model.</returns>
        Task<VersionModel> GetVersionAsync();

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        void UpdateVersion(VersionModel versionModel);

        /// <summary>
        /// Add global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        void AddGlobalConfig(GlobalConfig globalConfig);

        /// <summary>
        /// Update global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        void UpdateGlobalConfig(GlobalConfig globalConfig);
    }
}
