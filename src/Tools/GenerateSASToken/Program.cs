// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace GenerateSASToken
{
    using System;
    using System.Configuration;
    using Entities;
    using Storage.Implementations;
    using Utilities;

    /// <summary>
    /// Token generator application for Customer Telemetry, Logs, Errors Traces.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Starter method
        /// </summary>
        /// <param name="args">Argument list</param>
        public static void Main(string[] args)
        {
            CommonHelper.GetNewSecretsForCustomers();
        }
    }
}
