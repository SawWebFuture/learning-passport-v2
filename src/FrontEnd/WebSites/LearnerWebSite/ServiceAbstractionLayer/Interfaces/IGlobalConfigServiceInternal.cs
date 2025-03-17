// <copyright file="IGlobalConfigServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface IGlobalConfigServiceInternal
    /// </summary>
    public interface IGlobalConfigServiceInternal
    {
        /// <summary>
        /// Gets The Global Setting
        /// </summary>
        /// <returns>Returns Global Setting</returns>
        GlobalSettings GetGlobalSettings();

        /// <summary>
        /// Updates global settings
        /// </summary>
        /// <returns>Returns Updated Global Setting</returns>
        /// <param name="settings">New global settings</param>
        Task<GlobalSettings> UpdateGlobalSettingsAsync(GlobalSettings settings);
    }
}