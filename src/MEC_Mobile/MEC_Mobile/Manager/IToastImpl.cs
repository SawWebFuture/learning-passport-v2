// ***********************************************************************
// <copyright file="IToastImpl.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    /// <summary>
    /// Defines the <see cref="IToastImpl" />
    /// </summary>
    public interface IToastImpl
    {
        /// <summary>
        /// The ShowToast
        /// </summary>
        /// <param name="toastString">The toastString<see cref="string"/></param>
        /// <param name="showLong">The showLong<see cref="bool"/></param>
        void ShowToast(string toastString, bool showLong = false);
    }
}
