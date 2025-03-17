// ***********************************************************************
// <copyright file="DoubleActionCustomPopUpViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="MandatoryProfileFieldsPopupModel" />
    /// </summary>
    internal class DoubleActionCustomPopUpViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Defines the popupTitle
        /// </summary>
        private string popupTitle;

        /// <summary>
        /// Gets or sets the PopupTitle
        /// </summary>
        public string PopupTitle
        {
            get => this.popupTitle;
            set
            {
                this.popupTitle = value;
                this.RaisePropertyChanged("PopupTitle");
            }
        }

        /// <summary>
        /// Defines the secondaryMessage
        /// </summary>
        private string secondaryMessage;

        /// <summary>
        /// Gets or sets the SecondaryMessage
        /// </summary>
        public string SecondaryMessage
        {
            get => this.secondaryMessage;
            set
            {
                this.secondaryMessage = value;
                this.RaisePropertyChanged("SecondaryMessage");
            }
        }

        /// <summary>
        /// Defines the negativeBtnLabel
        /// </summary>
        private string negativeBtnLabel;

        /// <summary>
        /// Gets or sets the NegativeBtnLabel
        /// </summary>
        public string NegativeBtnLabel
        {
            get => this.negativeBtnLabel;
            set
            {
                this.negativeBtnLabel = value;
                this.RaisePropertyChanged("NegativeBtnLabel");
            }
        }

        /// <summary>
        /// Defines the positiveBtnLabel
        /// </summary>
        private string positiveBtnLabel;

        /// <summary>
        /// Defines the popupView
        /// </summary>
        private readonly DoubleActionCustomPopUp popupView;

        /// <summary>
        /// Defines the popupState
        /// </summary>
        private readonly DoubleActionDialogEnum popupState;
        private readonly int courseId;

        /// <summary>
        /// Gets the PositiveBtnCommand
        /// </summary>
        public Command PositiveBtnCommand { get; private set; }

        /// <summary>
        /// Gets the NegativeBtnCommand
        /// </summary>
        public Command NegativeBtnCommand { get; private set; }

        /// <summary>
        /// Gets or sets the PositiveBtnLabel
        /// </summary>
        public string PositiveBtnLabel
        {
            get => this.positiveBtnLabel;
            set
            {
                this.positiveBtnLabel = value;
                this.RaisePropertyChanged("PositiveBtnLabel");
            }
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DoubleActionCustomPopUpViewModel"/> class.
        /// </summary>
        /// <param name="doubleActionPopupView">The doubleActionPopupView<see cref="DoubleActionCustomPopUp"/></param>
        /// <param name="popupState">The popupState<see cref="DoubleActionDialogEnum"/></param>
        public DoubleActionCustomPopUpViewModel(DoubleActionCustomPopUp doubleActionPopupView, DoubleActionDialogEnum popupState, int courseId = -1)
        {
            this.popupView = doubleActionPopupView;
            this.popupState = popupState;
            this.courseId = courseId;
            this.PositiveBtnCommand = new Command(this.PositiveBtnClicked);
            this.NegativeBtnCommand = new Command(this.NegativeBtnClicked);
        }

        /// <summary>
        /// The InitializeUI
        /// </summary>
        public void InitializeUI()
        {
            if (this.popupState == DoubleActionDialogEnum.StartCourseDownload)
            {
                this.PopupTitle = AppResource.DownloadCourseConfirmTitle;
                this.SecondaryMessage = AppResource.DownloadCourseConfirmMessage;
                this.PositiveBtnLabel = AppResource.DownloadCourse;
                this.NegativeBtnLabel = AppResource.Cancel;
            }
            else if (this.popupState == DoubleActionDialogEnum.CancelCourseDownload)
            {
                this.PopupTitle = AppResource.CancelDownloadTitle;
                this.SecondaryMessage = AppResource.CancelDownloadMsg;
                this.PositiveBtnLabel = AppResource.YesTitle;
                this.NegativeBtnLabel = AppResource.NoTitle;
            }
        }

        /// <summary>
        /// The NegativeBtnClicked
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private void NegativeBtnClicked(object obj)
        {
            this.popupView?.ClosePopup();
        }

        /// <summary>
        /// The PositiveBtnClicked
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/></param>
        private void PositiveBtnClicked(object obj)
        {
            if (this.popupState == DoubleActionDialogEnum.StartCourseDownload)
            {
                this.DownloadAllLessonsFromCourse();
            }
            else if (this.popupState == DoubleActionDialogEnum.CancelCourseDownload)
            {
                this.CancelCourseDownload();
            }
        }

        /// <summary>
        /// The CancelCourseDownload
        /// </summary>
        private void CancelCourseDownload()
        {
            IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            DownloadQueue courseToDelete = new DownloadQueue
            {
                CourseId = this.courseId,
                DownloadFullCourse = true
            };

            bool result = iClientConfigurationManager.RemoveCourseEntryFromDownloadQueue(courseToDelete);
            if (result)
            {
                DependencyService.Get<IOpenUrl>().CancelDownloadingTask();

                // Send event to hide the snack bar.
                MessagingCenter.Send(StringConstants.HideDownloadSnackBar, StringConstants.AddCourseForDownload);
            }

            this.popupView?.ClosePopup();
        }

        /// <summary>
        /// The DownloadAllLessonsFromCourse
        /// </summary>
        private void DownloadAllLessonsFromCourse()
        {
            if (this.courseId != -1)
            {
                IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                bool res = iClientConfigurationManager.AddCourseToDownloadQueue(this.courseId);
                if (res)
                {
                    // Send event to show the snack bar.
                    MessagingCenter.Send(StringConstants.ShowDowloadSnackBar, StringConstants.AddCourseForDownload);
                    this.popupView?.ClosePopup();

                    // Trigger the Sync Adapter to start downloading
                    Task.Run(async () =>
                    {
                        await SyncManager.StartBackgroundTask();
                    });
                }
            }
        }
    }
}
