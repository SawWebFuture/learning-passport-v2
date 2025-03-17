// <copyright file="DeploymentInfo.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using System;
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Model class for Version.
    /// </summary>
    public class DeploymentInfo
    {
        /// <summary>
        /// Gets or sets the version for major updates.
        /// </summary>
        /// <value>
        /// Represents a value that changes only when major updates (that may require additional refactoring etc.) are rolled out.
        /// </value>
        public string PackageVersion { get; set; }

        /// <summary>
        /// Gets or sets the version for major updates.
        /// </summary>
        /// <value>
        /// Represents a value that changes on every major, minor or patch update in application code.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApplicationVersion { get; set; }

        /// <summary>
        /// Gets or sets the version for database.
        /// </summary>
        /// <value>
        /// Represents a value that changes only when there are changes related to Database.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DataMigrationVersion { get; set; }

        /// <summary>
        /// Gets or Sets pending migrations
        /// </summary>
        /// <value>
        /// Represents the list of pending migrations.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<int> PendingMigrationIDs { get; set; }

        /// <summary>
        /// Gets or Sets completed migrations
        /// </summary>
        /// <value>
        /// Represents the list of completed migrations.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<int> CompletedMigrationIDs { get; set; }

        /// <summary>
        /// Gets or sets the build details of ado pipeline.
        /// </summary>
        /// <value>
        /// Represents a value that changes on every ado pipeline build.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ApplicationBuildDetails { get; set; }

        /// <summary>
        /// Gets or sets the update date of the web app
        /// </summary>
        /// <value>
        /// Package update date time.
        /// </value>
        public string ServiceUpdateDate { get; set; }

        /// <summary>
        /// Gets or sets the database update date
        /// </summary>
        /// <value>
        /// $Dacpac$ update date time.
        /// </value>
        public string DatabaseUpdateDate { get; set; }

        /// <summary>
        /// Gets or sets the build date of the web app
        /// </summary>
        /// <value>
        /// Package build date time.
        /// </value>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string ServiceBuildDate { get; set; }

        /// <summary>
        /// Gets or sets the database build date
        /// </summary>
        /// <value>
        /// $Dacpac$ build date time.
        /// </value>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string DatabaseBuildDate { get; set; }
    }
}