// ***********************************************************************
// <copyright file="ICustomClaimRule.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth
{
    /// <summary>
    /// An interface of ICustomClaimRule
    /// </summary>
    public interface ICustomClaimRule
    {
        /// <summary>
        /// Process claim based on the rule
        /// </summary>
        /// <param name="fedUser">Type of FederatedUserUpdate</param>
        /// <returns>boolean value</returns>
        bool ProcessRule(FederatedUserUpdate fedUser);
    }
}
