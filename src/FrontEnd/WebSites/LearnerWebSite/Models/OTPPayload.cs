// -----------------------------------------------------------------------
// <copyright file="OTPPayload.cs" company="Microsoft Corporation">
//     Copyright Microsoft. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class payload
    /// </summary>
    public class OTPPayload
    {
        /// <summary>
        /// Gets or sets the country code
        /// </summary>
        public string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the Mobile number
        /// </summary>
        public string MobileNumber { get; set; }

        /// <summary>
        /// Gets or sets the client id
        /// </summary>
        public string ClientId { get; set; }
    }
}
