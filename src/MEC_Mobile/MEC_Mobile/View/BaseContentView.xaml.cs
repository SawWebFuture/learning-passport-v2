// ***********************************************************************
// <copyright file="BaseContentView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="BaseContentView" />
    /// </summary>
    public partial class BaseContentView : ContentPage
    {
        /// <summary>
        /// Defines the viewListener
        /// </summary>
        public IViewUpdateListener viewListener;

        /// <summary>
        /// Defines the callTime
        /// </summary>
        protected DateTime? callTime;

        /// <summary>
        /// Defines the DiffTime
        /// </summary>
        protected int DiffTime;

        /// <summary>
        /// Defines the pageVisitStartTime
        /// </summary>
        private DateTime pageVisitStartTime;

        /// <summary>
        /// Defines the trackEventListener
        /// </summary>
        private ITrackEventListener trackEventListener;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseContentView"/> class.
        /// </summary>
        public BaseContentView()
        {
            this.InitializeComponent();
            this.FlowDirection = StringConstants.FlexDirection;
            this.callTime = null;
        }

        /// <summary>
        /// The SetViewUpdateListener
        /// </summary>
        /// <param name="viewUpdateListener">The viewUpdateListener<see cref="IViewUpdateListener"/></param>
        public void SetViewUpdateListener(IViewUpdateListener viewUpdateListener)
        {
            this.viewListener = viewUpdateListener;
        }

        /// <summary>
        /// The DeleteUpdateListener
        /// </summary>
        /// <param name="viewUpdateListener">The viewUpdateListener<see cref="IViewUpdateListener"/></param>
        public void DeleteUpdateListener(IViewUpdateListener viewUpdateListener)
        {
            this.viewListener = null;
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (this.trackEventListener != null)
            {
                this.pageVisitStartTime = DateTime.UtcNow;
                this.trackEventListener.TrackPageVisit();   //// for every page which is implementing TrackEvent listener will call corresponding TrackPageVisit method and will log page view event.
            }
            DateTime CurrntTime = DateTime.Now;
            if (this.callTime != null)
                this.DiffTime = (CurrntTime - this.callTime.Value).Minutes;
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            if (this.trackEventListener != null)
            {
                double pageVisitDurationInMilliSeconds = (DateTime.UtcNow.Subtract(this.pageVisitStartTime)).TotalMilliseconds;
                this.trackEventListener.TrackPageVisit(pageVisitDurationInMilliSeconds);  //// for every page which is implementing TrackEvent listener will call corresponding TrackPageDuration method and will page duration view event.
                this.trackEventListener = null;
            }
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.BindingContext = null;
                this.Content = null;
            }
        }

        /// <summary>
        /// The SetTrackEventListener
        /// </summary>
        /// <param name="trackEventListener">The trackEventListener<see cref="ITrackEventListener"/></param>
        internal void SetTrackEventListener(ITrackEventListener trackEventListener)
        {
            this.trackEventListener = trackEventListener;
        }

        /// <summary>
        /// The SendAppearing
        /// </summary>
        public new void SendAppearing()
        {
            this.OnAppearing();
        }

        /// <summary>
        /// The SendDisappearing
        /// </summary>
        public new void SendDisappearing()
        {
            this.OnDisappearing();
        }

        /// <summary>
        /// The SubscribeForAuthToken
        /// </summary>
        internal void SubscribeForAuthToken()
        {
            MessagingCenter.Subscribe<BaseContentView, string>(this, StringConstants.MessageAuthToken, (sender, token) =>
            {
                if (this.viewListener != null)
                {
                    this.viewListener.NavigateViewHandling(token);
                }
                MessagingCenter.Unsubscribe<BaseContentView, string>(this, StringConstants.MessageAuthToken);
            });

            MessagingCenter.Subscribe<AadhaarAuthenticationProvider, string>(this, StringConstants.MessageAuthToken, (sender, token) =>
            {
                if (this.viewListener != null)
                {
                    this.viewListener.NavigateViewHandling(token);
                }
                MessagingCenter.Unsubscribe<AadhaarAuthenticationProvider>(this, StringConstants.MessageAuthToken);
            });

            MessagingCenter.Subscribe<PhoneAuthenticationProvider, string>(this, StringConstants.MessageAuthToken, (sender, token) =>
            {
                if (this.viewListener != null)
                {
                    this.viewListener.NavigateViewHandling(token);
                }
                MessagingCenter.Unsubscribe<PhoneAuthenticationProvider>(this, StringConstants.MessageAuthToken);
            });

            MessagingCenter.Subscribe<LinkedInAuthenticationProvider, string>(this, StringConstants.MessageAuthToken, (sender, token) =>
            {
                if (this.viewListener != null)
                {
                    this.viewListener.NavigateViewHandling(token);
                }
                MessagingCenter.Unsubscribe<LinkedInAuthenticationProvider>(this, StringConstants.MessageAuthToken);
            });
        }
    }
}
