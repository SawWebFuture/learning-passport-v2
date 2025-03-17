// <copyright file="DirectoryHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// DirectoryHelper class. Used to interact with directories.
    /// </summary>
    public class DirectoryHelper
    {
        /// <summary>
        /// Tries to create a directory.
        /// </summary>
        /// <param name="path"> path/directory to create </param>
        /// <param name="result"> result of the operation. </param>
        /// <returns> bool that indicates if the operation was successful. </returns>
        public static bool TryCreate(string path, out DirectoryInfo? result)
        {
            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                result = new DirectoryInfo(path);
                return true;
            }
            catch (Exception)
            {
                result = default;
                return false;
            }
        }

        /// <summary>
        /// Tries to create a directory.
        /// </summary>
        /// <param name="path"> path/directory to delete </param>
        /// <param name="recursive"> flag that indicates if the deletion should be recursive. </param>
        /// <returns> bool that indicates if the operation was successful. </returns>
        public static bool TryDelete(string path, bool recursive = true)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive);
                }
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
