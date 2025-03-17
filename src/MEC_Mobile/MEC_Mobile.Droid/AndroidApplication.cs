// ***********************************************************************
// <copyright file="AndroidApplication.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Droid
{
    using Android.App;
    using Android.Runtime;
    using MEC_Mobile.Droid.Util;
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="AndroidApplication" />
    /// </summary>
    [Application]
    public class AndroidApplication : Application
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AndroidApplication"/> class.
        /// </summary>
        /// <param name="javaReference"></param>
        /// <param name="transfer"></param>
        public AndroidApplication(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        /// <summary>
        /// The OnCreate
        /// </summary>
        public override void OnCreate()
        {
            base.OnCreate();

            // To handle any unhandled exceptions
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            // To handle any unhandled exceptions inside async tasks
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        }

        /// <summary>
        /// Called when [unobserved task exception].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="unobservedTaskExceptionEventArgs">The <see cref="UnobservedTaskExceptionEventArgs"/> instance containing the event data.</param>
        private static void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs unobservedTaskExceptionEventArgs)
        {
            try
            {
                Exception newExc = new Exception("OnUnobservedTaskException", unobservedTaskExceptionEventArgs.Exception);
                AppCenterSDK_Android.Instance.TrackCustomException(newExc);
            }
            catch (Exception)
            {
                // ignore exception while logging.
            }
        }

        /// <summary>
        /// Called when [unhandled exception].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="unhandledExceptionEventArgs">The <see cref="UnhandledExceptionEventArgs"/> instance containing the event data.</param>
        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs unhandledExceptionEventArgs)
        {
            try
            {
                Exception newExc = new Exception("OnUnhandledException", unhandledExceptionEventArgs.ExceptionObject as Exception);
                AppCenterSDK_Android.Instance.TrackCustomException(newExc);
            }
            catch (Exception)
            {
                // ignore exception while logging.
            }
        }
    }
}