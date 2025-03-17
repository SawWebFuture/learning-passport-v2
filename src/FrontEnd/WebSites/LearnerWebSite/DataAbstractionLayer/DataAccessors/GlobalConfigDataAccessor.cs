// <copyright file="GlobalConfigDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Threading.Tasks;
   
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    
    using Newtonsoft.Json;

    /// <summary>
    /// Data Contract class for GlobalConfig table
    /// </summary>
    public class GlobalConfigDataAccessor : IGlobalConfig
    {
        /// <summary>
        /// Instance of DB GlobalConfig service
        /// </summary>
        private readonly IDBGlobalConfig databaseGlobalConfig;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalConfigDataAccessor"/> class.
        /// </summary>
        public GlobalConfigDataAccessor()
        {
            this.databaseGlobalConfig = new SqlGlobalConfig();
        }

        /// <inheritdoc/>
        public GlobalSettings GetGlobalSettings()
        {
            return this.databaseGlobalConfig.GetGlobalSettings();
        }

        /// <inheritdoc />
        public Task<GlobalSettings> GetGlobalSettingsAsync()
        {
            return this.databaseGlobalConfig.GetGlobalSettingsAsync();
        }

        /// <inheritdoc/>
        public async Task<VersionModel> GetVersionAsync()
        {
            return await this.databaseGlobalConfig.GetVersionAsync();
        }

        /// <inheritdoc/>
        public void UpdateGlobalSettings(GlobalSettings settings)
        {
            this.databaseGlobalConfig.UpdateGlobalSettings(settings);
        }

        /// <inheritdoc/>
        public void UpdateVersion(VersionModel versionModel)
        {
            this.databaseGlobalConfig.UpdateVersion(versionModel);
        }

        /// <summary>
        /// Check if restrict group course flag is enabled
        /// </summary>
        /// <returns>RestrictedGroupType Enum</returns>
        public RestrictedGroupType IsRestrictGroupCourseFlagEnabled()
        {
            GlobalSettings globalSettings = this.GetGlobalSettings();
            return globalSettings.RestrictedGroup ? RestrictedGroupType.Enabled : RestrictedGroupType.Disabled;
        }

        /// <summary>
        /// Populates default global config
        /// </summary>
        public void CreateDefaultGlobalConfig()
        {
            if (databaseGlobalConfig.GetGlobalConfig() != default(GlobalConfig))
            {
                return;
            }

            VersionModel versionModel = new VersionModel
            {
                Version = Constants.DefaultVersion,
                AppVersion = ConfigHelper.AppVersion,
                DatabaseVersion = ConfigHelper.AppVersion,
                PackageBuildDate = ConfigHelper.PackageBuildDate,
                DatabaseBuildDate = ConfigHelper.DatabaseBuildDate
            };

            GlobalSettings globalSettings = new GlobalSettings
            {
                Whitelist = false,
                RestrictedGroup = false
            };

            GlobalConfig globalConfig = new GlobalConfig
            {
                Idp = ConfigHelper.IdpSelection.ToString(),
                Settings = JsonConvert.SerializeObject(globalSettings),
                Version = JsonConvert.SerializeObject(versionModel)
            };

            this.databaseGlobalConfig.AddGlobalConfig(globalConfig);
        }

        /// <summary>
        /// Add global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        public void AddGlobalConfig(GlobalConfig globalConfig)
        {
            this.databaseGlobalConfig.AddGlobalConfig(globalConfig);
        }

        /// <summary>
        /// Update global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        public void UpdateGlobalConfig(GlobalConfig globalConfig)
        {
            this.databaseGlobalConfig.UpdateGlobalConfig(globalConfig);
        }
    }
}
