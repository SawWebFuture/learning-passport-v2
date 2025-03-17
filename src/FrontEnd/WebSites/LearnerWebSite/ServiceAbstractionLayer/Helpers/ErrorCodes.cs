// ***********************************************************************
// <copyright file="ErrorCodes.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Class Error Codes.
    /// </summary>
    public static class ErrorCodes
    {
        /// <summary>
        /// The generic error message
        /// </summary>
        public const string GenericErrorMessage = "Opeartion Failed. If this is unexpected, please contact system administrator.";

        /// <summary>
        /// The s error strings
        /// </summary>
        private static string[] errorStrings = new string[]
                                                            {
                                                                /* 60000 */ LocResources.GlobalResource.Serv_Impl_EditCourse_AccessDenied, 
                                                                /* 60001 */ LocResources.GlobalResource.Serv_ErCode_ErString1, 
                                                                /* 60002 */ LocResources.GlobalResource.Serv_ErCode_ErString2, 
                                                                /* 60003 */ LocResources.GlobalResource.Serv_ErCode_ErString3,
                                                                /* 60004 */ LocResources.GlobalResource.Serv_ErCode_ErString4,
                                                                /* 60005 */ LocResources.GlobalResource.Serv_ErCode_ErString5
                                                            };

        /// <summary>
        /// Initializes static members of the <see cref="ErrorCodes"/> class.
        /// </summary>
        static ErrorCodes()
        {
            var s_institutionTypeNames = Commons.Constants.InstitutionTypeNames.Split(',').Select(s => s.Trim()).ToArray();
            errorStrings[2] = string.Format(errorStrings[2], s_institutionTypeNames[5], s_institutionTypeNames[5]);
            errorStrings[3] = string.Format(errorStrings[3], s_institutionTypeNames[5], s_institutionTypeNames[5]);
            errorStrings[5] = string.Format(errorStrings[5], s_institutionTypeNames[5]);
            Errors = new Dictionary<int, string>(errorStrings.Length);
            var errorId = 60000;
            foreach (var errorString in errorStrings)
            {
                Errors.Add(errorId++, errorString);
            }
        }

        /// <summary>
        /// Gets or sets the errors.
        /// </summary>
        /// <value>The errors.</value>
        [ExcludeFromCodeCoverage]
        public static Dictionary<int, string> Errors { get; set; }

        /// <summary>
        /// Gets the custom error message.
        /// </summary>
        /// <param name="ex">The ex.</param>
        /// <param name="errorPrefix">The error prefix.</param>
        /// <returns>System String.</returns>
        public static string GetCustomErrorMessage(Exception ex, string errorPrefix = "")
        {
            if (ex.InnerException != null && ex.InnerException is SqlException)
            {
                // todo: narend: Find better way to get error id from sproc.
                var match = Regex.Match(((SqlException)ex.InnerException).Message, "Error (\\d+)");
                string errorMessage = (match.Success && Errors.TryGetValue(Convert.ToInt32(match.Groups[1].Value), out errorMessage)) ? errorMessage : ((SqlException)ex.InnerException).Message;
                return errorPrefix + " " + errorMessage;
            }

            return errorPrefix;
        }
    }
}