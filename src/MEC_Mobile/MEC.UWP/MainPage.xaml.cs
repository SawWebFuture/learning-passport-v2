using MEC.UWP.Util;
using System;

namespace MEC.UWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage
    {
        public MainPage()
        {
            this.InitializeComponent();

            Xamarin.Auth.Presenters.OAuthLoginPresenter.PlatformLogin = (authenticator) =>
            {
                Type authPageType = authenticator.GetUI();
                this.Frame.Navigate(authPageType, authenticator);
            };
            LoadApplication(new MEC_Mobile.App());
        }
    }
}
