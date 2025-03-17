// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace LogTransporter
{
    /// <summary>
    /// Main method class that uses the Helper class to download previous day logs, parse, and push them to Application Insights
    /// </summary>
    public class Program
    {   
        /// <summary>
        /// Main function
        /// </summary>
        /// <param name="args">Command Line Arguments</param>
        public static void Main(string[] args)
        {
            Helper helper = new Helper();
            helper.Preprocessing();
            helper.DownloadFiles();
            helper.PushData();
        }
    }
}
