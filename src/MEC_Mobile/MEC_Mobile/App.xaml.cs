// ***********************************************************************
// <copyright file="App.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
namespace MEC_Mobile
{
    using System;
    using System.Diagnostics;
    using System.Reflection;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.View;
    using MEC_Mobile.ViewModel;
    using Microsoft.Identity.Client;
    using PCLAppConfig;
    using Xamarin.Forms;
    using Xamarin.Forms.PlatformConfiguration.AndroidSpecific;

    /// <summary>
    /// Defines the <see cref="CoursesViewModelLocator" />
    /// </summary>
    internal static class CoursesViewModelLocator
    {
        /// <summary>
        /// Defines the CoursesModelVM
        /// </summary>
        internal static CoursesViewModel CoursesModelVM;

        /// <summary>
        /// Defines the MainModelVM
        /// </summary>
        internal static MainViewModel MainModelVM;

        /// <summary>
        /// Gets the CoursesViewModel
        /// </summary>
        public static CoursesViewModel CoursesViewModel => CoursesModelVM ?? (CoursesModelVM = new CoursesViewModel());

        /// <summary>
        /// Gets the MainPageModel
        /// </summary>
        public static MainViewModel MainPageModel => MainModelVM ?? (MainModelVM = new MainViewModel());
    }

    /// <summary>
    /// Defines the <see cref="App" />
    /// </summary>
    public partial class App : Xamarin.Forms.Application
    {
        /// <summary>
        /// Defines the UserName
        /// </summary>
        public static string UserName = "";

        /// <summary>
        /// Defines the NavRootpage
        /// </summary>
        public static Page NavRootpage;

        /// <summary>
        /// Gets or sets the Page
        /// </summary>
        public static Task Page { get; internal set; }

        /// <summary>
        /// Gets or sets the masterDetailsView
        /// </summary>
        private static MasterDetailsView masterDetailsView { get; set; }

        /// <summary>
        /// Gets or sets the NavBarColor
        /// </summary>
        private static Color NavBarColor { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        /// <param name="parent">The parent<see cref="IPlatformParameters"/></param>
        public App(IPlatformParameters parent = null)
        {
            this.InitializeComponent();

            Xamarin.Forms.Application.Current.On<Xamarin.Forms.PlatformConfiguration.Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize | WindowSoftInputModeAdjust.Pan);
            string clientID = string.Empty;
            Assembly assembly = typeof(App).GetTypeInfo().Assembly;
           
            try
            {

                if (ConfigurationManager.AppSettings == null)
                {
                    ConfigurationManager.Initialise(assembly.GetManifestResourceStream("MEC_Mobile.app.config"));
                }

                DeploymentConstants.CheckDeploymentStrings();
                ClientAbstractionLayer.Instance().GetDefaultClient().InitializeLogin();                
                NavBarColor = Color.FromHex(DeploymentConstants.AppPrimaryColor);
                masterDetailsView = new MasterDetailsView();

                // need to provide icon source to set the automation id for icon which is mapped to the string values provided in the strings.xml in the android project
                masterDetailsView.Master.IconImageSource = IconConstantsHelper.LearnIcon;
                masterDetailsView.Master.IconImageSource.AutomationId = AutomationConstants.HamburgerAutomationID;
                SetMainPageToLogin();

            }
            catch (System.Exception ex)
            {
                ExceptionHandler.HandleException("Error on App launch: ", ex);
                if (Current.MainPage != null)
                {
                    Current.MainPage.DisplayAlert(AppResource.FatalErrorTitle, ex.Message, AppResource.OKTitle);
                }
            }
        }

        /// <summary>
        /// The SetMainPageToLogin
        /// </summary>
        public static void SetMainPageToLogin()
        {
            CoursesViewModelLocator.MainModelVM = new MainViewModel();
            MainPage rootPage = new MEC_Mobile.MainPage();
            masterDetailsView.Detail = new NavigationPage(rootPage)
            {
                BarBackgroundColor = NavBarColor,
                BarTextColor = UtilityHelper.GetColorFromKey("AppHeaderTextColor")
            };
            masterDetailsView.IsGestureEnabled = false;
            NavRootpage = masterDetailsView;
            App.Current.MainPage = NavRootpage;
            CoursesViewModelLocator.MainPageModel.IsLoading = true;
            rootPage.InvokeApp();

            // Apply localiztion for menu items
            (masterDetailsView.Master as MasterView)?.SetMenuItemsWithLocalization();
        }

        /// <summary>
        /// The MoveToCoursesViewAfterLogin
        /// </summary>
        public static void MoveToCoursesViewAfterLogin()
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                CoursesViewModelLocator.CoursesViewModel.SetUserFirstName(AppResource.BlankUsername);
                SetProfileDetails();
                CoursesViewModelLocator.CoursesModelVM = new CoursesViewModel();
                masterDetailsView.Detail = new NavigationPage(new TabbedView())
                {
                    BarBackgroundColor = NavBarColor,
                    BarTextColor = UtilityHelper.GetColorFromKey("AppHeaderTextColor")
                };
                masterDetailsView.FlowDirection = StringConstants.FlexDirection;
                masterDetailsView.IsGestureEnabled = true;

                // Apply localiztion for menu items
                (masterDetailsView.Master as MasterView)?.SetMenuItemsWithLocalization();
            });
        }

        /// <summary>
        /// The SetProfileDetails
        /// </summary>
        private static void SetProfileDetails()
        {
            MasterView masterView = (MasterView)masterDetailsView.Master;
            if (masterView != null)
            {
                masterView.SetProfileData();
            }
        }

        /// <summary>
        /// Synchronizes the offline data.
        /// </summary>
        private static void SyncOfflineData()
        {
            IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            iClientConfigurationManager.SyncOfflineData();
        }

        /// <summary>
        /// The OnStart
        /// </summary>
        protected override void OnStart()
        {
            // Handle when your app starts        
            try
            {
                AppCenterAppTracking.InitiateAppCenterSDK(StringConstants.AppCenterAppId);
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine("Error initiating the tracking sdk " + ex.Message);
            }
        }

        /// <summary>
        /// The MoveToViewWhenUserClickedOnNotification
        /// Handles the user click on notification
        /// Checks the progress and moved to respective view
        /// </summary>
        /// <param name="progress">The progress<see cref="int"/></param>
        public void MoveToViewWhenUserClickedOnNotification(int progress)
        {
            try
            {
                MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                if (masterDetailsView != null && masterDetailsView.Detail != null && masterDetailsView.Detail.Navigation != null)
                {
                    System.Collections.Generic.IReadOnlyList<Page> navigation = masterDetailsView.Detail?.Navigation?.NavigationStack;

                    if (navigation?.Count > 0)
                    {
                        int index = navigation.Count - 1;
                        Page currentPage = navigation[index];

                        if (currentPage != null && progress == StringConstants.NotificationProgress)
                        {
                            if (currentPage.Title != AppResource.DownloadsMenuTitle)
                            {
                                this.ShowView(new DownloadsView());
                            }
                        }
                        else if (currentPage != null)
                        {
                            if (currentPage.Title.ToUpper() != CoursesViewModel.ClickedCourse.Name.ToUpper())
                            {
                                this.ShowView(new LessonsView(CoursesViewModel.ClickedCourse));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in App.MoveToViewWhenUserClickedOnNotification: ", ex);
            }
        }

        /// <summary>
        /// The ShowView
        /// </summary>
        /// <param name="page">The page<see cref="Page"/></param>
        private void ShowView(Page page)
        {
            MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
            if (masterDetailsView != null && masterDetailsView.Detail != null && masterDetailsView.Detail.Navigation != null)
            {
                masterDetailsView.Detail.Navigation.PopToRootAsync();
                masterDetailsView.Detail.Navigation.PushAsync(page);
            }
        }

        /// <summary>
        /// Clears user local data and settings
        /// </summary>
        /// <returns>Task</returns>
        public async static Task SignoutUser()
        {
            Settings.IsLoggedIn = false;
            DBAbstractionLayer.Instance().GetDefaultDB().CloseDatabaseConnection();
            await DependencyService.Get<IClearData>().ClearDB();
            await DependencyService.Get<IClearData>().ClearOfflineContent();
            AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
            Settings.ClearSettings();
            DependencyService.Get<IClearData>().ClearCache();
            DBAbstractionLayer.Instance().GetDefaultDB().OpenDatabaseConnection();
        }

        /// <summary>
        /// The OnSleep
        /// </summary>
        protected override void OnSleep()
        {
        }

        /// <summary>
        /// The OnResume
        /// </summary>
        protected override void OnResume()
        {
        }
    }
}
