// ***********************************************************************
// <copyright file="IViewUpdateListener.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    /// <summary>
    /// Interface for ViewUpdateListener
    /// </summary>
    public interface IViewUpdateListener
    {
        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void NavigateViewHandling(string token);
    }
}
