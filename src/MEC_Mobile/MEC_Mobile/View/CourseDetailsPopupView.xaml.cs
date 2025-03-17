// ***********************************************************************
// <copyright file="CourseDetailsPopupView.xaml.cs"
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.View
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="CourseDetailsPopupView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CourseDetailsPopupView : PopupPage
    {
        /// <summary>
        /// Defines the UnRegisteredCoursesModelRef
        /// </summary>
        internal UnRegisteredCoursesModel UnRegisteredCoursesModelRef;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseDetailsPopupView"/> class.
        /// </summary>
        /// <param name="metaContent">Content of the meta.</param>
        public CourseDetailsPopupView(CourseMetaContent metaContent)
        {
            this.InitializeComponent();
            NavigationPage.SetHasNavigationBar(this, false);
            if (metaContent != null)
            {
                CourseName.Text = metaContent.CourseName;
                CourseImage.Source = metaContent.CourseImage;
                LessonsListView.ItemsSource = metaContent.CourseItems;
            }
        }

        /// <summary>
        /// Called when [appearing animation end].
        /// </summary>
        protected override async void OnAppearingAnimationEnd()
        {
            base.OnAppearingAnimationEnd();

            if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
            {
                // have to delay to set the accessibility focus
                await Task.Delay(500);
                UtilityHelper.SetAccessibilityFocusToControl(this.crossIcon);
            }
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        public async void ClosePopup()
        {
            PopupPage popstack = PopupNavigation.Instance.PopupStack.LastOrDefault();

            if (popstack != null && popstack.GetType() == typeof(CourseDetailsPopupView))
            {
                await this.Navigation.PopPopupAsync();
            }
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            return true;
        }

        /// <summary>
        /// The OnBackgroundClicked
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackgroundClicked()
        {
            return false;
        }

        /// <summary>
        /// The Cancel_Button_Clicked
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void Cancel_Button_Clicked(object sender, EventArgs e)
        {
            this.ClosePopup();
        }

        /// <summary>
        /// The Register_Clicked
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void Register_Clicked(object sender, EventArgs e)
        {
            if (this.UnRegisteredCoursesModelRef != null)
            {
                this.UnRegisteredCoursesModelRef.OnRegisterButtonClick();
            }

            this.ClosePopup();
        }

        /// <summary>
        ///  Expands the name of the course.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void ExpandCourseName(object sender, EventArgs e)
        {
            CourseName.LineBreakMode = (CourseName.LineBreakMode == LineBreakMode.TailTruncation) ? LineBreakMode.WordWrap : LineBreakMode.TailTruncation;
        }
    }
}
