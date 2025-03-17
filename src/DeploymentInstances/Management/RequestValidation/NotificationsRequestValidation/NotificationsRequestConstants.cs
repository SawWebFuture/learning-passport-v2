// ***********************************************************************
// <copyright file="NotificationsRequestConstants.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.RequestValidation.NotificationsRequestValidation
{
    /// <summary>
    /// Class NotificationsRequestConstants
    /// </summary>
    public class NotificationsRequestConstants
    {
        /// <summary>
        /// Common tenant name
        /// </summary>
        public const string CommonTenantName = "common";

        /// <summary>
        /// Tenant for the notifications tokens
        /// </summary>
        public const string NotificationsTokenTenant = "33e01921-4d64-4f8c-a055-5bdaffd5e33d";

        /// <summary>
        /// Notifications token Application Id
        /// </summary>
        public const string NotificationsTokenAppId = "9330128e-f0b1-4874-847b-ff650560cf58";

        /// <summary>
        /// Valid publisher setting name
        /// </summary>
        public const string ValidPublisherSettingName = "PublisherName";

        /// <summary>
        /// Valid product setting name
        /// </summary>
        public const string ValidProductSettingName = "ProductName";

        /// <summary>
        /// Signature query parameter value for the notifications request
        /// </summary>
        public const string NotificationsSignatureValue = "NotificationsSignature";
    }
}
