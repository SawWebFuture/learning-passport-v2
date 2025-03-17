//-------------------------------------------------------------------------------------
// <copyright file="CertificateHealth.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Health attribute Model for certificate
    /// </summary>
    public class CertificateHealth
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateHealth"/> class with default values for thread timeout.
        /// </summary>
        /// <param name="errorString">error string</param>
        /// <param name="responseTime">response time in milliseconds</param>
        /// <param name="databaseCertExpiryDate">The expiry date of the datebase certificate</param>
        /// <param name="databaseCertThumbprint">The thumbprint of the certificate version present in the database</param>
        /// <param name="keyvaultCertExpiryDate">The expiry date of the latest certificate in keyvault</param>
        /// <param name="keyvaultCertThumbprint">The thumbprint of the latest certificate version present in the keyvault</param>
        /// <param name="contentKeyPolicyCertThumbprint">Latest video lesson access policy thumbprint</param>
        public CertificateHealth(string errorString, double responseTime, string databaseCertExpiryDate, string databaseCertThumbprint, string keyvaultCertExpiryDate, string keyvaultCertThumbprint, string contentKeyPolicyCertThumbprint)
        {
            this.Error = errorString;
            this.ResponseTimeInMillis = responseTime;
            this.DatabaseCertExpiryDate = databaseCertExpiryDate;
            this.DatabaseCertThumbprint = databaseCertThumbprint;
            this.KeyvaultCertExpiryDate = keyvaultCertExpiryDate;
            this.KeyvaultCertThumbprint = keyvaultCertThumbprint;
            this.ContentKeyPolicyCertThumbprint = contentKeyPolicyCertThumbprint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateHealth"/> class with default values.
        /// </summary>
        public CertificateHealth()
        {
        }

        /// <summary>
        /// Gets or sets the error received to get certificate information
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the time taken to get certificate expiry date in milliseconds
        /// </summary>
        public double ResponseTimeInMillis { get; set; }

        /// <summary>
        /// Gets or sets the expiry date of the datebase certificate
        /// </summary>
        public string DatabaseCertExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the thumbprint of the certificate version present in the database.
        /// </summary>
        public string DatabaseCertThumbprint { get; set; }

        /// <summary>
        /// Gets or sets the expiry date of the latest certificate in keyvault
        /// </summary>
        public string KeyvaultCertExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the thumbprint of the latest certificate version present in the keyvault.
        /// </summary>
        public string KeyvaultCertThumbprint { get; set; }

        /// <summary>
        /// Gets or sets the thumbprint of the certificate associated with the latest content key policy.
        /// </summary>
        public string ContentKeyPolicyCertThumbprint { get; set; }
    }
}