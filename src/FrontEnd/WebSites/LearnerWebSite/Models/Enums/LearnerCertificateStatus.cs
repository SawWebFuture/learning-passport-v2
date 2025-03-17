// <copyright file="LearnerCertificateStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Enums
{
    /// <summary>
    /// Enum for Learn Certificate Status
    /// </summary>
    public enum CertificateGenerationStatus
    {
        /*                       STATE FLOW
         *                                
         *                                regen marked
         *     ------> NoActionNeeded -----------------> Regenerate <---
         *     |                                           |           |
         *     | success                     job starting  |           |        
         *     |                                           |           | on failure
         *      --------------- Generating <---------------            |
         *                            |                                |
         *                            --------------------------------- 
         *        
         */

        /// <summary>
        /// No action needed on certificate. Either certificate has not generated at all or it has been generated/regenerated sucessfully.
        /// </summary>
        NoActionNeeded = 0,

        /// <summary>
        /// Need to generate/regenerate the certificate
        /// </summary>
        Regenerate = 1,

        /// <summary>
        /// Generating/regenerating the certificate
        /// </summary>
        Generating = 2,
    }
}
