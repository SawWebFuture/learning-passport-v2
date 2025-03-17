// ***********************************************************************
// <copyright file="PDFViewer.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.View.ContentViews
{
    using Xamarin.Forms;

    /// <summary>
    /// PDFViewer class extending WebView for displaying PDF.
    /// </summary>
    public class PDFViewer : WebView
    {
        /// <summary>
        /// The source property
        /// </summary>
        public static new readonly BindableProperty SourceProperty = BindableProperty.Create(
            propertyName: "Source",
            returnType: typeof(string),
            declaringType: typeof(PDFViewer),
            defaultValue: default(string));

        /// <summary>
        /// Initializes a new instance of the <see cref="PDFViewer"/> class.
        /// </summary>
        public PDFViewer()
        {
            this.Navigating += this.PDFViewer_Navigating;
        }

        /// <summary>
        /// Gets or sets the <see cref="T:Xamarin.Forms.WebViewSource" /> object that represents the location that this <see cref="T:Xamarin.Forms.WebView" /> object displays.
        /// </summary>
        public new string Source { get => (string)this.GetValue(SourceProperty); set => this.SetValue(SourceProperty, value); }

        /// <summary>
        /// The Navigating event handler
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The WebNavigatingEventArgs</param>
        private void PDFViewer_Navigating(object sender, WebNavigatingEventArgs e)
        {
            try
            {
                // log pdf errors (in app center) which are raised from viewer.js
                if (!string.IsNullOrEmpty(e.Url) && e.Url.StartsWith("https://sangamdummypage.html/?"))
                {
                    e.Cancel = true;
                    string url = System.Net.WebUtility.UrlDecode(e.Url);
                    string error = url.Substring(url.IndexOf("&Error=") + 1);
                    Manager.ErrorManager.ExceptionHandler.HandleException("Error In PDF: ", new System.Exception(error));
                }
            }
            catch (System.Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in PDFViewer.PDFViewer_Navigating", ex);
            }
        }
    }
}
