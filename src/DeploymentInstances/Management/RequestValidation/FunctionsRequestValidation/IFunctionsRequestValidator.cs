// ***********************************************************************
// <copyright file="IFunctionsRequestValidator.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation.FunctionsRequestValidation
{
    using System.Threading.Tasks;

    /// <summary>
    /// Interface IFunctionsRequestValidator for validating the request from Azure functions
    /// </summary>
    public interface IFunctionsRequestValidator
    {
        /// <summary>
        /// Check token validity
        /// </summary>
        /// <param name="token">Input token</param>
        /// <param name="tenantId">Tenant ID</param>
        /// <param name="objectId">Object ID</param>
        /// <returns>Boolean value defining whether the token is valid</returns>
        Task<bool> IsTokenValid(string token, string tenantId, string objectId);
    }
}
