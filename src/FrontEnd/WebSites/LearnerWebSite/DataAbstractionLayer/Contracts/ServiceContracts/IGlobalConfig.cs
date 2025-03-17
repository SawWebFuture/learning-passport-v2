// <copyright file="IGlobalConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IGlobalConfig
    /// </summary>
    public interface IGlobalConfig
    {
        /// <summary>
        /// Gets the global settings
        /// </summary>
        /// <returns>GlobalSettings object</returns>
        GlobalSettings GetGlobalSettings();

        /// <summary>
        /// Gets the global settings
        /// </summary>
        /// <returns>Task object containing the global settings result</returns>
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
        /// Check if restrict group course flag is enabled
        /// </summary>
        /// <returns>RestrictedGroupType Enum</returns>
        RestrictedGroupType IsRestrictGroupCourseFlagEnabled();

        /// <summary>
        /// Populates default global config
        /// </summary>
        public void CreateDefaultGlobalConfig();

        /// <summary>
        /// Add global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        public void AddGlobalConfig(GlobalConfig globalConfig);

        /// <summary>
        /// Update global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        public void UpdateGlobalConfig(GlobalConfig globalConfig);
    }
}
