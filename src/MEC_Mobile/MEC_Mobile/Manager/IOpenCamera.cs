// ***********************************************************************
// <copyright file="IOpenCamera.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using MEC_Mobile.Manager.ClientManager;

    /// <summary>
    /// Interface for Camera features.
    /// </summary>
    public interface IOpenCamera
    {
        /// <summary>
        /// The TakePicture
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.IsUserImageTakenForExamQuiz"/></param>
        void TakePicture(ClientConstants.IsUserImageTakenForExamQuiz callBack);
    }
}
