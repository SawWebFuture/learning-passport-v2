// <copyright file="FileTestHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
namespace MlxLearningWebSite.Tests
{
    using System;
    using System.IO;
    using System.Linq;

    /// <summary>
    /// Helper class for file related test cases.
    /// </summary>
    public class FileTestHelper
    {
        /// <summary>
        /// Gets the test data folder.
        /// </summary>
        /// <param name="testDataFolder">The test data folder.</param>
        /// <returns>The path to the test folder</returns>
        public static string GetTestDataFolder(string testDataFolder)
        {
            string startupPath = AppDomain.CurrentDomain.BaseDirectory;
            var pathItems = startupPath.Split(Path.DirectorySeparatorChar);
            var pos = pathItems.Reverse().ToList().FindIndex(x => string.Equals("bin", x));
            string projectPath = string.Join(Path.DirectorySeparatorChar.ToString(), pathItems.Take(pathItems.Length - pos - 1));
            return Path.Combine(projectPath, "TestData", testDataFolder);
        }

        public static string LoadFile(string filePath)
        {
            var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + filePath;
            if (!File.Exists(path))
            {
                throw new ArgumentException($"Could not find file at path: {path}");
            }

            return File.ReadAllText(filePath);
        }
    }
}
