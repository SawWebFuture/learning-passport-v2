// ***********************************************************************
// <copyright file="SwaggerConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Swagger
{
    /// <summary>
    /// Class SwaggerConstants
    /// </summary>
    public class SwaggerConstants
    {
        /// <summary>
        /// Swagger document name
        /// </summary>
        public const string DocName = "v{0}";

        /// <summary>
        /// Swagger document title
        /// </summary>
        public const string DocTitle = "Community Training REST APIs v{0}";

        /// <summary>
        /// Swagger document description
        /// </summary>
        public const string DocDescription = "Documentation for REST APIs (Version:{0}) of Community Training. <br><br> " +
            "Note: Bearer Token is required..... Authenticate the token by clicking on the \"Authorize\" button or on the Lock icon. <br>";

        /// <summary>
        /// Comments file path
        /// </summary>
        public const string CommentsFilePath = "{0}\\MlxLearningWebsite.xml";

        /// <summary>
        /// Authorization header description
        /// </summary>
        public const string AuthorizationHeaderDescription = "Authorization by Bearer Token. Should either be a user token (Allowed roles: {0}) or a token generated using Service-to-service authentication";

        /// <summary>
        /// Authorization header description
        /// </summary>
        public const string SwaggerAuthorizationHeaderDescription = "Authorization by Bearer Token.  <br><br>" +
            "To generate Authorization token, please refer below link: <br><br>" +
            "https://learn.microsoft.com/en-us/azure/industry/training-services/microsoft-community-training/rest-api-management/api-documentation#api-authentication <br   br>" +
            "Value should have prefix Bearer space then access token <br>" +
            "Eg: [Bearer \\<access token \\>] <br>";
        
        /// <summary>
        /// All user types allowed
        /// </summary>
        public const string AllUserTypesAllowed = "All user roles";

        /// <summary>
        /// Unauthenticated request
        /// </summary>
        public const string UnauthenticatedRequest = "Request is not authenticated";

        /// <summary>
        /// Request permissions missing
        /// </summary>
        public const string RequestPermissionsMissing = "The requestor should have one of the following roles: {0}";
    }
}
