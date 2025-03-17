// ***********************************************************************
// <copyright file="FileSystem.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For File system functionalities</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Storage
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Methods for File System functionalities on Azure App Service
    /// $https://github.com/projectkudu/kudu/wiki/Understanding-the-Azure-App-Service-file-system $
    /// Assuming all default operations to be inside the temp directory
    /// </summary>
    public static class FileSystem
    {
        /// <summary>
        /// Downloads file from a specified url and keeps it at the specified location
        /// </summary>
        /// <param name="url">The download url</param>
        /// <param name="fileName">The downloaded file name</param>
        /// <param name="directory">The directory where the downloaded file is to be saved. Defaults to the temporary directory</param>
        public static async Task DownloadFileAsync(string url, string fileName, string directory = null)
        {
            ServicePointManager.CheckCertificateRevocationList = true;
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(ConfigHelper.EdgeDeviceCourseItemSyncTimeout);
                using (var response = await client.GetAsync(url))
                {
                    response.EnsureSuccessStatusCode();
                    using (var stream = await response.Content.ReadAsStreamAsync())
                    {
                        string filePath = Path.Combine(directory ?? Constants.TempDirectory, fileName);
                        using (var fileStream = File.Create(filePath))
                        {
                            await stream.CopyToAsync(fileStream);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the File Stream object for the specified file
        /// </summary>
        /// <param name="fileName">The downloaded file name</param>
        /// <param name="directory">The directory where the downloaded file is to be saved. Defaults to the temporary directory</param>
        /// <returns>The Stream object for the specified file</returns>
        public static Stream GetFileStream(string fileName, string directory = null)
        {
            return File.OpenRead(Path.Combine(directory ?? Constants.TempDirectory, fileName));
        }

        /// <summary>
        /// Deletes the specified file
        /// </summary>
        /// <param name="fileName">The file name</param>
        /// <param name="directory">The directory containing the file</param>
        public static void DeleteFile(string fileName, string directory = null)
        {
            File.Delete(Path.Combine(directory ?? Constants.TempDirectory, fileName));
        }
    }
}