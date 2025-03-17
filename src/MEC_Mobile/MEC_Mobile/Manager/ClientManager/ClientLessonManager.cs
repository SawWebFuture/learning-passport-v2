// ***********************************************************************
// <copyright file="ClientLessonManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.T;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Class for ClientLessonManager
    /// </summary>
    internal class ClientLessonManager : IClientLessonManager
    {
        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientLessonManager Instance => CLessonManager.Value;

        /// <summary>
        /// Adds to downloading cache.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        public void AddToDownloadingCache(int lessonId)
        {
            this.lessonsDownloadingCache.Add(lessonId);
        }

        /// <summary>
        /// Deletes the downloaded lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        public void DeleteDownloadedLesson(Lesson lesson)
        {
            Task.Run(async () =>
            {
                string LessonUrl = null;
                IOpenUrl iOpenUrlService = Xamarin.Forms.DependencyService.Get<IOpenUrl>();

                if (!string.IsNullOrEmpty(lesson.TextTracksLocal))
                {
                    List<TextTrack> videoTextTracks = JsonConvert.DeserializeObject<List<TextTrack>>(lesson.TextTracksLocal);
                    foreach (TextTrack textTrack in videoTextTracks)
                    {
                        try
                        {
                            await iOpenUrlService.DeleteLocalFile(textTrack.Src);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine("Exception" + ex);
                            this.UpdateDeletedLessonView(Status.Failure, AppResource.DeleteDownloadLessonErrorMessage);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(lesson.LocalPath))
                {
                    LessonUrl = lesson.LocalPath;
                }
                else if (!string.IsNullOrEmpty(lesson.LessonDownloadUrl))
                {
                    LessonUrl = lesson.LessonDownloadUrl;
                }
                else
                {
                    return;
                }
               
                try
                {
                    await iOpenUrlService.DeleteLocalFile(LessonUrl);    
                    DBAbstractionLayer.Instance().GetDefaultDB().DeleteDownloadedLesson(lesson);
                    this.UpdateDeletedLessonView(Status.Success, string.Empty);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Exception" + ex);
                    this.UpdateDeletedLessonView(Status.Failure, AppResource.DeleteDownloadLessonErrorMessage);
                }
            });
        }

        /// <summary>
        /// Deletes the local file.
        /// </summary>
        /// <param name="localFilePath">The local file path.</param>
        public void DeleteLocalFile(string localFilePath)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Downloads the lesson.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <returns></returns>
        public bool DownloadLesson(Lesson lesson, int courseId, string lessonName)
        {
            string lessonUrl = lesson.LessonDownloadUrl;
            bool result = true;
            int downloadResultStatusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Success;
            if (!string.IsNullOrEmpty(lessonUrl))
            {
                List<TextTrack> localVideoTextTracks = new List<TextTrack>();

                Lesson lessonLocal = lesson;
                
                Task.Run(async () =>
                {
                    
                    try
                    {
                        string formattedLessonUrl = this.FormatUrl(lessonUrl);
                        string fileName = formattedLessonUrl.Substring(formattedLessonUrl.LastIndexOf("/") + 1);
                        if (fileName.IndexOf("?") > -1)
                        {
                            //// Removing url query parameters
                            fileName = fileName.Substring(0, fileName.IndexOf("?"));
                        }

                        string localFilePath = Xamarin.Forms.DependencyService.Get<IOpenUrl>().IsFileExists(fileName);
                        string documentPath = string.Empty;
                        if (localFilePath == null)
                        {
                            if (CrossConnectivity.Current.IsConnected)
                            {
                                /**
                                 * For video not downloaded url refresh is done
                                 */
                                bool isRefresh = CheckRefreshBlobUrl(lesson.LessonContentUrl);
                                if (isRefresh)
                                {
                                    string validBlobUrl = await this.GetValidBlobUrl(lesson.LessonContentUrl, lesson.Id);
                                    lesson.LessonContentUrl = validBlobUrl;
                                    this.UpdateAllCoursesLessonUrl(courseId);
                                }
                                if (lessonLocal.VideoTextTracks != null)
                                {
                                    var texttracks = JObject.Parse(lesson.VideoTextTracks)["textTracks"].ToString();
                                            List<TextTrack> videoTextTracks = JsonConvert.DeserializeObject<List<TextTrack>>(texttracks);
                                            foreach (TextTrack textTrack in videoTextTracks)
                                            {
                                                string TrackfileName = textTrack.Src.Substring(textTrack.Src.LastIndexOf("/") + 1);
                                                if (TrackfileName.IndexOf("?") > -1)
                                                {
                                                    //// Removing url query parameters
                                                    TrackfileName = TrackfileName.Substring(0, TrackfileName.IndexOf("?"));
                                                    TrackfileName = TrackfileName.Insert(TrackfileName.IndexOf("."), Guid.NewGuid().ToString());
                                                }
                                                StringConstants.DownloadResultData downloadResultDataforTracks = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(textTrack.Src, TrackfileName, lesson.Id, lessonName, LessonMode.DownloadLesson, ViewDownloadProgressListener);
                                                textTrack.Src = new Uri(downloadResultDataforTracks.documentPath).AbsoluteUri;
                                                localVideoTextTracks.Add(textTrack);
                                            }
                                }
                                StringConstants.DownloadResultData downloadResultData = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(formattedLessonUrl, fileName, lesson.Id, lessonName, LessonMode.DownloadLesson, ViewDownloadProgressListener);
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

                        this.RemoveFromDownloadingCache(lessonLocal.Id);

                        if (documentPath != null)
                        {
                            lessonLocal.LocalPath = documentPath;
                            lessonLocal.isLocal = ConvertValue<int>(LessonStatus.Local);
                            lessonLocal.TextTracksLocal = JsonConvert.SerializeObject(localVideoTextTracks);
                            List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                            this.SetLessonDetails(lessonList, lessonLocal.Id);
                        }
                        else
                        {
                            lessonLocal.isLocal = ConvertValue<int>(LessonStatus.Online);
                            List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                            this.SetLessonDetails(lessonList, lessonLocal.Id);
                         
                        }

                        string fileType = lessonUrl.Substring(lessonUrl.LastIndexOf(".") + 1);
                        ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                        {
                            FileType = fileType,
                            LocalFilePath = documentPath,
                            Id = lessonLocal.Id,
                            StatusCode = downloadResultStatusCode,
                            TextTracksLocalFilepath = JsonConvert.SerializeObject(localVideoTextTracks)
                    };
                        ViewDownloadListener?.Invoke(this, viewerEventArgs);
                        ViewDownloadListener = null;
                    }
                    catch (Exception)
                    {
                        this.RemoveFromDownloadingCache(lessonLocal.Id);
                        lessonLocal.isLocal = ConvertValue<int>(LessonStatus.Online);
                        List<Lesson> lessonList = new List<Lesson>
                        {
                            lessonLocal
                        };
                        this.SetLessonDetails(lessonList, lessonLocal.Id);
                        ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                        {
                            LocalFilePath = null,
                            StatusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error
                        };
                        ViewDownloadListener?.Invoke(this, viewerEventArgs);
                        ViewDownloadListener = null;
                    }
                });
            }
            else
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Gets all downloaded lessons.
        /// </summary>
        public void GetAllDownloadedLessons()
        {
            Task.Run(() =>
            {
                List<Lesson> savedLessonList = null;
                try
                {
                    savedLessonList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllDownloadedLessons();
                    if (savedLessonList != null && savedLessonList.Count > 0)
                    {
                        this.UpdateDownloadsView(savedLessonList, Status.Success, string.Empty);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    /**
                     * Read database failed due to exception and no lessons in local db. 
                     */
                    this.UpdateDownloadsView(savedLessonList, Status.Failure,
                            ex.getErrorText());
                }
            });
        }

        /// <summary>
        /// Gets the lesson details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public List<Lesson> GetLessonDetails(int id)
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
        /// Gets the secondary content of lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        public void GetSecondaryContentOfLesson(int lessonId)
        {
            Task.Run(() =>
            {
                List<SecondaryContent> secondaryContentList = new List<SecondaryContent>();
                try
                {
                    secondaryContentList = DBAbstractionLayer.Instance().GetDefaultDB().GetSecondaryContentOfLesson(lessonId);
                    if (secondaryContentList != null && secondaryContentList.Count > 0)
                    {
                        this.UpdateLessonDetailsView(secondaryContentList, Status.Success, string.Empty);
                    }
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    this.UpdateLessonDetailsView(secondaryContentList, Status.Failure, ex.getErrorText());
                }
            });
        }

        /// <summary>
        /// Determines whether [is lesson downloading] [the specified lesson identifier].
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>The <see cref="bool"/></returns>
        public bool IsLessonDownloading(int lessonId)
        {
            return this.lessonsDownloadingCache.Contains(lessonId);
        }

        /// <summary>
        /// Opens the lesson on tablet view.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <returns>The <see cref="bool"/></returns>
        public bool OpenLesson(int lessonId, string lessonUrl, string lessonName)
        {
            bool result = true;
            int downloadResultCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Success;
            if (!string.IsNullOrEmpty(lessonUrl))
            {
                Task.Run(async () =>
                {
                    string fileName = GetFilename(lessonUrl);
                    string localFilePath = Xamarin.Forms.DependencyService.Get<IOpenUrl>().IsFileExists(fileName);
                    string documentPath = string.Empty;

                    if (localFilePath == null)
                    {
                        if (CrossConnectivity.Current.IsConnected)
                        {
                            StringConstants.DownloadResultData downloadResult = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(lessonUrl, fileName, lessonId, lessonName, LessonMode.ViewLesson, ViewDownloadProgressListener);
                            documentPath = downloadResult.documentPath;
                            downloadResultCode = downloadResult.statusCode;
                        }
                        else
                        {
                            documentPath = null;
                            downloadResultCode = (int)ErrorHelper.StatusCodes.No_Internet_Connectivity;
                        }
                    }
                    else
                    {
                        documentPath = localFilePath;
                    }

                    string fileType = lessonUrl.Substring(lessonUrl.LastIndexOf(".") + 1);
                    ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                    {
                        ServerUrl = lessonUrl,
                        FileType = fileType,
                        LocalFilePath = documentPath,
                        Id = lessonId,
                        StatusCode = downloadResultCode
                    };
                    ViewPlayListener?.Invoke(this, viewerEventArgs);
                    ViewPlayListener = null;
                });
            }
            else
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Opens the lesson on phone view.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="courseDBPrimaryKey">The course database primary key.</param>
        /// <returns>true if lesson can be opened otherwise false </returns>
        public async Task<bool> OpenLesson(int lessonId, string lessonUrl, string lessonName, int courseDBPrimaryKey)
        {
            bool result = true;
            int downloadResultStatus = (int)ErrorHelper.StatusCodes.Data_Fetch_Success;
            if (!string.IsNullOrEmpty(lessonUrl))
            {
                Lesson lessonLocal = null;
                try
                {
                    lessonLocal = this.GetLessonDetails(lessonId).ElementAt(0);

                    lessonLocal.Id = lessonId;

                    string fileName = GetFilename(lessonLocal.LessonContentUrl);
                    string localFilePath = Xamarin.Forms.DependencyService.Get<IOpenUrl>().IsFileExists(fileName);
                    string documentPath = string.Empty;
                    bool isLocal = false;
                    if (localFilePath == null)
                    {
                        if (CrossConnectivity.Current.IsConnected)
                        {
                            /**
                             * For video not downloaded url refresh is done
                             */
                            bool isRefresh = CheckRefreshBlobUrl(lessonLocal.LessonContentUrl);
                            if (isRefresh)
                            {
                                string validBlobUrl = await this.GetValidBlobUrl(lessonLocal.LessonContentUrl, lessonLocal.Id);
                                lessonLocal.LessonContentUrl = validBlobUrl;
                                this.UpdateAllCoursesLessonUrl(courseDBPrimaryKey);
                            }
                            if (GetFileTypeForLesson(lessonLocal.FileType) != FileType.epub)
                            {
                                documentPath = null;
                                downloadResultStatus = 1;
                            }
                            else
                            {
                                StringConstants.DownloadResultData downloadResultData = await Xamarin.Forms.DependencyService.Get<IOpenUrl>().DownloadFile(lessonLocal.LessonContentUrl, fileName, lessonId, lessonName, LessonMode.ViewLesson, ViewDownloadProgressListener);
                                documentPath = downloadResultData.documentPath;
                                downloadResultStatus = downloadResultData.statusCode;
                            }
                        }
                        else
                        {
                            documentPath = null;
                            downloadResultStatus = (int)ErrorHelper.StatusCodes.No_Internet_Connectivity;
                            result = false;
                            /**
                              * Failed to downloaded file, update the db.
                              */
                            lessonLocal.isLocal = ConvertValue<int>(LessonStatus.Online);
                            List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                            this.SetLessonDetails(lessonList, lessonLocal.Id);
                        }
                    }
                    else
                    {
                        documentPath = localFilePath;
                        isLocal = true;
                    }

                    this.RemoveFromDownloadingCache(lessonLocal.Id);
                    string fileType = fileName.Substring(fileName.LastIndexOf(".") + 1);
                    ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                    {
                        ServerUrl = lessonLocal.LessonContentUrl,
                        FileType = fileType,
                        LocalFilePath = documentPath,
                        Id = lessonLocal.Id,
                        StatusCode = downloadResultStatus,
                        IsLocal = isLocal
                    };

                    ViewPlayListener?.Invoke(this, viewerEventArgs);
                    ViewPlayListener = null;
                }
                catch (Exception)
                {
                    if (lessonLocal != null)
                    {
                        this.RemoveFromDownloadingCache(lessonLocal.Id);
                        if (lessonLocal.isLocal == ConvertValue<int>(LessonStatus.Downloading))
                        {
                            lessonLocal.isLocal = ConvertValue<int>(LessonStatus.Online);
                            List<Lesson> lessonList = new List<Lesson>
                            {
                                lessonLocal
                            };
                            this.SetLessonDetails(lessonList, lessonLocal.Id);
                        }
                    }

                    ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                    {
                        LocalFilePath = null,
                        StatusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error
                    };

                    ViewDownloadListener?.Invoke(this, viewerEventArgs);
                    ViewDownloadListener = null;
                    return false;
                }
            }
            else
            {
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Removes from downloading cache.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        public void RemoveFromDownloadingCache(int lessonId)
        {
            this.lessonsDownloadingCache.Remove(lessonId);
        }

        /// <summary>
        /// Sets the lesson complete.
        /// </summary>
        public void SetLessonComplete()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Sets the lesson details.
        /// </summary>
        /// <param name="lesson">The lesson.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        public void SetLessonDetails(Lesson lesson, int lessonId)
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

        /// <summary>
        /// Sets the lesson details.
        /// </summary>
        /// <param name="lessonList">The lesson list.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        public void SetLessonDetails(List<Lesson> lessonList, int lessonId)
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
        /// Sets the secondary content details.
        /// </summary>
        /// <param name="secondaryContentList">The secondary content list.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        public void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SetSecondaryContentDetails(secondaryContentList, lessonId);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the valid BLOB URL.
        /// </summary>
        /// <param name="lessonBlobUrl">The lesson BLOB URL.</param>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId)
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
        /// Pushes the lesson status.
        /// </summary>
        /// <param name="lessonList"></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> PushLessonStatus(List<CourseItem> lessonList)
        {
            try
            {
                ModulesList prepModuleList = new ModulesList
                {
                    courseModuleStatus = new List<Model.T.CourseModule>()
                };
                foreach (CourseItem item in lessonList)
                {
                    if (item.CompletionPercentage == StringConstants.courseCompletedPercentage)
                    {
                        Model.T.CourseModule cm = new Model.T.CourseModule
                        {
                            id = item.Id,
                            status = lessonCompleted
                        };
                        prepModuleList.courseModuleStatus.Add(cm);
                    }
                }
                CourseModuleResponseList response = await this.UpdateCourseModuleStatus(prepModuleList);
                if (response != null)
                {
                    List<CourseModuleResponse> responseList = response.courseModuleResponseList;
                    if (responseList != null)
                    {
                        DBAbstractionLayer.Instance().GetDefaultDB().ClearSyncState(responseList.Select(c => c.id).ToList(), CourseItemType.Lesson);
                        return Status.Success;
                    }
                    else
                    {
                        return Status.Failure;
                    }
                }
                else
                {
                    //// service returns null on status other than 200
                    return Status.Failure;
                }
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Debug.WriteLine("Error pushing lessons offline data" + ex.Message);
                return Status.Failure;
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Error pushing lessons offline data" + ex.Message);
                return Status.Failure;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error pushing lessons offline data" + ex.Message);
                return Status.Failure;
            }
        }

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        public string GetLessonName(int lessonId)
        {
            return DBAbstractionLayer.Instance().GetDefaultDB().GetLessonName(lessonId);
        }

        /// <summary>
        /// Updates the downloads view.
        /// </summary>
        /// <param name="lessonList">The lesson list.</param>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        internal void UpdateDownloadsView(List<Lesson> lessonList, Status status, string errorText)
        {
            ViewEventArgs<Lesson> viewEventArgs = new ViewEventArgs<Lesson>
            {
                Result = null
            };

            if (lessonList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Lesson>(lessonList);
            }

            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;
            ViewDownloadLessonsListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// Updates the lesson details view.
        /// </summary>
        /// <param name="secondaryContentList">The secondary content list.</param>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        internal void UpdateLessonDetailsView(List<SecondaryContent> secondaryContentList, Status status, string errorText)
        {
            ViewEventArgs<SecondaryContent> viewEventArgs = new ViewEventArgs<SecondaryContent>
            {
                Result = new ObservableCollection<SecondaryContent>(secondaryContentList),
                Status = status,
                ErrorText = errorText
            };
            ViewSecondaryContentListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientLessonManager"/> class from being created.
        /// </summary>
        private ClientLessonManager()
        {
        }

        /// <summary>
        /// Occurs when [view lesson listener].
        /// </summary>
        public event ClientConstants.LessonResponseListener ViewLessonListener;

        /// <summary>
        /// Occurs when [view secondary content listener].
        /// </summary>
        public event ClientConstants.LessonSecondaryContentResponseListener ViewSecondaryContentListener;

        /// <summary>
        /// Occurs when [view download lessons listener].
        /// </summary>
        public event ClientConstants.DownloadLessonsResponseListener ViewDownloadLessonsListener;

        /// <summary>
        /// Occurs when [view play listener].
        /// </summary>
        public event ClientConstants.LessonPlayListener ViewPlayListener;

        /// <summary>
        /// Occurs when [view download listener].
        /// </summary>
        public event ClientConstants.LessonDownloadListener ViewDownloadListener;

        /// <summary>
        /// Occurs when [view download progress listener].
        /// </summary>
        public event ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener;

        /// <summary>
        /// Occurs when [view delete downloaded lesson listener].
        /// </summary>
        public event ClientConstants.LessonDeleteListener ViewDeleteDownloadedLessonListener;

        /// <summary>
        /// The lesson completed
        /// </summary>
        private static string lessonCompleted = "completed";

        /// <summary>
        /// The login object
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// The lessons downloading cache
        /// </summary>
        private readonly HashSet<int> lessonsDownloadingCache = new HashSet<int>();

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientLessonManager> CLessonManager =
            new Lazy<ClientLessonManager>(() => new ClientLessonManager());

        /// <summary>
        /// Updates the deleted lesson view.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="errorText">The error text.</param>
        private void UpdateDeletedLessonView(Status status, string errorText)
        {
            ViewEventArgs<string> viewerEventArgs = new ViewEventArgs<string>
            {
                Status = status,
                ErrorText = errorText
            };
            ViewDeleteDownloadedLessonListener?.Invoke(this, viewerEventArgs);
            ViewDeleteDownloadedLessonListener = null;
        }

        /// <summary>
        /// Formats the URL.
        /// </summary>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <returns></returns>
        private string FormatUrl(string lessonUrl)
        {
            string FormattedLessonUrlWithoutSpace = lessonUrl.Replace(" ", "%20");
            string FormattedLessonUrlWithoutApostrophe = FormattedLessonUrlWithoutSpace.Replace("'", "%27");
            return FormattedLessonUrlWithoutApostrophe;
        }

        /// <summary>
        /// Updates all courses lesson URL.
        /// </summary>
        /// <param name="courseDBPrimaryKey">The course database primary key.</param>
        private void UpdateAllCoursesLessonUrl(int courseDBPrimaryKey)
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
                            List<Lesson> dbLessonList = this.GetLessonDetails(lesson.Id);
                            if (dbLessonList.Count > 0)
                            {
                                Lesson dbLesson = dbLessonList.ElementAt(0);
                                /**
                                 * Updating the lesson which is not downloaded
                                 */
                                //// if (dbLesson.isLocal == Convert.ToInt32(StringConstants.LessonStatus.Online, CultureInfo.InvariantCulture))

                                dbLesson.LessonDownloadUrl = lesson.LessonDownloadUrl;
                                dbLesson.LessonContentUrl = lesson.LessonDownloadUrl;
                                this.SetLessonDetails(dbLesson, lesson.Id);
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
        /// Updates the course module status.
        /// </summary>
        /// <param name="prepModuleList">The prep module list.</param>
        /// <returns></returns>
        private async Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList prepModuleList)
        {
            bool isTokenRefreshed = false;
            int retryCount = 0;
            CourseModuleResponseList response = null;
            do
            {
                try
                {
                    response = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateCourseModuleStatus(prepModuleList);
                    isTokenRefreshed = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Debug.WriteLine("Error pushing lessons offline data" + ex.Message);
                    Status statusCode = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;
                    if (statusCode != Status.Success)
                    {
                        isTokenRefreshed = true;
                        throw;
                    }
                }
            } while (!isTokenRefreshed);
            return response;
        }
    }
}
