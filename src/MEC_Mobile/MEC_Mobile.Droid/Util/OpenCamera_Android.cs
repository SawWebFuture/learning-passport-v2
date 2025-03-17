// ***********************************************************************
// <copyright file="OpenCamera_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.OpenCamera_Android))]
namespace MEC_Mobile.Droid.Util
{
    using Android.Content;
    using Android.Content.PM;
    using Android.Util;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;

    /// <summary>
    /// Defines the <see cref="OpenCamera_Android" />
    /// </summary>
    internal class OpenCamera_Android : IOpenCamera
    {
        /// <summary>
        /// The context
        /// </summary>
        private readonly Context context = Android.App.Application.Context;

        /// <summary>
        /// The orientations
        /// </summary>
        private static readonly SparseIntArray ORIENTATIONS = new SparseIntArray();

        /// <summary>
        /// Takes the picture.
        /// </summary>
        /// <param name="callBack">The callBack<see cref="ClientConstants.IsUserImageTakenForExamQuiz"/></param>
        public void TakePicture(ClientConstants.IsUserImageTakenForExamQuiz callBack)
        {
            if (this.CheckCameraHardware())
            {
                Camera2ApiNewVersionSupport camera2ApiNewVersionSupport = new Camera2ApiNewVersionSupport(this.context, callBack);
                camera2ApiNewVersionSupport.TakePicture();
            }
        }

        /// <summary>
        /// Checks the camera hardware.
        /// </summary>
        /// <returns></returns>
        private bool CheckCameraHardware()
        {
            if (this.context.PackageManager.HasSystemFeature(PackageManager.FeatureCamera))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
