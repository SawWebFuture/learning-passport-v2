// ***********************************************************************
// <copyright file="ITrackEventListener.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Listener for tracking page view and page duration events.
    /// </summary>
    internal interface ITrackEventListener
    {
        /// <summary>
        /// Tracks the page visit.
        /// </summary>
        /// <param name="pageVisitDurationInMilliseconds">The page visit duration in milliseconds.</param>
        void TrackPageVisit(double pageVisitDurationInMilliseconds = 0);
    }
}
