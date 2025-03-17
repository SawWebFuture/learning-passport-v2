// ***********************************************************************
// <copyright file="DBManagerError.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ErrorManager
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;

    /// <summary>
    /// Defines the <see cref="DBManagerError" />
    /// </summary>
    internal class DBManagerError : Exception
    {
        /// <summary>
        /// Defines the DATABASE_OPERATION_FAILURE
        /// </summary>
        public static readonly string DATABASE_OPERATION_FAILURE = AppResource.DatabaseOperationFailure;

        /// <summary>
        /// Initializes a new instance of the <see cref="DBManagerError"/> class.
        /// </summary>
        /// <param name="message">The message<see cref="string"/></param>
        public DBManagerError(string message) : base(message)
        {
            AppCenterAnalyticsTracking.TrackAppException(this, false);
            AppCenterAppTracking.TrackCustomException(this);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DBManagerError"/> class.
        /// </summary>
        /// <param name="message">The message<see cref="string"/></param>
        /// <param name="innerException">The innerException<see cref="Exception"/></param>
        public DBManagerError(string message, Exception innerException) : base(message, innerException ?? new Exception(message))
        {
            AppCenterAnalyticsTracking.TrackAppException(this, false);
            AppCenterAppTracking.TrackCustomException(this);
        }

        /// <summary>
        /// The ToString
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public
        override string ToString()
        {
            return "DBManagerError: " + this.Message;
        }

        /// <summary>
        /// The getErrorText
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public string getErrorText()
        {
            string ErrorText = DATABASE_OPERATION_FAILURE;

            return ErrorText;
        }
    }
}
