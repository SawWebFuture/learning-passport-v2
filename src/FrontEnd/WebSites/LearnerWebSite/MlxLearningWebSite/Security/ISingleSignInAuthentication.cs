// ***********************************************************************
// <copyright file="ISingleSignInAuthentication.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Security
{
    using Microsoft.Learning.Mlx.SAL.Models;

    /// <summary>
    /// An interface that defines necessary members for Single Sign-On 
    /// </summary>
    public interface ISingleSignInAuthentication
    {
        /// <summary>
        /// Persists user claim data to Learner entity class
        /// </summary>
        /// <returns>Returns user details</returns>
        User SignedUserClaim();
    }
}
