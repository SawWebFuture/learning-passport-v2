// ***********************************************************************
// <copyright file="ToastImpl.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.ToastImpl))]
namespace MEC_Mobile.Droid.Util
{
    using Android.Widget;
    using MEC_Mobile.Manager;

    /// <summary>
    /// Toast Implementation
    /// </summary>
    internal class ToastImpl : IToastImpl
    {
        /// <summary>
        /// Shows the toast for short duration.
        /// </summary>
        /// <param name="toastString">The toast string.</param>
        /// <param name="showLong">The showLong<see cref="T:System.Boolean" /></param>
        public void ShowToast(string toastString, bool showLong = false)
        {
            ToastLength length = ToastLength.Short;
            if (showLong)
            {
                length = ToastLength.Long;
            }

            Toast.MakeText(Android.App.Application.Context, toastString, length).Show();
        }
    }
}
