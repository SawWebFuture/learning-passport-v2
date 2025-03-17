// ***********************************************************************
// <copyright file="IAppCenterAnalyticsService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System;

    /// <summary>
    /// Defines the <see cref="IAppCenterAnalyticsService" />
    /// </summary>
    public interface IAppCenterAnalyticsService
    {
        /// <summary>
        /// The TrackAppScreen
        /// </summary>
        /// <param name="PageNameToTrack">The PageNameToTrack<see cref="string"/></param>
        void TrackAppScreen(string PageNameToTrack);

        /// <summary>
        /// The TrackAppEvent
        /// </summary>
        /// <param name="GAEventCategory">The GAEventCategory<see cref="string"/></param>
        /// <param name="EventToTrack">The EventToTrack<see cref="string"/></param>
        /// <param name="EventLabel">The EventLabel<see cref="string"/></param>
        void TrackAppEvent(string GAEventCategory, string EventToTrack, string EventLabel);

        /// <summary>
        /// The TrackAppException
        /// </summary>
        /// <param name="e">The e<see cref="Exception"/></param>
        /// <param name="isFatalException">The isFatalException<see cref="bool"/></param>
        void TrackAppException(Exception e, bool isFatalException);
    }
}
