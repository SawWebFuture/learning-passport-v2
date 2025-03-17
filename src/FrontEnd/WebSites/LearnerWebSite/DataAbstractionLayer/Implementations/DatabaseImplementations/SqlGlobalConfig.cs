// <copyright file="SqlGlobalConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;

    /// <summary>
    /// SQL implementation for the GlobalConfig table
    /// </summary>
    public class SqlGlobalConfig : SqlCommonTask, IDBGlobalConfig
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGlobalConfig"/> class.
        /// </summary>
        public SqlGlobalConfig()
        {
            this.Init(null);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlGlobalConfig"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlGlobalConfig(MlxContainer context)
        {
            this.Init(context);
        }

        /// <inheritdoc/>
        public GlobalSettings GetGlobalSettings()
        {
            var globalConfig = this.GetGlobalConfig();
            
            // Handling Null GlobalSettings incase of pending data migrations.
            if (globalConfig == default(GlobalConfig) || globalConfig == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(globalConfig.Settings))
            {
                return default;
            }
            
            return JsonConvert.DeserializeObject<GlobalSettings>(globalConfig.Settings, new JsonSerializerSettings());
        }

        /// <inheritdoc />
        public async Task<GlobalSettings> GetGlobalSettingsAsync()
        {
            var globalConfig = await this.GetGlobalConfigAsync();
            if (globalConfig == default)
            {
                return default;
            }

            if (string.IsNullOrWhiteSpace(globalConfig.Settings))
            {
                return default;
            }

            return JsonConvert.DeserializeObject<GlobalSettings>(globalConfig.Settings);
        }

        /// <inheritdoc/>
        public void UpdateGlobalSettings(GlobalSettings newSettings)
        {
            string settingsSerialized = JsonConvert.SerializeObject(newSettings, new JsonSerializerSettings());
            this.DbContext.GlobalConfig.FirstOrDefault().Settings = settingsSerialized;
            this.DbContext.SaveChanges();

            // set configuration for new restricted user access setting
            ConfigHelper.RestrictedUserAccessEnabled = newSettings.Whitelist;
        }

        /// <summary>
        /// Gets the deployment version metadata
        /// </summary>
        /// <returns>The deployment version model.</returns>
        public async Task<VersionModel> GetVersionAsync()
        {
            var globalConfig = await this.GetGlobalConfigAsync();

            // Handling Null GlobalSettings incase of pending data migrations.
            if (globalConfig == default(GlobalConfig) || globalConfig == null)
            {
                return null;
            }

            VersionModel versionModel = JsonConvert.DeserializeObject<VersionModel>(globalConfig.Version);
            return versionModel;
        }

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        public void UpdateVersion(VersionModel versionModel)
        {
            string versionSerialized = JsonConvert.SerializeObject(versionModel, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            
            this.DbContext.GlobalConfig.FirstOrDefault().Version = versionSerialized;
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add global config
        /// </summary>
        /// <param name="globalConfig">Global config object</param>
        public void AddGlobalConfig(GlobalConfig globalConfig)
        {
            this.DbContext.GlobalConfig.Add(globalConfig);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Update global config
        /// </summary>
        /// <param name="newGlobalConfig">Global config object</param>
        public void UpdateGlobalConfig(GlobalConfig newGlobalConfig)
        {
            GlobalConfig currentConfig = this.DbContext.GlobalConfig.FirstOrDefault();
            if (currentConfig != null && currentConfig != default(GlobalConfig))
            {
                this.DbContext.GlobalConfig.Remove(currentConfig);
            }

            this.AddGlobalConfig(newGlobalConfig);
            this.DbContext.SaveChanges();
        }

        /// <inheritdoc/>
        public GlobalConfig GetGlobalConfig()
        {
            return this.DbContext.GlobalConfig.FirstOrDefault();
        }

        /// <inheritdoc />
        public Task<GlobalConfig> GetGlobalConfigAsync()
        {
            return this.DbContext.GlobalConfig.FirstOrDefaultAsync();
        }
    }
}
