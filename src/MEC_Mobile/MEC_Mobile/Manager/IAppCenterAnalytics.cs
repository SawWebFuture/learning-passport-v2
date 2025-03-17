// ***********************************************************************
// <copyright file="IAppCenterAnalytics.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System;

    /// <summary>
    /// Defines the <see cref="IAppCenterAnalytics" />
    /// </summary>
    public interface IAppCenterAnalytics
    {
        /// <summary>
        /// The InitiateAppCenterSDK
        /// </summary>
        /// <param name="appid">The appid<see cref="string"/></param>
        void InitiateAppCenterSDK(string appid);

        /// <summary>
        /// The UnregisterUpdateManager
        /// </summary>
        void UnregisterUpdateManager();

        /// <summary>
        /// The RegisterUpdateManager
        /// </summary>
        /// <param name="appid">The appid<see cref="string"/></param>
        void RegisterUpdateManager(string appid);

        /// <summary>
        /// The TrackCustomException
        /// </summary>
        /// <param name="e">The e<see cref="Exception"/></param>
        void TrackCustomException(Exception e);
    }
}
