//-------------------------------------------------------------------------------------
// <copyright file="CertificateHealth.cs" company="Microsoft Corporation">           
//     (c) © Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace Management.Health
{
    using Newtonsoft.Json;

    /// <summary>
    /// Health attribute Model for certificate
    /// </summary>
    public class CertificateHealth
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateHealth"/> class with default values for thread timeout.
        /// </summary>
        /// <param name="expiryDate">expiry date</param>
        /// <param name="errorString">error string</param>
        /// <param name="responseTime">response time in milliseconds</param>
        public CertificateHealth(string expiryDate, string errorString, double responseTime)
        {
            this.ExpiryDate = expiryDate;
            this.Error = errorString;
            this.ResponseTimeInMillis = responseTime;
        }

        /// <summary>
        /// Gets or sets the expiry date of the certificate
        /// </summary>
        public string ExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the error received to get certificate information
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the time taken to get certificate expiry date in milliseconds
        /// </summary>
        public double ResponseTimeInMillis { get; set; }
    }
}