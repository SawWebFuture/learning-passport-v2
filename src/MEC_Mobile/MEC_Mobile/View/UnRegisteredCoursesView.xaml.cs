// ***********************************************************************
// <copyright file="UnRegisteredCoursesView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using MEC_Mobile.ViewModel;
    using System.Threading.Tasks;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="UnRegisteredCoursesView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UnRegisteredCoursesView : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// Defines the unRegisteredCoursesModel
        /// </summary>
        private UnRegisteredCoursesModel unRegisteredCoursesModel;

        /// <summary>
        /// Defines the listenerView
        /// </summary>
        private CourseView listenerView;

        /// <summary>
        /// The width
        /// </summary>
        private double width = 0;

        /// <summary>
        /// The height
        /// </summary>
        private double height = 0;

        /// <summary>
        /// The portrait course data template
        /// </summary>
        private DataTemplate portraitCourseDataTemplate;

        /// <summary>
        /// The landscape course data template
        /// </summary>
        private DataTemplate landscapeCourseDataTemplate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnRegisteredCoursesView"/> class.
        /// </summary>
        /// <param name="parentView">The parentView<see cref="CourseView"/></param>
        public UnRegisteredCoursesView(CourseView parentView)
        {
            this.InitializeComponent();
            this.listenerView = parentView;
            this.Title = AppResource.FindMoreCourses;
            this.unRegisteredCoursesModel = new UnRegisteredCoursesModel(parentView);
            this.BindingContext = this.unRegisteredCoursesModel;
            this.unRegisteredCoursesModel.showLoginViewOnTokenFailure += ShowLoginView;
            this.portraitCourseDataTemplate = new DataTemplate(typeof(CourseItemFindMore));
            this.landscapeCourseDataTemplate = new DataTemplate(typeof(CourseItemFindMoreLandscape));

            this.UnRegCourseList.ItemTemplate = this.portraitCourseDataTemplate;

            this.UnRegCourseList.ItemTapped += async (sender, e) =>
            {
                this.UnRegCourseList.SelectedItem = null;
                Course selectedCourse = (Course)e.Item;
                Status result = await this.unRegisteredCoursesModel.RegisterCourse(selectedCourse);
                if (result == Status.Success)
                {
                    /**
                     * Update course list of courseView
                     */
                    CourseView.IsRefreshCourseList = true;
                }
            };
        }               

        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            this.unRegisteredCoursesModel.GetUnregisteredCategoriesDataFromService();
        }

        /// <summary>
        /// Shows the login view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public async void ShowLoginView(object sender, bool showLoginView)
        {
            base.SetViewUpdateListener(this);
            base.SubscribeForAuthToken();
            await this.Navigation.PushModalAsync(new WelcomeView(this));
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            this.unRegisteredCoursesModel.CloseRegisterationPopup();
            return base.OnBackButtonPressed();
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.unRegisteredCoursesModel.OnViewDisappear();
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected async override void OnAppearing()
        {
            base.OnAppearing();
            if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
            {
                await Task.Delay(500);
                UtilityHelper.SetAccessibilityFocusToControl(this.CourseSearchBar);
            }            
        }

        /// <summary>
        /// The OnSizeAllocated
        /// </summary>
        /// <param name="width">The width<see cref="double"/></param>
        /// <param name="height">The height<see cref="double"/></param>
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            if (width > 0 && height > 0)
            {
                if (width != this.width || height != this.height)
                {
                    this.width = width;
                    this.height = height;
                    this.UnRegCourseList.ItemTemplate = width > height ? this.landscapeCourseDataTemplate : this.portraitCourseDataTemplate;
                }
            }
        }
    }
}
