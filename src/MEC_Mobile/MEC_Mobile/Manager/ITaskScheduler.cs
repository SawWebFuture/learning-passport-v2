// ***********************************************************************
// <copyright file="ITaskScheduler.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    /// <summary>
    /// Interface Task Scheduler
    /// </summary>
    public interface ITaskScheduler
    {
        /// <summary>
        /// Set Repeating Scheduler
        /// </summary>
        void SetRepeatingScheduler();

        /// <summary>
        /// Sets the retry scheduler.
        /// </summary>
        void SetRetryScheduler();
    }
}
