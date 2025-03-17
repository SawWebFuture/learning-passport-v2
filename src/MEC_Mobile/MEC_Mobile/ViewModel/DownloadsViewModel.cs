// ***********************************************************************
// <copyright file="DownloadsViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using MEC_Mobile.View.ContentViews;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="DownloadsViewModel" />
    /// </summary>
    internal class DownloadsViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Defines the oldCourse
        /// </summary>
        private DownloadedCourse oldCourse;

        /// <summary>
        /// Defines the downloadedCourseList
        /// </summary>
        private ObservableCollection<DownloadedCourse> downloadedCourseList;

        /// <summary>
        ///  Defines the reloadDownloadedCourses
        /// </summary>
        private bool reloadDownloadedCourses;

        /// <summary>
        /// Gets or sets the DownloadedCourseList
        /// </summary>
        public ObservableCollection<DownloadedCourse> DownloadedCourseList
        {
            get => this.downloadedCourseList;

            set
            {

                this.downloadedCourseList = value;
                this.RaisePropertyChanged("DownloadedCourseList");
            }
        }

        /// <summary>
        /// Defines the errorMessageVisible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether ErrorMessageVisible
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                this.RaisePropertyChanged("ErrorMessageVisible");
            }
        }

        /// <summary>
        /// Gets or sets the iClientConfigurationManager
        /// </summary>
        internal IClientConfigurationManager iClientConfigurationManager { get; set; }

        /// <summary>
        /// Gets or sets the ListItemTappedCommand
        /// </summary>
        public Command ListItemTappedCommand { get; set; }

        /// <summary>
        /// Gets or sets the LoadDownloadedCoursesCommand
        /// </summary>
        public Command LoadDownloadedCoursesCommand { get; set; }

        /// <summary>
        /// Gets or sets the ExpandCollapseCommand
        /// </summary>
        public Command<DownloadedCourse> ExpandCollapseCommand { get; set; }

        /// <summary>
        /// Gets or sets the DeleteCommand
        /// </summary>
        public ICommand DeleteCommand { get; set; }

        /// <summary>
        /// Defines the isRefreshing
        /// </summary>
        public bool isRefreshing;

        /// <summary>
        /// Gets or sets the IsRefreshing
        /// </summary>
        public bool IsRefreshing
        {
            get => this.isRefreshing;

            set
            {
                this.isRefreshing = value;
                this.reloadDownloadedCourses = this.isRefreshing;
                this.RaisePropertyChanged("IsRefreshing");
            }
        }

        /// <summary>
        /// Defines the Navigation
        /// </summary>
        private readonly INavigation Navigation;

        /// <summary>
        /// Initializes a new instance of the <see cref="DownloadsViewModel"/> class.
        /// </summary>
        /// <param name="navigation">The navigation<see cref="INavigation"/></param>
        public DownloadsViewModel(INavigation navigation)
        {
            this.Navigation = navigation;
            this.reloadDownloadedCourses = true;
            this.DownloadedCourseList = this.downloadedCourseList = new ObservableCollection<DownloadedCourse>();
            this.ExpandCollapseCommand = new Command<DownloadedCourse>((item) => this.ExecuteRefreshItemsCommand(item));
            this.ErrorMessageVisible = false;
            this.IsLoading = true;
            this.IsEnabled = true;
            this.DeleteCommand = new Command(this.DeleteLessonClicked);
            this.ListItemTappedCommand = new Command(async (sender) => await this.ViewLessonClicked(sender));
            this.LoadDownloadedCoursesCommand = new Command(this.GetAllDownloadedCourses);
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
        }

        /// <summary>
        /// The ViewLessonClicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        private async Task ViewLessonClicked(object sender)
        {
            try
            {
                CourseItem selectedCourseItem = sender as CourseItem;
                string fileType = selectedCourseItem?.LessonData?.FileType;

                if (string.IsNullOrWhiteSpace(fileType))
                {
                    string lessonUrl = selectedCourseItem?.LessonData?.LessonContentUrl;
                    string filename = UtilityHelper.GetFilename(lessonUrl);
                    fileType = filename?.Substring(filename.LastIndexOf(".") + 1);
                }

                string localPath = selectedCourseItem?.LessonData?.LocalPath;

                Course selectedCourse = selectedCourseItem.Course;
                selectedCourse.LastLessonId = selectedCourseItem.LessonData?.Id;

                if (UtilityHelper.CheckFileFormat(fileType) && !fileType.Equals(FileType.pdf))
                {
                    // Check if there are apps to handle the file type
                    bool viewFileData = await DependencyService.Get<IOpenUrl>().ViewFile(localPath, fileType);
                    if (!viewFileData)
                    {
                        await Application.Current.MainPage.DisplayAlert(AppResource.ErrorTitle, AppResource.NoAppToOpenFileMsg, AppResource.OKTitle);
                        return;
                    }
                }

                // User is about to navigate to lessons view, we can reload the downloaded courses on user come back here.
                reloadDownloadedCourses = true;

                // For PDF and Video file type we can show inline in lessons view
                await this.Navigation.PushAsync(new LessonsView(selectedCourse));


            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in DownloadsViewModel.ViewLessonClicked", ex);
            }
        }

        /// <summary>
        /// Defines the isExpanded
        /// </summary>
        public bool isExpanded = false;

        /// <summary>
        /// The ExecuteRefreshItemsCommand
        /// </summary>
        /// <param name="item">The item<see cref="DownloadedCourse"/></param>
        private void ExecuteRefreshItemsCommand(DownloadedCourse item)
        {
            try
            {
                if (this.oldCourse == item)
                {
                    // click twice on the same item will hide it
                    item.Expanded = !item.Expanded;
                }
                else
                {
                    if (this.oldCourse != null)
                    {
                        // hide previous selected item
                        this.oldCourse.Expanded = false;
                    }
                    // show selected item
                    item.Expanded = true;
                }

                this.oldCourse = item;
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in DownloadsViewModel.ExecuteRefreshItemsCommand", ex);
            }
        }

        /// <summary>
        /// The OnDownloadsResult
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="viewEventArgs">The viewEventArgs<see cref="ViewEventArgs{CourseItem}"/></param>
        public void OnDownloadsResult(object sender, ViewEventArgs<CourseItem> viewEventArgs)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    DownloadedCourseList?.Clear();
                    foreach (CourseItem courseItem in viewEventArgs.Result)
                    {
                        if (courseItem.LessonData != null &&
                            courseItem.ItemType == ConvertValue<int>(CourseItemType.Lesson))
                        {
                            Lesson lesson = courseItem.LessonData;
                            lesson.Title = courseItem.Title;
                            lesson.ThumbUrl = courseItem.ThumbUrl;
                            lesson.Id = courseItem.Id;
                            if (string.IsNullOrEmpty(lesson.LessonContentUrl) || (lesson.LessonContentUrl.Contains("iframe")))
                            {
                                continue;
                            }

                            Course course = courseItem.Course;
                            if (course != null && this.DownloadedCourseList.Any(p => p.Id == course.Id) == false)
                            {
                                DownloadedCourse downloadedCourse = new DownloadedCourse()
                                {
                                    Id = course.Id,
                                    Name = course.Name,
                                    ThumbUrl = course.Logo
                                };

                                downloadedCourse.CourseItems = new ObservableCollectionExtended<CourseItem>
                            {
                                courseItem
                            };

                                this.DownloadedCourseList.Add(downloadedCourse);
                            }
                            else
                            {
                                DownloadedCourse existingCourse = this.DownloadedCourseList.FirstOrDefault(p => p.Id == course?.Id);
                                existingCourse?.CourseItems.Add(courseItem);
                            }

                            this.reloadDownloadedCourses = false;
                        }
                    }

                    this.ErrorMessageVisible = this.DownloadedCourseList.Count > 0 ? false : true;
                }
                catch (Exception ex)
                {
                    this.IsLoading = this.IsRefreshing = false;
                    Manager.ErrorManager.ExceptionHandler.HandleException("Error in DownloadsViewModel.OnDownloadsResult", ex);
                }

                this.IsLoading = this.IsRefreshing = false;
            });
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            this.iClientConfigurationManager.UnRegisterDownloadLessonResponseListener(this.OnDownloadsResult);
        }

        /// <summary>
        /// Gets all downloaded courses from loacal db
        /// </summary>
        internal void GetAllDownloadedCourses()
        {
            try
            {
                if (this.reloadDownloadedCourses == true)
                {
                    this.IsLoading = !isRefreshing;
                    this.iClientConfigurationManager.GetAllDownloadedCourseItems(this.OnDownloadsResult);
                }
            }
            catch (Exception ex)
            {
                this.IsLoading = this.IsRefreshing = false;
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in DownloadsViewModel.GetAllDownloadedCourses", ex);
            }

        }

        /// <summary>
        /// The DeleteLessonClicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        private void DeleteLessonClicked(object sender)
        {
            CourseItem courseItem = ((CourseItem)sender);
            if (courseItem != null && courseItem.LessonData != null)
            {
                Xamarin.Forms.Device.BeginInvokeOnMainThread(async () =>
                {
                    bool answer = await App.Current.MainPage.DisplayAlert(AppResource.DeleteLessonAlertTitle, AppResource.DeleteDownloadLessonAlertMessage, AppResource.Delete, AppResource.Cancel);

                    if (answer)
                    {
                        this.DeleteDownloadedLesson(courseItem);
                    }
                });
            }
        }

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        public void DeleteDownloadedLesson(CourseItem courseItem)
        {
            this.iClientConfigurationManager.DeleteDownloadedLesson(courseItem.LessonData, (sender, e) =>
            {
                Xamarin.Forms.Device.BeginInvokeOnMainThread(async () =>
                {
                    if (e.Status == Status.Success)
                    {
                        DownloadedCourse existingCourse = this.DownloadedCourseList.FirstOrDefault(p => p.Id == courseItem?.Course?.Id);
                        if (existingCourse?.CourseItems?.Count > 0)
                        {
                            existingCourse?.CourseItems.Remove(courseItem);

                            if (existingCourse?.CourseItems?.Count == 0)
                            {
                                this.DownloadedCourseList?.Remove(existingCourse);
                            }
                            else
                            {
                                this.ExecuteRefreshItemsCommand(existingCourse);
                                this.ExecuteRefreshItemsCommand(existingCourse);
                            }
                        }

                        this.ErrorMessageVisible = this.DownloadedCourseList?.Count > 0 ? false : true;
                    }
                    else
                    {
                        await App.Current.MainPage.DisplayAlert(courseItem.Title, e.ErrorText, AppResource.OKTitle);
                    }

                });
            });
        }
    }
}
