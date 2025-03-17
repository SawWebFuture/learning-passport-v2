// <copyright file="AzCopyParams.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.Models.Enums;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// AzCopy params class
    /// </summary>
    public class AzCopyParams
    {
        /// <summary>
        /// The name of the storage account where the files where copied from/to.
        /// </summary>
        public string StorageAccountName { get; set; } = string.Empty;

        /// <summary>
        /// Path where the source files are located.
        /// </summary>
        public string SourceFilesPath { get; set; } = string.Empty;

        /// <summary>
        /// Name of the source container. Used only when copying from file share to blob.
        /// </summary>
        public string SourceContainerName { get; set; } = string.Empty;

        /// <summary>
        /// SAS token for the source container. Used only when copying from file share to blob.
        /// </summary>
        public string SourceSASToken { get; set; } = string.Empty;

        /// <summary>
        /// Name of the destination container.
        /// </summary>
        public string DestinationContainerName { get; set; } = string.Empty;

        /// <summary>
        /// SAS token for the destination container.
        /// </summary>
        public string DestinationSASToken { get; set; } = string.Empty;

        /// <summary>
        /// Indicates the direction of the copy operation.
        /// </summary>
        public AzCopyFromTo FromTo { get; set; }
    }
}
