// <copyright file="VersionModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using ProtoBuf;

    /// <summary>
    /// Model class for Version.
    /// </summary>
    [ProtoContract]
    public class VersionModel
    {
        /// <summary>
        /// Gets or sets the version for major updates.
        /// </summary>
        /// <value>
        /// Represents a value that changes only when major updates (that may require additional refactoring etc.) are rolled out.
        /// </value>
        [ProtoMember(1)]
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the minor app version
        /// </summary>
        /// <value>
        /// Package name date time.
        /// </value>
        [ProtoMember(2)]
        public string AppVersion { get; set; }

        /// <summary>
        /// Gets or sets the minor database version
        /// </summary>
        /// <value>
        /// $Dacpac$ name date time.
        /// </value>
        [ProtoMember(3)]
        public string DatabaseVersion { get; set; }

        /// <summary>
        /// Gets or sets the video certificate version
        /// </summary>
        /// <value>
        /// video certificate id, key id and secret id for current version of video certificate
        /// </value>
        [ProtoMember(4)]
        public VideoCertificate VideoCertificateVersion { get; set; }

        /// <summary>
        /// Gets or sets the database build date
        /// </summary>
        /// <value>
        /// $Dacpac$ name date time.
        /// </value>
        [ProtoMember(5)]
        public string DatabaseBuildDate { get; set; }

        /// <summary>
        /// Gets or sets the package build date
        /// </summary>
        /// <value>
        /// package build date time.
        /// </value>
        [ProtoMember(6)]
        public string PackageBuildDate { get; set; }
    }
}