// ***********************************************************************
// <copyright file="IOTPServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface to user service
    /// </summary>
    public interface IOTPServiceInternal
    {
        /// <summary>
        /// Generate OTP for given payload.
        /// </summary>
        /// <param name="payload">Payload containg user contact for which OTP will be generated</param>
        /// <returns>OTP Generation response</returns>
        Task<OTPResponse> GenerateOtpAsync(OTPPayload payload);

        /// <summary>
        /// Validate the OTP submitted by the user.
        /// </summary>
        /// <param name="payload">Payload containing OTP and user contact info.</param>
        /// <returns>OTP Valdation response</returns>
        Task<OTPResponse> ValidateOtpAsync(OTPValidate payload);
    }
}
