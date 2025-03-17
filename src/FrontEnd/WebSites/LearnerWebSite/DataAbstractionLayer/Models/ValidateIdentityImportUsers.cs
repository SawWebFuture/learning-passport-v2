// ***********************************************************************
// <copyright file="ValidateIdentityImportUsers.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.DAL.Models
{
    /// <summary>
    /// Class ValidateIdentityImportUsers.
    /// </summary>
    public class ValidateIdentityImportUsers
    {
        /// <summary>
        /// Gets or sets the Message to Client.
        /// </summary>
        /// <value>The message to client.</value>
        public StringResult MessageToClient { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the status of identity provider validation for CSV is valid.
        /// </summary>
        /// <value><c>true</c> if all values for identity provider are valid; otherwise, <c>false</c>.</value>
        public bool IsValidIdp { get; set; }
    }
}