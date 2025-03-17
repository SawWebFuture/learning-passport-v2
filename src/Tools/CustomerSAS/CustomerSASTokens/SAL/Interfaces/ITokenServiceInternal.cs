// ***********************************************************************
// <copyright file="ITokenServiceInternal.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.SAL.Interfaces
{
    using System.Net.Http;

    /// <summary>
    /// Interface for Token Service
    /// </summary>
    public interface ITokenServiceInternal
    {
        /// <summary>
        /// Create customer tokens
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <returns>API response</returns>
        HttpResponseMessage CreateCustomerTokens(HttpRequestMessage request);

        /// <summary>
        /// Refresh customer tokens
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <returns>API response</returns>
        HttpResponseMessage RefreshCustomerTokens(HttpRequestMessage request);
    }
}