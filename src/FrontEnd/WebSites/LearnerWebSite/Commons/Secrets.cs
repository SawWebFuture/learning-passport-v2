// ***********************************************************************
// <copyright file="Secrets.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System.Security.Cryptography;

namespace Microsoft.Learning.Mlx.Commons
{
    /// <summary>
    /// Class Secrets.
    /// </summary>
    public static class Secrets
    {
        /// <summary>
        /// The database connection string
        /// </summary>
        private static string DatabaseConnectionString = string.Empty;

        /// <summary>
        /// The storage connection string
        /// </summary>
        private static string StorageConnectionString = string.Empty;

        /// <summary>
        /// The cache connection string, if distributed cache is getting used.
        /// </summary>
        private static string CacheConnectionString = string.Empty;

        /// <summary>
        /// The device connection string for IoT Hub, if device is an Edge device.
        /// </summary>
        private static string IotHubDeviceConnectionString = string.Empty;

        /// <summary>
        /// The x5t of the certificate used to sign token
        /// </summary>
        private static string CertificateThumbprint = string.Empty;

        /// <summary>
        /// The authentication client secret
        /// </summary>
        private static string AzureADAuthClientSecret = string.Empty;

        /// <summary>
        /// The web site user name
        /// </summary>
        private static string WebsiteUsername = string.Empty;

        /// <summary>
        /// The web site password
        /// </summary>
        private static string WebsitePassword = string.Empty;

        /// <summary>
        /// For the offline deployment, represents the connection string for the iot hub to which all edge devices are connected.
        /// </summary>
        private static string IotHubConnectionString = string.Empty;

        /// <summary>
        /// Assessments migration token.
        /// </summary>
        private static string AssessmentsMigrationToken = string.Empty;

        /// <summary>
        /// Symmetric AES encryption key used to encrypt the assessmens migration token.
        /// </summary>
        private static string AssessmentsMigrationEncryptionKey = string.Empty;

        /// <summary>
        /// Asymmetric public key of the media service token signing certificate
        /// </summary>
        private static RSA VideoCertificateRSAPublicKey = default;

        /// <summary>
        /// API Key of OpenAI
        /// </summary>
        private static string OpenAIAPIKey = string.Empty;

        /// <summary>
        /// Admin API Key of CognitiveSearch
        /// </summary>
        private static string CognitiveSearchAdminApiKey = string.Empty;

        /// <summary>
        /// Get database connection string
        /// </summary>
        /// <returns>database connection string</returns>
        public static string GetDatabaseConnectionString()
        {
            return DatabaseConnectionString;
        }

        /// <summary>
        /// Get Storage Account's connection string
        /// </summary>
        /// <returns>Storage Account's connection string</returns>
        public static string GetStorageConnectionString()
        {
            return StorageConnectionString;
        }

        /// <summary>
        /// Get value of x5t of certificate
        /// </summary>
        /// <returns>x5t value of certificate</returns>
        public static string GetCertificateThumbprint()
        {
            return CertificateThumbprint;
        }

        /// <summary>
        /// Get value of authentication client secret
        /// </summary>
        /// <returns>Authentication client secret</returns>
        public static string GetAzureADAuthClientSecret()
        {
            return AzureADAuthClientSecret;
        }

        /// <summary>
        /// Get secret for web site user name
        /// </summary>
        /// <returns>Web site user name</returns>
        public static string GetWebsiteUsername()
        {
            return WebsiteUsername;
        }

        /// <summary>
        /// Get secret for web site password
        /// </summary>
        /// <returns>Web site password</returns>
        public static string GetWebsitePassword()
        {
            return WebsitePassword;
        }

        /// <summary>
        /// Get secret for cache connection string.
        /// </summary>
        /// <returns>Web site password</returns>
        public static string GetCacheConnectionString()
        {
            return CacheConnectionString;
        }

        /// <summary>
        /// Get secret for IoT Hub - edge device connection string.
        /// </summary>
        /// <returns>Device connection string to IoT Hub</returns>
        public static string GetIotHubDeviceConnectionString()
        {
            return IotHubDeviceConnectionString;
        }

        /// <summary>
        /// Get connection string for IOT hub for the offline deployment.
        /// </summary>
        /// <returns>IOT hub connection string.</returns>
        public static string GetIotHubConnectionString()
        {
            return IotHubConnectionString;
        }

        /// <summary>
        /// Get token for assessments migration.
        /// </summary>
        /// <returns>Assessments miration token.</returns>
        public static string GetAssessmentsMigrationToken()
        {
            return AssessmentsMigrationToken;
        }

        /// <summary>
        /// Get assessments migration encryption key
        /// </summary>
        /// <returns>Encryption key used to sign the assessments migration token</returns>
        public static string GetAssessmentsMigrationEncryptionKey()
        {
            return AssessmentsMigrationEncryptionKey;
        }

        /// <summary>
        /// Gets the public key for the media service token signing certificate
        /// </summary>
        /// <returns>The RSA object containing the public key of the certificate (retrieved from key vault)</returns>
        public static RSA GetMediaServiceTokenSigningCertificatePublicKey()
        {
            return VideoCertificateRSAPublicKey;
        }

        /// <summary>
        /// Get API Key of OpenAI
        /// </summary>
        /// <returns>API Key of OpenAI</returns>
        public static string GetOpenAIAPIKey()
        {
            return OpenAIAPIKey;
        }

        /// <summary>
        /// Get the Admin API Key of CognitiveSearch
        /// </summary>
        /// <returns>Admin API Key of CognitiveSearch</returns>
        public static string GetCognitiveSearchAdminApiKey()
        {
            return CognitiveSearchAdminApiKey;
        }

        /// <summary>
        /// Set database connection string
        /// </summary>
        /// <param name="databaseConnectionString">Connection string of database</param>
        public static void SetDatabaseConnectionString(string databaseConnectionString)
        {
            DatabaseConnectionString = databaseConnectionString;
        }

        /// <summary>
        /// Set storage connection string
        /// </summary>
        /// <param name="storageConnectionString">The connection string of storage</param>
        public static void SetStorageConnectionString(string storageConnectionString)
        {
            StorageConnectionString = storageConnectionString;
        }

        /// <summary>
        /// Set cache connection string
        /// </summary>
        /// <param name="cacheConnectionString">The connection string of redis cache.</param>
        public static void SetCacheConnectionString(string cacheConnectionString)
        {
            CacheConnectionString = cacheConnectionString;
        }

        /// <summary>
        /// Set the value of x5t of certificate
        /// </summary>
        /// <param name="certificateThumbprint">x5t of certificate</param>
        public static void SetCertificateThumbprint(string certificateThumbprint)
        {
            CertificateThumbprint = certificateThumbprint;
        }

        /// <summary>
        /// Set the value of authentication client secret
        /// </summary>
        /// <param name="authClientSecret">Authentication client secret</param>
        public static void SetAzureADAuthClientSecret(string authClientSecret)
        {
            AzureADAuthClientSecret = authClientSecret;
        }

        /// <summary>
        /// Set the secret value for web site user name
        /// </summary>
        /// <param name="websiteUsername">Web site user name</param>
        public static void SetWebsiteUsername(string websiteUsername)
        {
            WebsiteUsername = websiteUsername;
        }

        /// <summary>
        /// Set the secret value for web site password
        /// </summary>
        /// <param name="websitePassword">Web site password</param>
        public static void SetWebsitePassword(string websitePassword)
        {
            WebsitePassword = websitePassword;
        }

        /// <summary>
        /// Set IoT hub edge device connection string.
        /// </summary>
        /// <param name="iotHubDeviceConnectionString">The IoT Hub - edge device connection string.</param>
        public static void SetIotHubDeviceConnectionString(string iotHubDeviceConnectionString)
        {
            IotHubDeviceConnectionString = iotHubDeviceConnectionString;
        }

        /// <summary>
        /// Sets connection string for IOT hub for the offline deployment.
        /// </summary>
        /// <param name="iotHubConnectionString">The IoT Hub connection string.</param>
        public static void SetIotHubConnectionString(string iotHubConnectionString)
        {
            IotHubConnectionString = iotHubConnectionString;
        }

        /// <summary>
        /// Set token for assessments migration.
        /// </summary>
        /// <param name="assessmentsMigrationString">Token for assessments migration.</param>
        public static void SetAssessmentsMigrationToken(string assessmentsMigrationString)
        {
            AssessmentsMigrationToken = assessmentsMigrationString;
        }

        /// <summary>
        /// Set key for AES encryption/ decryption for assessments migration.
        /// </summary>
        /// <param name="assessmentsMigrationEncryptionKeyString">Key for AES encryption/ decryption for assessments migration.</param>
        public static void SetAssessmentsMigrationEncryptionKey(string assessmentsMigrationEncryptionKeyString)
        {
            AssessmentsMigrationEncryptionKey = assessmentsMigrationEncryptionKeyString;
        }

        /// <summary>
        /// Set the public key for the media service token signing certificate
        /// </summary>
        public static void SetMediaServiceTokenSigningCertificatePublicKeyParameters(RSA rsaPublicKey)
        {
            VideoCertificateRSAPublicKey = rsaPublicKey;
        }

        /// <summary>
        /// Set the value of OpenAIAPIKey
        /// </summary>
        /// <param name="key">APIKey extracted from Key vault</param>
        public static void SetOpenAIAPIKey(string key)
        {             
            OpenAIAPIKey = key;
        }

        /// <summary>
        /// Set the value of CognitiveSearchAdminApiKey
        /// </summary>
        /// <param name="key">Admin API key of CognitiveSearch</param>
        public static void SetCognitiveSearchAdminApiKey(string key)
        {
            CognitiveSearchAdminApiKey = key;
        }
    }
}
