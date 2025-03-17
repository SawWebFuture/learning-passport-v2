// ***********************************************************************
// <copyright file="DoubleActionCustomPopUp.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.ViewModel;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="MandatoryProfileFieldsPopupView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DoubleActionCustomPopUp : PopupPage
    {
        /// <summary>
        /// Defines the DoubleActionCustomPopUpViewModel
        /// </summary>
        private DoubleActionCustomPopUpViewModel viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DoubleActionCustomPopUp"/> class.
        /// </summary>
        /// <param name="popupState">State of the popup.</param>
        /// <param name="courseId">The course identifier.</param>
        public DoubleActionCustomPopUp(DoubleActionDialogEnum popupState, int courseId)
        {
            this.InitializeComponent();

            this.HasSystemPadding = true;
            this.HasKeyboardOffset = true;
            this.SystemPaddingSides = Rg.Plugins.Popup.Enums.PaddingSide.All;

            this.viewModel = new DoubleActionCustomPopUpViewModel(this, popupState, courseId);
            this.BindingContext = this.viewModel;
        }

        /// <summary>
        /// When overridden, allows application developers to customize behavior immediately prior to the <see cref="T:Xamarin.Forms.Page" /> becoming visible.
        /// </summary>
        /// <remarks>
        /// To be added.
        /// </remarks>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            this.viewModel.InitializeUI();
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
                UtilityHelper.SetAccessibilityFocusToControl(this.popupTitle);
            }
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        public async void ClosePopup()
        {
            PopupPage popstack = PopupNavigation.Instance.PopupStack.LastOrDefault();

            if (popstack != null && popstack.GetType() == typeof(DoubleActionCustomPopUp))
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
    }
}
