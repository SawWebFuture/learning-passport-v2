// ***********************************************************************
// <copyright file="IdentityType.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Deployment
{
    /// <summary>
    /// Enum Identity type
    /// </summary>
    public enum IdentityType
    {
        /// <summary>
        /// Phone identity type
        /// </summary>
        Phone,

        /// <summary>
        /// Azure Active Directory Identity type
        /// </summary>
        AzureAD,

        /// <summary>
        /// Azure Active Directory B2C Identity type
        /// </summary>
        AzureADB2C
    }
}
