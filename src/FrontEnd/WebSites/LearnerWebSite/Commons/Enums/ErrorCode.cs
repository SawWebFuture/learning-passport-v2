// <copyright file="ErrorCode.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Enums
{
    /// <summary>
    /// Error codes.
    /// </summary>
    public enum ErrorCode
    {
        /// <summary>
        /// Api call's access token is invalid.
        /// </summary>
        Unauthorized = 0,

        /// <summary>
        /// Invalid request sent by the client.
        /// </summary>
        InvalidRequest = 1,

        /// <summary>
        /// Multiple errors occurred while processing the request.
        /// </summary>
        MultipleErrorsOccurred = 2,

        /// <summary>
        /// Api call lacks valid authorization claims
        /// </summary>
        AuthorizationPolicyEvaluationFailure = 3,

        /// <summary>
        /// Api call is forbidden, as the user doesn't have access to the specific resource.
        /// </summary>
        Forbidden = 4,

        /// <summary>
        /// Api call results into unknown error.
        /// </summary>
        InternalServerError = 5,

        /// <summary>
        /// Api call results into resource not found error.
        /// </summary>
        ResourseNotFound = 6,

        /// <summary>
        /// Api call results into conflicting error error(ex: unique constraint error).
        /// </summary>
        Conflict = 7,

        /// <summary>
        /// Api call results into unsupported file format/content.
        /// </summary>
        UnsupportedFileType = 8
    }
}
