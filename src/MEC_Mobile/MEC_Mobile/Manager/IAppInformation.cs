// ***********************************************************************
// <copyright file="IAppInformation.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System.Threading.Tasks;

    /// <summary>
    /// Fetches the App Information
    /// </summary>
    public interface IAppInformation
    {
        /// <summary>
        /// The GetVersionNumber
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        string GetVersionNumber();

        /// <summary>
        /// The CheckUpdate
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        Task<bool> CheckUpdate();

        /// <summary>
        /// The IsAnimationsEnabled
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        bool IsAnimationsEnabled();

        /// <summary>
        /// The ExitApp
        /// </summary>
        /// <returns>The <see cref="void"/></returns>
        void ExitApp();
    }
}
