// -----------------------------------------------------------------------
// <copyright file="OTPValidate.cs" company="Microsoft Corporation">
//     Copyright Microsoft. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class OTPValidate
    /// </summary>
    public class OTPValidate
    {
        /// <summary>
        /// Gets or sets the Client Id
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the Phone number
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the One time password
        /// </summary>
        public string OTP { get; set; }
    }
}
