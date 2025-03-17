using System;
using Xamarin.Forms.Platform.UWP;
using MEC_Mobile.View.ContentViews;
using MEC.UWP.CustomRenderers;
using Windows.UI.Xaml.Controls;
using System.Diagnostics;
using Windows.UI.ViewManagement;
using System.ComponentModel;
using System.IO;

[assembly: ExportRenderer(typeof(JSEnabledWebView), typeof(CustomWebViewRenderer_UWP))]
namespace MEC.UWP.CustomRenderers {
    public class CustomWebViewRenderer_UWP : ViewRenderer<JSEnabledWebView, WebView> {

        const string JavascriptFunction = "function invokeCSharpAction(data) { window.external.notify(data); }";
        const string actionScriptFunction = "function invokeCSharpActionUpdate(data){ window.external.notify(data); }";
        bool fullScreenStatus = false;
        JSEnabledWebView jSEnabledWebView = null;
        protected override void OnElementChanged(ElementChangedEventArgs<JSEnabledWebView> e)
        {
            base.OnElementChanged(e);
            if (Control == null)
            {
                // Need to catch null exception which occurs when back button is pressed.
                // Ideally, this page should close and control should go back to LessonDetailsView
                try
                {
                    SetNativeControl(new WebView());
                    if (e.NewElement.Source != null)
                    {
                        Control.NavigateToString(e.NewElement.Source);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Webview Error: " + ex.Message);
                }
            }
            if (e.OldElement != null)
            {
                Control.NavigationCompleted -= OnWebViewNavigationCompleted;                
                Control.ScriptNotify -= OnWebViewScriptNotify;
            }
            if (e.NewElement != null)
            {
                Control.NavigationCompleted += OnWebViewNavigationCompleted;                
                Control.ScriptNotify += OnWebViewScriptNotify;
                e.NewElement.PropertyChanged += Element_PropertyChanged;              
                // For PDF files, Element.Source = null
                if (e.NewElement.Source != null)
                {
                    jSEnabledWebView = (JSEnabledWebView)e.NewElement;                    
                }
            }
        }

        
        private void Element_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Equals("secureToken"))
            {
                JSEnabledWebView jSEnabledWebView = (JSEnabledWebView)sender;               
            }
        }

        private void loadVideoSource(JSEnabledWebView jSEnabledWebView)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(async () => {
            if (Control != null)
            {
                // MOBILENOTREADY - QUIZ ENABLED VIDEO
                if (jSEnabledWebView.playURL.Contains("getrin"))
                {                   
                    await Control.InvokeScriptAsync("showRinBlock", null);
                }
                else
                {
                    //lessonId = id;
                    string token = null;
                    if (jSEnabledWebView.secureToken != null)
                    {
                        token = "Bearer=" + jSEnabledWebView.secureToken;
                    }
                        string[] functionInvokeStr = { jSEnabledWebView.playURL , jSEnabledWebView.typeOfVideo, jSEnabledWebView.heightOfVideo, jSEnabledWebView.posterUri, jSEnabledWebView.protectionType, token};
                        await Control.InvokeScriptAsync("ampSetPlayerSrc", functionInvokeStr);                       
                    }
                }
            });
        }        
        async void OnWebViewNavigationCompleted(WebView sender, WebViewNavigationCompletedEventArgs args)
        {
            Control.ContainsFullScreenElementChanged += webView_ContainsFullScreenElementChanged;

            if (args.IsSuccess)
            {
                if (jSEnabledWebView != null && jSEnabledWebView.Source != null)
                {
                    await Control.InvokeScriptAsync("eval", new[] { JavascriptFunction });
                    await Control.InvokeScriptAsync("eval", new[] { actionScriptFunction });
                    loadVideoSource(jSEnabledWebView);                    
                }                
            }
        }

        private void webView_ContainsFullScreenElementChanged(WebView sender, object args)
        {
            fullScreenStatus = !fullScreenStatus;
            try
            {
                if (fullScreenStatus)
                {
                    //ApplicationView.GetForCurrentView().TryEnterFullScreenMode();
                    Element.InvokeAction(MEC_Mobile.Helpers.StringConstants.VideoFullScreen);
                }
                else
                {
                    ApplicationView.GetForCurrentView().ExitFullScreenMode();
                    Element.InvokeAction(MEC_Mobile.Helpers.StringConstants.VideoExitFullScreen);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("FullScreenException: " + ex.Message);
            }
        }
        void OnWebViewScriptNotify(object sender, NotifyEventArgs args)
        {
            try
            {
                if (args != null && args.Value != null) {
                    if (args.Value.Equals("replay"))
                    {
                        loadVideoSource(jSEnabledWebView);
                    }
                    else if (args.Value.Equals("update"))
                    {
                        updateCourseModuleStatus();
                    }
                    else
                    {
                        Element.InvokeAction(args.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ScriptNotify: " + ex.InnerException);
            }
        }       

        public void updateCourseModuleStatus()
        {
            if (jSEnabledWebView != null)
            {
                jSEnabledWebView.InvokeOnVideoCompletedAction();
            }

        }
        protected override void Dispose(bool disposing)
        {
            jSEnabledWebView = null;
            Control.Refresh();
            base.Dispose(disposing);
        }
    }
}
