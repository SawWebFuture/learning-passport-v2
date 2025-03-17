// ***********************************************************************
// <copyright file="IOfflineLogServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.IO;
    using System.IO.Compression;
    using System.Threading.Tasks;

    /// <summary>
    /// Interface for Offline Logs service
    /// </summary>
    public interface IOfflineLogServiceInternal
    {
        /// <summary>
        /// Gets a zip file containing the Mct log files
        /// </summary>
        /// <returns>The filepath to the generated zip</returns>
        Task<string> GenerateLogsZipAsync();
    }
}
