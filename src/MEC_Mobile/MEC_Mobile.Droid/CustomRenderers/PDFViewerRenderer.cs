// ***********************************************************************
// <copyright file="PDFViewerRenderer.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[assembly: Xamarin.Forms.ExportRenderer(typeof(MEC_Mobile.View.ContentViews.PDFViewer), typeof(MEC_Mobile.Droid.CustomRenderers.PDFViewerRenderer))]
namespace MEC_Mobile.Droid.CustomRenderers
{
    using System;
    using Android.App;
    using Android.Content;
    using Android.Runtime;
    using Android.Webkit;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Droid.Util;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.View.ContentViews;   
    using Xamarin.Forms.Platform.Android;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// WebViewRenderer for displaying inline PDF
    /// </summary>
    public class PDFViewerRenderer : WebViewRenderer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PDFViewerRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        public PDFViewerRenderer(Context context) : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PDFViewerRenderer"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <param name="javaReference">The javaReference<see cref="IntPtr"/></param>
        /// <param name="transfer">The transfer<see cref="JniHandleOwnership"/></param>
        public PDFViewerRenderer(Context context, IntPtr javaReference, JniHandleOwnership transfer) : base(context)
        {
        }

        /// <summary>
        /// Raises the <see cref="E:ElementChanged" /> event.
        /// </summary>
        /// <param name="e">The <see cref="ElementChangedEventArgs{WebView}"/> instance containing the event data.</param>
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.WebView> e)
        {
            base.OnElementChanged(e);
            if (e.NewElement != null)
            {
                PDFViewer pdfViewer = this.Element as PDFViewer;

                this.Control.Settings.AllowUniversalAccessFromFileURLs = true;
                this.Control.Settings.JavaScriptEnabled = true;
                this.Control.Settings.AllowFileAccess = true;
                this.Control.Settings.DomStorageEnabled = true;
                this.Control.Settings.SetSupportZoom(true);
                this.Control.Settings.BuiltInZoomControls = true;
                this.Control.Settings.DisplayZoomControls = false;

                this.Control.SetWebViewClient(new ExtendedWebViewClient(this));

                if (pdfViewer != null && pdfViewer.Source != null)
                {
                    string filename = UtilityHelper.GetFilename(pdfViewer.Source);
                    string pdfSource = System.Net.WebUtility.UrlEncode(pdfViewer.Source);
                    object enumFileType = null;
                    if (!string.IsNullOrEmpty(filename) && filename.Contains("."))
                    {
                        string fileTypeSubpart = filename.Substring(filename.LastIndexOf(".") + 1);
                        enumFileType = UtilityHelper.ParseFileTypeEnum(fileTypeSubpart);
                    }

                    if (enumFileType != null)
                    {
                        FileType fileType = ((FileType)enumFileType);
                        if (fileType == FileType.pdf)
                        {
                            if (!pdfViewer.Source.StartsWith("http"))
                            {
                                pdfSource = string.Format("{0}{1}", "file://", pdfViewer.Source);
                            }

                            this.Control.LoadUrl(string.Format(DroidConstants.PdfJsFilePath, pdfSource));
                        }
                        else if (fileType == FileType.html)
                        {
                            if (!pdfViewer.Source.StartsWith("http"))
                            {
                                pdfSource = string.Format("{0}{1}", "file://", pdfViewer.Source);
                                this.Control.LoadUrl(pdfSource);
                            }
                            else
                            {
                                this.Control.LoadUrl(pdfViewer.Source);
                            }
                        }
                        else if (fileType == FileType.doc || fileType == FileType.docx || fileType == FileType.ppt || fileType == FileType.pptx || fileType == FileType.xls || fileType == FileType.xlsx)
                        {
                            this.Control.LoadUrl(string.Format(DroidConstants.OfficeFilesPath, pdfSource));
                        }
                    }
                    else
                    {
                        this.Control.LoadUrl(pdfViewer.Source);
                    }
                }
            }
        }

        /// <summary>
        /// Custom Forms WebView Client to handle links inside webview.
        /// </summary>
        private class ExtendedWebViewClient : FormsWebViewClient
        {

            /// <summary>
            /// Initializes a new instance of the <see cref="ExtendedWebViewClient"/> class
            /// </summary>
            /// <param name="webView">The ExtendedWebView instance to which the Client will be bound to</param>
            public ExtendedWebViewClient(PDFViewerRenderer webViewRender) : base(webViewRender)
            {
            }

            /// <summary>
            /// ShouldOverrideUrlLoading  is called when we click on the link in the webview.
            /// </summary>
            /// <param name="view">Android WebView</param>
            /// <param name="request">The Content to be rendered in the WebView</param>
            /// <returns>true if the url should be overridden, otherwise false. </returns>
            public override bool ShouldOverrideUrlLoading(Android.Webkit.WebView view, Android.Webkit.IWebResourceRequest request)
            {
                try
                {
                    string url = request.Url.ToString();
                    if (URLUtil.IsNetworkUrl(url))
                    {
                        return false;
                    }

                    // try to start default browser intent
                    Intent intent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse(url));
                    MainActivity.Instance.StartActivity(intent);
                    return true;
                }
                catch (Android.Content.ActivityNotFoundException)
                {
                    AlertDialog.Builder dialog = new AlertDialog.Builder(MainActivity.Instance);
                    AlertDialog alert = dialog.Create();
                    alert.SetCancelable(false);
                    alert.SetTitle(AppResource.ErrorTitle);
                    alert.SetMessage(AppResource.NoAppToOpenFileMsg);
                    alert.SetButton(AppResource.OKTitle, (c, ev) =>
                    {
                    });
                    alert.Show();
                    return true;
                }
                catch (Exception ex)
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                    return true;
                }
            }
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}
