// ***********************************************************************
// <copyright file="ExceptionHandler.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ErrorManager
{
    using System;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Defines the <see cref="ExceptionHandler" />
    /// </summary>
    internal static class ExceptionHandler
    {
        /// <summary>
        /// Handles the exception.
        /// </summary>
        /// <param name="ex">The exception instance.</param>
        public static void HandleException(Exception ex)
        {
            LogError(ex);
        }

        /// <summary>
        /// Handles the exception.
        /// </summary>
        /// <param name="customMessage">The custom message.</param>
        /// <param name="ex">The ex.</param>
        public static void HandleException(string customMessage, Exception ex)
        {
            Exception exception = ex;
            if (!string.IsNullOrEmpty(customMessage))
            {
                //// create exception with custom message and actual stack trace.
                exception = new Exception(customMessage + " " + ex?.Message + "\n" + ex?.StackTrace, ex);
            }

            LogError(exception);
        }

        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="e">The exception instance.</param>
        public static void LogError(Exception e)
        {
            AppCenterAnalyticsTracking.TrackAppException(e, false);
            AppCenterAppTracking.TrackCustomException(e);
        }
    }
}
