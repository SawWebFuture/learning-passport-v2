// ***********************************************************************
// <copyright file="SyncManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="SyncManager" />
    /// </summary>
    public class SyncManager
    {
        /// <summary>
        /// Defines the _syncInProgress
        /// </summary>
        private static bool _syncInProgress;

        /// <summary>
        /// The StartBackgroundTask
        /// </summary>
        public static async Task StartBackgroundTask()
        {
            if (_syncInProgress)
            {
                return;
            }

            // mark sync Start
            _syncInProgress = true;

            try
            {
                // check For Full course Downloads and Start Downloading
                await CheckAndDownloadFullCourse();
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in Sync Manager", ex);
            }

            _syncInProgress = false;
        }

        /// <summary>
        /// The CheckAndDownloadFullCourse
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private static async Task CheckAndDownloadFullCourse()
        {
            try
            {
                IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                int courseId = iClientConfigurationManager.CheckShouldAllowDownloadCourseFromDB();
                if (courseId == -1)
                {
                    // No full course to download
                    return;
                }

                Course course = iClientConfigurationManager.GetCourseDetails(courseId);
                if (course != null)
                {
                    List<CourseItem> courseItemlist = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseContent(course).CourseItems;
                    List<CourseItem> downloadItemList = courseItemlist.Where(x => x != null && x.ItemType == (int)CourseItemType.Lesson && x.LessonData.isLocal != (int)LessonStatus.Local && x.LessonData.FileType != StringConstants.ExternalLink).ToList();

                    foreach (CourseItem courseItem in downloadItemList)
                    {
                        if (!CrossConnectivity.Current.IsConnected)
                        {
                            MessagingCenter.Send(StringConstants.ShowErrorSnackBar, StringConstants.AddCourseForDownload);
                        }
                        // to show the download bar and remove error block if any
                        MessagingCenter.Send(StringConstants.ShowDowloadSnackBar, StringConstants.AddCourseForDownload);

                        Lesson lesson = courseItem.LessonData;
                        lesson.Id = courseItem.Id;

                        ViewerEventArgs eventArgs = await DownloadLessonLocally(lesson, courseItem.CourseId, courseItem.Title);
                        if (eventArgs != null && eventArgs.StatusCode == (int)ErrorHelper.StatusCodes.Data_Fetch_Success)
                        {
                            // send event to update UI if user is on that screen.
                            MessagingCenter.Send(eventArgs, StringConstants.CourseDownloadCompleted);
                        }
                        else if (eventArgs?.StatusCode == (int)ErrorHelper.StatusCodes.Data_Fetch_Error)
                        {
                            if (!CrossConnectivity.Current.IsConnected)
                            {
                                MessagingCenter.Send(StringConstants.ShowErrorSnackBar, StringConstants.AddCourseForDownload);
                                break;
                            }
                            else
                            {
                                // Skip the corrupted file and continue downloading other lessons under the course.
                                continue;
                            }
                        }
                        else
                        {
                            // if any error just break the loop and stop the course download.
                            break;
                        }
                    }

                    // Check and delete the item from queue
                    RemoveTheCourseFromQueue(course);
                }
            }catch(Exception ex)
            {
                ExceptionHandler.HandleException("Error on course downloading: ", ex);
            }
        }

        /// <summary>
        /// Removes the course from quue.
        /// </summary>
        /// <param name="course">The course.</param>
        private static async void RemoveTheCourseFromQueue(Course course)
        {
            try
            {
                List<CourseItem> courseItemlist = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseContent(course).CourseItems;
                List<CourseItem> downloadItemList = courseItemlist.Where(x => x.ItemType == (int)CourseItemType.Lesson && x.LessonData.isLocal != (int)LessonStatus.Local && x.LessonData.FileType != StringConstants.ExternalLink).ToList();
                if (downloadItemList.Count == 0)
                {
                    // all lessons are local, so remove the course from download queue.
                    DownloadQueue courseToDelete = new DownloadQueue
                    {
                        CourseId = course.Id,
                        DownloadFullCourse = true
                    };

                    // send event to update UI if user is on that screen.
                    MessagingCenter.Send(StringConstants.ShowSuccessMsgSnackBar, StringConstants.AddCourseForDownload);

                    await Task.Delay(2000);

                    IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                    iClientConfigurationManager.RemoveCourseEntryFromDownloadQueue(courseToDelete);
                }
            }catch(Exception ex)
            {
                ExceptionHandler.HandleException("Error on course downloading: ", ex);
            }
        }

        /// <summary>
        /// The DownloadProgressListener
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="eventArgs">The eventArgs<see cref="ViewerEventArgs"/></param>
        private static void DownloadProgressListener(object sender, ViewerEventArgs eventArgs)
        {
            MessagingCenter.Send(eventArgs, StringConstants.CourseProgressLessonWise);
        }

        /// <summary>
        /// Downloads the lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <returns></returns>
        private static async Task<ViewerEventArgs> DownloadLessonLocally(Lesson lesson, int courseId, string lessonName)
        {
            string lessonUrl = lesson.LessonDownloadUrl;
            int downloadResultStatusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Success;
            if (!string.IsNullOrEmpty(lessonUrl))
            {
                Lesson lessonLocal = lesson;
                try
                {
                    //// if file obtained from Azure Media Services, the url is of type
                    //// https://{ azure media services enpoint }.blob.core.windows.net/{asset}/{filename}?{Url query parameters}

                    string formattedLessonUrl = FormatUrl(lessonUrl);
                    string fileName = formattedLessonUrl.Substring(formattedLessonUrl.LastIndexOf("/") + 1);
                    if (fileName.IndexOf("?") > -1)
                    {
                        //// Removing url query parameters
                        fileName = fileName.Substring(0, fileName.IndexOf("?"));
                    }

                    string localFilePath = Xamarin.Forms.DependencyService.Get<IOpenUrl>().IsFileExists(fileName);
                    string documentPath = string.Empty;
                    List<TextTrack> localVideoTextTracks = new List<TextTrack>();
                    if (localFilePath == null)
                    {
                        if (CrossConnectivity.Current.IsConnected)
                        {
                            /**
                             * For video not downloaded url refresh is done
                             */
                            bool isRefresh = UtilityHelper.CheckRefreshBlobUrl(lesson.LessonContentUrl);
                            if (isRefresh)
                            {
                                string validBlobUrl = await GetValidBlobUrl(lesson.LessonContentUrl, lesson.Id);
                                lesson.LessonContentUrl = validBlobUrl;
                                UpdateAllCoursesLessonUrl(courseId);
                            }
                            if (lessonLocal.VideoTextTracks != null)
                            {
                                string textTracks = JObject.Parse(lesson.VideoTextTracks)["textTracks"].ToString();
                                List<TextTrack> videoTextTracks = JsonConvert.DeserializeObject<List<TextTrack>>(textTracks);
                                foreach (TextTrack textTrack in videoTextTracks)
                                {
                                    string TrackfileName = textTrack.Src.Substring(textTrack.Src.LastIndexOf("/") + 1);
                                    if (TrackfileName.IndexOf("?") > -1)
                                    {
                                        //// Removing url query parameters
                                        TrackfileName = TrackfileName.Substring(0, TrackfileName.IndexOf("?"));
                                        TrackfileName = TrackfileName.Insert(TrackfileName.IndexOf("."), Guid.NewGuid().ToString());
                                    }
                                    StringConstants.DownloadResultData downloadResultDataforTracks = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(textTrack.Src, TrackfileName, lesson.Id, lessonName, LessonMode.DownloadLesson, DownloadProgressListener);
                                    textTrack.Src = new Uri(downloadResultDataforTracks.documentPath).AbsoluteUri;
                                    localVideoTextTracks.Add(textTrack);
                                }
                            }
                            StringConstants.DownloadResultData downloadResultData = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(formattedLessonUrl, fileName, lesson.Id, lessonName, LessonMode.DownloadLesson, DownloadProgressListener);
                            documentPath = downloadResultData.documentPath;
                            downloadResultStatusCode = downloadResultData.statusCode;
                        }
                        else
                        {
                            documentPath = null;
                            downloadResultStatusCode = (int)ErrorHelper.StatusCodes.No_Internet_Connectivity;
                        }
                    }
                    else
                    {
                        documentPath = localFilePath;
                    }

                    // update the local db if the lesson is local or not.
                    if (documentPath != null)
                    {
                        lessonLocal.LocalPath = documentPath;
                        lessonLocal.isLocal = ConversionHelper.ConvertValue<int>(LessonStatus.Local);
                        lessonLocal.TextTracksLocal = JsonConvert.SerializeObject(localVideoTextTracks);
                        List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                        SetLessonDetails(lessonList, lessonLocal.Id);
                    }
                    else
                    {
                        lessonLocal.isLocal = ConversionHelper.ConvertValue<int>(LessonStatus.Online);
                        List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                        SetLessonDetails(lessonList, lessonLocal.Id);
                    }

                    // return the status of the download task.
                    string fileType = lessonUrl.Substring(lessonUrl.LastIndexOf(".") + 1);
                    ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                    {
                        FileType = fileType,
                        LocalFilePath = documentPath,
                        Id = lessonLocal.Id,
                        StatusCode = downloadResultStatusCode,
                        TextTracksLocalFilepath = JsonConvert.SerializeObject(localVideoTextTracks)
                    };
                    return viewerEventArgs;
                }
                catch (Exception)
                {
                    // revert the lesson state back to online and update the Db in case of error.
                    lessonLocal.isLocal = ConversionHelper.ConvertValue<int>(LessonStatus.Online);
                    List<Lesson> lessonList = new List<Lesson>
                        {
                            lessonLocal
                        };
                    SetLessonDetails(lessonList, lessonLocal.Id);

                    // return the error response
                    ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                    {
                        LocalFilePath = null,
                        StatusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error
                    };
                    return viewerEventArgs;
                }
            }

            return null;
        }

        /// <summary>
        /// The FormatUrl
        /// </summary>
        /// <param name="lessonUrl">The lessonUrl<see cref="string"/></param>
        /// <returns>The <see cref="string"/></returns>
        private static string FormatUrl(string lessonUrl)
        {
            string FormattedLessonUrlWithoutSpace = lessonUrl.Replace(" ", "%20");
            string FormattedLessonUrlWithoutApostrophe = FormattedLessonUrlWithoutSpace.Replace("'", "%27");
            return FormattedLessonUrlWithoutApostrophe;
        }

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        private static async Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId)
        {
            string validBlobUrl = string.Empty;
            try
            {
                validBlobUrl = await ServiceAbstractionLayer.Instance().GetDefaultService().GetValidBlobUrl(lessonBlobUrl, lessonId);
            }
            catch (Exception)
            {
                throw;
            }

            return validBlobUrl;
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="lessonList">The lessonList<see cref="List{Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        private static void SetLessonDetails(List<Lesson> lessonList, int lessonId)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetLessonDetails(lessonList, lessonId);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// The UpdateAllCoursesLessonUrl
        /// </summary>
        /// <param name="courseDBPrimaryKey">The courseDBPrimaryKey<see cref="int"/></param>
        private static void UpdateAllCoursesLessonUrl(int courseDBPrimaryKey)
        {
            Task.Run(async () =>
            {
                /**
                 * Retreive corresponding course id from courseDBPrimarykey
                 */
                try
                {
                    Course course = DBAbstractionLayer.Instance().GetDefaultDB().GetCourseDetailsByPrimaryKey(courseDBPrimaryKey);
                    List<Lesson> updatedLessonList = await ServiceAbstractionLayer.Instance().GetDefaultService().GetAllLessonValidBlobUrl(course.Id);
                    if (updatedLessonList != null && updatedLessonList.Count > 0)
                    {
                        foreach (Lesson lesson in updatedLessonList)
                        {
                            List<Lesson> dbLessonList = GetLessonDetails(lesson.Id);
                            if (dbLessonList.Count > 0)
                            {
                                Lesson dbLesson = dbLessonList.ElementAt(0);
                                /**
                                 * Updating the lesson which is not downloaded
                                 */
                                //// if (dbLesson.isLocal == Convert.ToInt32(StringConstants.LessonStatus.Online, CultureInfo.InvariantCulture))

                                dbLesson.LessonDownloadUrl = lesson.LessonDownloadUrl;
                                dbLesson.LessonContentUrl = lesson.LessonDownloadUrl;
                                SetLessonDetails(dbLesson, lesson.Id);
                            }
                        }
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    Exception localEx = ex;
                }
                catch (ErrorManager.ServiceManagerError)
                {

                }
            });
        }

        /// <summary>
        /// The GetLessonDetails
        /// </summary>
        /// <param name="id">The id<see cref="int"/></param>
        /// <returns>The <see cref="List{Lesson}"/></returns>
        public static List<Lesson> GetLessonDetails(int id)
        {
            List<Lesson> lessonList = null;
            try
            {
                lessonList = DBAbstractionLayer.Instance().GetDefaultDB().GetLessonDetails(id);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }

            return lessonList;
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        private static void SetLessonDetails(Lesson lesson, int lessonId)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetLessonDetails(lesson, lessonId);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }
    }
}
