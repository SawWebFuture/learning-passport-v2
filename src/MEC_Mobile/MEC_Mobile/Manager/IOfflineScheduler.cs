// ***********************************************************************
// <copyright file="IOfflineScheduler.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    /// <summary>
    /// Interface for Offline Scheduler
    /// </summary>
    public interface IOfflineScheduler
    {
        /// <summary>
        /// Job scheduler for offline.
        /// </summary>
        void OfflineJobScheduler();
    }
}
