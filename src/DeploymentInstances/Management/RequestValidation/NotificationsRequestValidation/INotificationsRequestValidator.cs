// ***********************************************************************
// <copyright file="INotificationsRequestValidator.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation.NotificationsRequestValidation
{
    using System.Threading.Tasks;
    using Management.Models.Notifications;

    /// <summary>
    /// Interface INotificationsRequestValidator
    /// </summary>
    public interface INotificationsRequestValidator
    {
        /// <summary>
        /// Check token validity
        /// </summary>
        /// <param name="token">Request token</param>
        /// <returns>Boolean value defining whether the token is valid</returns>
        Task<bool> IsTokenValid(string token);

        /// <summary>
        /// Validate request signature
        /// </summary>
        /// <param name="signature">Request signature</param>
        /// <returns>Boolean value defining whether the signature is valid</returns>
        bool IsSignatureValid(string signature);

        /// <summary>
        /// Validate application plan
        /// </summary>
        /// <param name="applicationPlan">Application plan</param>
        /// <returns>Boolean value defining whether the application plan is valid</returns>
        bool IsApplicationPlanValid(ApplicationPlan applicationPlan);
    }
}
