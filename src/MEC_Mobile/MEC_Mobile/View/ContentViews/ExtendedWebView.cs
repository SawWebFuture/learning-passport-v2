// ***********************************************************************
// <copyright file="ExtendedWebView.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.View.ContentViews
{
    using Xamarin.Forms;
    using Xamarin.Essentials;
    using System;

    /// <summary>
    /// ExtendedWebView class extending WebView class to render Question Content and Auto Size to content
    /// </summary>
    public class ExtendedWebView : WebView
    {
        public ExtendedWebView()
        {
            this.Navigating += this.ExtendedWebView_Navigating;
        }
        private void ExtendedWebView_Navigating(object sender, WebNavigatingEventArgs e)
        {
            try
            {
                // When the Question Content has hyperlinks, open link in new browser window
                // And set the View to go back to avoid rendering the Url inside the WebView itself
                if (e.Url.StartsWith("http"))
                {
                    Uri uri;
                    e.Cancel = true;
                    if (Uri.TryCreate(e.Url, UriKind.Absolute, out uri))
                    {
                        Launcher.OpenAsync(new Uri(uri.AbsoluteUri));
                    }
                }
            }
            catch (System.Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ExtendedWebView.ExtendedWebView_Navigating", ex);
            }
        }
    }
}
