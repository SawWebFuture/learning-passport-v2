// <copyright file="GlobalSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// GlobalConfig's Settings JSON field.
    /// </summary>
    public class GlobalSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether Whitelisting is enabled or not.
        /// </summary>
        public bool Whitelist { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether RestrictedGroup is enabled or not.
        /// </summary>
        public bool RestrictedGroup { get; set; }
    }
}