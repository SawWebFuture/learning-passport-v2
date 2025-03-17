// -----------------------------------------------------------------------
// <copyright file="OTPResponse.cs" company="Microsoft Corporation">
//     Copyright Microsoft. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class OTPResponse
    /// </summary>
    public class OTPResponse
    {
        /// <summary>
        /// Gets or sets the error message
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets success status
        /// </summary>
        public bool Success { get; set; }
    }
}
