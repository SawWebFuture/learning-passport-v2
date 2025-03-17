// ***********************************************************************
// <copyright file="IRestService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Json;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="IRestService" />
    /// </summary>
    internal class IRestService
    {
        /// <summary>
        /// Defines the httpClient
        /// </summary>
        private HttpClient httpClient;

        /// <summary>
        /// Defines the servicesApi
        /// </summary>
        private IServiceRefitApi servicesApi;

        /// <summary>
        /// Defines the LOG_TAG
        /// </summary>
        internal const string LOG_TAG = "IRestService: ";

        /// <summary>
        /// Defines the Locker
        /// </summary>
        private static readonly object Locker = new object();

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<IRestService> RestService =
            new Lazy<IRestService>(() => new IRestService());

        /// <summary>
        /// Prevents a default instance of the <see cref="IRestService"/> class from being created.
        /// </summary>
        private IRestService()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static IRestService Instance => RestService.Value;

        /// <summary>
        /// Gets the services API.
        /// </summary>
        /// <returns></returns>
        private async Task<IServiceRefitApi> GetServicesApi()
        {
            if (this.servicesApi == null)
            {
                try
                {
                    this.httpClient = await DependencyService.Get<IHttpClientHandler>().GetHttpClient(ApiConstants.ApiUrl);
                }
                catch (Exception e)
                {
                    new Manager.ErrorManager.ServiceManagerError("Error on GetServiceAPI " + e.Message + "\n" + e.StackTrace);
                }
                this.servicesApi = Refit.RestService.For<IServiceRefitApi>(this.httpClient);
            }

            return this.servicesApi;
        }

        /// <summary>
        /// Appends immediate stack trace and innerException info, and throws new ServiceManagerError which logs onto AppCenter
        /// </summary>
        /// <param name="message">Custom error message</param>
        /// <param name="ex">Thrown Exception that needs to be handled</param>
        /// <param name="serviceApiCode">The serviceApiCode<see cref="ErrorHelper.EnumRestApi"/></param>
        private void HandleServiceException(string message, Exception ex, ErrorHelper.EnumRestApi serviceApiCode = ErrorHelper.EnumRestApi.None)
        {
            lock (Locker)
            {
                message = LOG_TAG + message + ": " + ex.Message + "\n";
                if (null != ex.StackTrace)
                {
                    message += "StackTrace: " + ex.StackTrace + "\n";
                }
                if (ex.GetType() == typeof(Refit.ApiException))
                {
                    message += "RequestUrl: " + ((Refit.ApiException)ex).Uri;
                }

                Debug.WriteLine(message);
                throw new ErrorManager.ServiceManagerError(message, ex, serviceApiCode);
            }
        }

        /// <summary>
        /// Gets the certificate from service.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public async Task<string> GetCertificateFromService(int courseId)
        {
            string certificateUrl = string.Empty;
            try
            {
                IServiceRefitApi certificateApi = await this.GetServicesApi();
                HttpResponseMessage responseMsg = await certificateApi.GetCertificate(ApiConstants.CourseUri, courseId, "Bearer " + Settings.AuthData);
                string userCoursesResponse = await responseMsg.Content.ReadAsStringAsync();
                certificateUrl = (string)JsonConvert.DeserializeObject(userCoursesResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error getting GetCertificateFromService", ex, ErrorHelper.EnumRestApi.GetCertificate);
            }
            return certificateUrl;
        }

        /// <summary>
        /// Uploads the user image on exam quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="imageDataStreamList">The image data stream list.</param>
        /// <returns></returns>
        internal async Task<Status> UploadUserImageOnExamQuiz(int quizId, List<Stream> imageDataStreamList)
        {
            HttpResponseMessage httpResponseMsg;
            try
            {
                List<Refit.StreamPart> datalist = new List<Refit.StreamPart>();
                Refit.StreamPart streampart = new Refit.StreamPart(imageDataStreamList.ElementAt(0), "userimage.jpg", "image/jpeg");
                IServiceRefitApi submitAnswersApi = await this.GetServicesApi();
                httpResponseMsg = await submitAnswersApi.UploadUserImageOnExamQuiz(ApiConstants.QuizUri, quizId, "Bearer " + Settings.AuthData, streampart);

                if (!httpResponseMsg.StatusCode.Equals(HttpStatusCode.OK))
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post, httpResponseMsg);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error UploadUserImageOnExamQuiz", ex);
            }

            return Status.Success;
        }

        /// <summary>
        /// The GetUserCourses
        /// </summary>
        /// <returns>The <see cref="Task{List{Course}}"/></returns>
        public async Task<List<Course>> GetUserCourses()
        {
            List<Course> courseList = new List<Course>();
            HttpResponseMessage httpResponseMsg;
            try
            {
                IServiceRefitApi organizationApi = await this.GetServicesApi();
                httpResponseMsg = await organizationApi.GetUserCourses(ApiConstants.CourseUri, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string userCoursesResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    //Parse string to get course models
                    JObject coursesModel = JObject.Parse(userCoursesResponse);
                    JArray courses = (JArray)coursesModel["Courses"];

                    foreach (JObject course in courses)
                    {
                        courseList.Add(new Course()
                        {
                            Id = (int)course["ProductId"],
                            Name = (string)course["CourseName"],
                            Description = (string)course["CourseDescription"],
                            Logo = (string)course["CourseImage"],
                            CompletionPercentage = (string)course["CompletionPercentage"] == null ? 0 : ConvertValue<double>((string)course["CompletionPercentage"])
                        });
                    }
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetUserCourses", ex, ErrorHelper.EnumRestApi.GetCourse);
            }
            return courseList;
        }

        /// <summary>
        /// Gets search results from service.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Response model object with required results</returns>
        public async Task<CKBSearchResponse> GetCKBSearchResults(string searchString)
        {
            CKBSearchResponse searchResult = new CKBSearchResponse();
            HttpResponseMessage httpResponseMsg;
            try
            {
                IServiceRefitApi organizationApi = await this.GetServicesApi();
                httpResponseMsg = await organizationApi.GetCKBSearchResults(ApiConstants.SearchApi, searchString, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string searchResponse = await httpResponseMsg.Content.ReadAsStringAsync();

                    // Getting Response From API
                    searchResult = JsonConvert.DeserializeObject<CKBSearchResponse>(searchResponse);
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error in IRestService.GetCKBSearchResult-", ex, ErrorHelper.EnumRestApi.GetCKBSearchResults);
            }

            return searchResult;
        }

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="blobLessonUrl">The blobLessonUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetValidBlobUrl(string blobLessonUrl, int lessonId)
        {
            string validUrl = string.Empty;
            HttpResponseMessage httpResponseMsg;
            try
            {
                JObject lessonBlobUrl = new JObject
                {
                    ["BlobUrl"] = blobLessonUrl
                };

                string jsonBody = lessonBlobUrl.ToString();
                IServiceRefitApi validateBlobApi = await this.GetServicesApi();
                httpResponseMsg = await validateBlobApi.GetValidBlobUrl(ApiConstants.LessonUri, lessonId, "Bearer " + Settings.AuthData, jsonBody);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string blobValidateResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    JObject blobValidateObj = JObject.Parse(blobValidateResponse);
                    string newBlobUrl = (string)blobValidateObj["BlobUrl"];
                    validUrl = newBlobUrl;
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetValidBlobUrl", ex);
            }
            return validUrl;
        }

        /// <summary>
        /// The GetAllLessonValidBlobUrl
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Lesson}}"/></returns>
        public async Task<List<Lesson>> GetAllLessonValidBlobUrl(int courseId)
        {
            string validUrl = string.Empty;
            HttpResponseMessage httpResponseMsg;
            List<Lesson> updatedLessonUrl = new List<Lesson>();
            try
            {
                IServiceRefitApi validateBlobApi = await this.GetServicesApi();
                httpResponseMsg = await validateBlobApi.GetAllLessonValidBlobUrl(ApiConstants.CourseUri, courseId, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string blobValidateResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    object listUpdatedLesson = JsonConvert.DeserializeObject(blobValidateResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    JArray newUrlsArray = (JArray)listUpdatedLesson;
                    foreach (JObject jsonLesson in newUrlsArray)
                    {
                        Lesson lesson = new Lesson
                        {
                            Id = (int)jsonLesson["LessonId"],
                            LessonDownloadUrl = (string)jsonLesson["LessonDownloadURL"]
                        };
                        updatedLessonUrl.Add(lesson);
                    }
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetAllLessonValidBlobUrl", ex);
            }
            return updatedLessonUrl;
        }

        /// <summary>
        /// The GetCourseVideoLessonSecureToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetCourseVideoLessonSecureToken(int courseId)
        {
            string validToken = string.Empty;
            HttpResponseMessage httpResponseMsg;
            try
            {
                IServiceRefitApi getVideoLessonApi = await this.GetServicesApi();
                httpResponseMsg = await getVideoLessonApi.GetVideoLessonSecureToken(ApiConstants.CourseUri, courseId, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string response = await httpResponseMsg.Content.ReadAsStringAsync();
                    JObject tokenValidateObj = JObject.Parse(response);
                    string newToken = (string)tokenValidateObj["Token"];
                    validToken = newToken;
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetCourseVideoLessonSecureToken", ex);
            }
            return validToken;
        }

        /// <summary>
        /// Updates the user profile data.
        /// </summary>
        /// <param name="profileElementList">The profileElementList<see cref="List{UserProfileItem}"/></param>
        /// <returns></returns>
        public async Task<Status> UpdateUserProfileDataAPI(List<UserProfileItem> profileElementList)
        {
            HttpResponseMessage updateUserProfileDataResponse;
            Status updateUserProfileStatus = Status.Success;

            try
            {                
                JObject jsonObject = new JObject();               
                foreach (UserProfileItem profileElement in profileElementList)
                {                  
                    if (profileElement.Type == StringConstants.ProfileMultiSelectType)
                    {
                        if (profileElement.Value != null)
                        {
                            JArray userValues = new JArray();
                            foreach (var item in profileElement.Value as List<string>)
                            {
                                userValues.Add(item);
                            }

                            jsonObject[profileElement.Name] = userValues;
                        }
                        else
                        {
                            jsonObject[profileElement.Name] = null;
                        }
                    }
                    else
                    {
                        JToken userValue = profileElement.Value?.ToString();
                        jsonObject[profileElement.Name] = userValue;
                    }
                }
                
                IServiceRefitApi userProfileApi = await this.GetServicesApi();
                updateUserProfileDataResponse = await userProfileApi.UpdateUserProfileDetails(ApiConstants.ProfileUri, "Bearer " + Settings.AuthData, jsonObject.ToString());
                if (updateUserProfileDataResponse.StatusCode != HttpStatusCode.OK)
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(updateUserProfileDataResponse.RequestMessage?.RequestUri, HttpMethod.Post,
                             updateUserProfileDataResponse, null);

                    if (updateUserProfileDataResponse.StatusCode == HttpStatusCode.PreconditionFailed)
                    {
                        updateUserProfileStatus = Status.InputValidation_Failure;
                    }
                    else
                    {
                        updateUserProfileStatus = Status.Failure;
                    }

                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error UpdateUserProfileData", ex);
            }

            return updateUserProfileStatus;
        }

        /// <summary>
        /// Updates the profile pic.
        /// </summary>
        /// <param name="profilePicData">The profilePicData<see cref="ProfilePicture"/></param>
        /// <returns>Returns the status</returns>
        public async Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData)
        {
            HttpResponseMessage profileUrlResponse;
            string result = string.Empty;
            try
            {
                Refit.StreamPart streampart = new Refit.StreamPart(profilePicData.profileImage, string.Format("profile.{0}", profilePicData.extension), string.Format("image/{0}", profilePicData.extension));
                IServiceRefitApi userProfileApi = await this.GetServicesApi();
                profileUrlResponse = await userProfileApi.UpdateUserProfilePicture(ApiConstants.UpdateProfilePictureUri, "Bearer " + Settings.AuthData, streampart);
                string profileUrlResponseStr = await profileUrlResponse.Content.ReadAsStringAsync();
                string profileUrl = (string)JsonConvert.DeserializeObject(profileUrlResponseStr, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                if (!string.IsNullOrEmpty(profileUrl))
                {
                    result = profileUrl;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error UpdateProfilePicture", ex, ErrorHelper.EnumRestApi.UpdateProfilePicture);
            }

            return result;
        }

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        public async Task<JobApplyStatus> ApplyJob(Job selectedJob)
        {
            HttpResponseMessage httpResponseMsg;
            JobApplyStatus jobApplyStatus = new JobApplyStatus();
            try
            {
                IServiceRefitApi linkedInApplyJobApi = Refit.RestService.For<IServiceRefitApi>(StringConstants.LinkedInApiUrl);
                ApplyJobRequestParam applyJobRequestParam = new ApplyJobRequestParam(selectedJob.Id);
                string jsonData = JsonConvert.SerializeObject(applyJobRequestParam, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                httpResponseMsg = await linkedInApplyJobApi.ApplyJob(ApiConstants.JobApplyUrl, "Bearer " + Settings.AuthData, jsonData);
                if (httpResponseMsg.StatusCode.Equals(HttpStatusCode.Created))
                {
                    jobApplyStatus = JobApplyStatus.Applied;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error while applying job ", ex);
            }

            return jobApplyStatus;
        }

        /// <summary>
        /// Submits the answers to quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswers">The submit answers.</param>
        /// <returns></returns>
        public async Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers)
        {

            JArray questionsArray = JArray.FromObject(submitAnswers);
            JObject submittedQuiz = new JObject
            {
                ["quizId"] = quizId,
                ["submittedAnswers"] = questionsArray
            };
            string jsonBody = submittedQuiz.ToString();
            SubmitQuizResponse submitQuizResponse = null;
            HttpResponseMessage httpResponseMsg;
            try
            {
                IServiceRefitApi submitAnswersApi = await this.GetServicesApi();
                httpResponseMsg = await submitAnswersApi.SubmitAnswersToQuiz(ApiConstants.QuizUri, quizId, "Bearer " + Settings.AuthData, jsonBody);
                if (!httpResponseMsg.StatusCode.Equals(HttpStatusCode.OK))
                {
                    submitQuizResponse = new SubmitQuizResponse { Status = Status.Failure };
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post,
                            httpResponseMsg, null);
                    throw apiException;
                }
                else
                {
                    string submittedQuizResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    submitQuizResponse = JsonConvert.DeserializeObject<SubmitQuizResponse>(submittedQuizResponse);
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error SubmitAnswersToQuiz", ex);
            }

            //TODO: Might need to change this based on experience required
            return submitQuizResponse;
        }

        /// <summary>
        /// Updates the course module status.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <returns></returns>
        public async Task<CourseModuleResponseList> UpdateCourseModuleStatus(ModulesList list)
        {
            HttpResponseMessage httpResponseMsg;
            CourseModuleResponseList responselist = null;
            try
            {
                IServiceRefitApi updateCourseModuleApi = await this.GetServicesApi();
                httpResponseMsg = await updateCourseModuleApi.UpdateCourseModuleStatus(ApiConstants.UpdateCourseModuleUri, "Bearer " + Settings.AuthData, JsonConvert.SerializeObject(list, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None }));
                string responseBody = await httpResponseMsg.Content.ReadAsStringAsync();
                responselist = JsonConvert.DeserializeObject<CourseModuleResponseList>(responseBody, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                if (!httpResponseMsg.StatusCode.Equals(HttpStatusCode.OK))
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post,
                            httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error UpdateCourseModuleStatus", ex);
            }

            return responselist;
        }

        /// <summary>
        /// The GetCourseContent
        /// </summary>
        /// <param name="courseObj">The course object<see cref="Course"/></param>
        /// <returns>The CourseContent<see cref="CourseContent"/></returns>
        public async Task<CourseContent> GetCourseContent(Course courseObj)
        {
            CourseContent courseContent = new CourseContent();
            try
            {
                IServiceRefitApi CourseItemApi = await this.GetServicesApi();
                string result = await CourseItemApi.GetCourseItems(ApiConstants.CourseUriV2, courseObj.Id, "Bearer " + Settings.AuthData);
                JValue learningFlowType = (JValue)JObject.Parse(result)["LearningFlowType"];
                JArray courseItemsArray = (JArray)JObject.Parse(result)["CourseItems"];
                List<CourseItem> responseList = new List<CourseItem>();
                //Extracting each child object inside the response and checking whether it is lesson or quiz
                foreach (JObject serverCourseItem in courseItemsArray)
                {
                    CourseItem newCourseItem = new CourseItem
                    {
                        DisplayOrder = (int)serverCourseItem["DisplayOrder"],
                        CompletionPercentage = (string)serverCourseItem["CompletionPercentage"] == null ? 0 : ConvertValue<double>((string)serverCourseItem["CompletionPercentage"])
                    };
                    string ItemTypeString = (string)serverCourseItem["ItemType"];
                    //If it is type "Lesson" extracting all json response parameters and seting it accordingly in the CourseItem object  
                    if (ItemTypeString.Equals(CourseItemType.Lesson.ToString()))
                    {
                        newCourseItem.ItemType = ConvertValue<int>(CourseItemType.Lesson);
                        JObject serverDataObject = (JObject)serverCourseItem["Data"];
                        newCourseItem.Description = (string)serverDataObject["Description"];
                        newCourseItem.ThumbUrl = (string)serverDataObject["ThumbnailUrl"];
                        if (newCourseItem.ThumbUrl == null || newCourseItem.ThumbUrl == string.Empty || newCourseItem.ThumbUrl == ".jpeg")
                        {
                            newCourseItem.ThumbUrl = LessonFallbackIcon;
                        }

                        newCourseItem.Title = (string)serverDataObject["Title"];
                        newCourseItem.LessonData = new Lesson();
                        newCourseItem.Id = (int)serverDataObject["Id"];
                        newCourseItem.LessonData.LessonDownloadUrl = (string)serverDataObject["DownloadUrl"];
                        newCourseItem.LessonData.LessonContentUrl = (string)serverDataObject["Url"];                        
                        newCourseItem.LessonData.AuxPdfUrl = (string)serverDataObject["AuxPdfUrl"];
                        newCourseItem.LessonData.AuxPptUrl = (string)serverDataObject["AuxPptUrl"];
                        newCourseItem.LessonData.AuxVideoUrl = (string)serverDataObject["AuxVideoUrl"];
                        newCourseItem.LessonData.AuxWordUrl = (string)serverDataObject["AuxWordUrl"];
                        newCourseItem.LessonData.AuxZipUrl = (string)serverDataObject["AuxZipUrl"];
                        newCourseItem.LessonData.TotalDuration = (string)serverDataObject["TotalDuration"];
                        newCourseItem.LessonData.Tags = (string)serverDataObject["Tags"];
                        newCourseItem.LessonData.IsChild = (bool)serverDataObject["IsChild"];
                        newCourseItem.LessonData.FileType = (string)serverDataObject["FileType"];
                        newCourseItem.LessonData.VideoTextTracks = (string)serverDataObject["VideoTextTracks"];
                        if (newCourseItem.LessonData.FileType == "Audio")
                        {
                            newCourseItem.ThumbUrl = IconConstantsHelper.audio_thumbImage;
                        }

                        responseList.Add(newCourseItem);
                    }
                    //the other type is quiz so extracting all json response parameters and seting it accordingly in the CourseItem object  
                    else if (ItemTypeString.Equals(CourseItemType.Quiz.ToString()))
                    {
                        JObject serverDataObject = (JObject)serverCourseItem["Data"];
                        JObject serverQuizDataObject = (JObject)serverDataObject["QuizData"];
                        JArray serverQuestionsDataObject = (JArray)serverDataObject["Questions"];
                        newCourseItem.ItemType = ConvertValue<int>(CourseItemType.Quiz);
                        newCourseItem.Description = (string)serverQuizDataObject["Description"];

                        newCourseItem.Title = (string)serverQuizDataObject["Title"];
                        newCourseItem.QuizData = new Quiz();
                        newCourseItem.Id = (int)serverQuizDataObject["Id"];
                        newCourseItem.QuizData.TotalScore = (string)serverQuizDataObject["TotalScore"];
                        newCourseItem.QuizData.QuestionIds = (string)serverQuizDataObject["QuestionIds"];
                        newCourseItem.QuizData.StartTime = (string)serverQuizDataObject["StartTime"];
                        newCourseItem.QuizData.EndTime = (string)serverQuizDataObject["EndTime"];
                        newCourseItem.QuizData.IsCertificationKc = (bool)serverQuizDataObject["IsCertificationKc"];
                        newCourseItem.QuizData.IsShuffleQuestions = (bool)serverQuizDataObject["IsShuffleQuestions"];
                        newCourseItem.QuizData.MaxQuestionsOnShuffle = (int)serverQuizDataObject["MaxQuestionsOnShuffle"];
                        // newCourseItem.QuizData.CanRetakeQuiz = (bool)serverQuizDataObject["CanRetakeQuiz"];
                        newCourseItem.QuizData.IsAnswerCorrectnessHidden = (bool)serverQuizDataObject["IsAnswerCorrectnessHidden"];
                        newCourseItem.QuizData.MessageOnQuizEnd = (string)serverQuizDataObject["MessageOnQuizEnd"];
                        newCourseItem.QuizData.ReminderBeforeDays = (int)serverQuizDataObject["ReminderBeforeDays"];
                        newCourseItem.QuizData.IsSurvey = (bool)serverQuizDataObject["IsSurvey"];
                        QuizType quizType = (QuizType)Enum.Parse(typeof(QuizType), (string)(serverQuizDataObject["QuizType"]));
                        newCourseItem.QuizData.QuizType = ConvertValue<int>(quizType);

                        string thumbUrl = (quizType == QuizType.Exam) ? ExamThumbnail : QuizFallbackIcon;
                        newCourseItem.ThumbUrl = thumbUrl;

                        newCourseItem.QuizData.PassPercentage = ConvertValue<double>((string)serverQuizDataObject["PassingPercent"]);
                        newCourseItem.QuizData.Score = ConvertValue<double>((string)serverQuizDataObject["Score"]);
                        newCourseItem.QuizData.NumOfAllowedAttempts = (int)serverQuizDataObject["NumOfAttempts"];
                        newCourseItem.QuizData.NumOfUserAttempts = (int)serverQuizDataObject["NumOfUserAttempts"];

                        newCourseItem.QuizData.QuizQuestions = new List<Question>();
                        //Extracting all quiz questions and inserting one by one into the CourseItem's Quiz's QuestionsList 
                        foreach (JObject quizQuestion in serverQuestionsDataObject)
                        {
                            Question newQuestion = new Question
                            {
                                Id = (int)quizQuestion["Id"],
                                QuestionTypeId = (int)quizQuestion["QuestionTypeId"],
                                QuestionContent = (string)quizQuestion["QuestionContent"],
                                AnswerOptions = (string)quizQuestion["AnswerOptions"],
                                Answer = (quizType == QuizType.Exam) ? string.Empty : (string)quizQuestion["Answer"],                                
                                IsCorrect = (!string.IsNullOrEmpty((string)quizQuestion["IsCorrect"])) ? (bool)quizQuestion["IsCorrect"] : false,
                                IsShuffleAnswers = (bool)quizQuestion["IsShuffleAnswers"]
                            };
                            newCourseItem.QuizData.QuizQuestions.Add(newQuestion);
                        }

                        responseList.Add(newCourseItem);
                    }
                    else if (ItemTypeString.Equals("Certificate"))
                    {
                        JObject serverDataObject = (JObject)serverCourseItem["Data"];
                        courseObj.CertificateUrl = (string)serverDataObject["URL"];
                        string certificateStatus = (string)serverDataObject["Availability"];
                        CertificateStatus certificateAvailability = (CertificateStatus)System.Enum.Parse(typeof(CertificateStatus), certificateStatus);
                        courseObj.CertificateAvailable = ConvertValue<int>(certificateAvailability);
                    }
                }

                courseContent.CourseItems = responseList;
                courseContent.LearningFlowType = (bool)learningFlowType;
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error getting courseItems by course id", ex, ErrorHelper.EnumRestApi.GetCourseContent);
            }

            return courseContent;
        }

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{ServerForumComment}}"/></returns>
        public async Task<List<ServerForumComment>> GetForumCommentsForLesson(int lessonId)
        {
            HttpResponseMessage httpResponseMsg;
            List<ServerForumComment> forumCommentsList = null;
            try
            {
                IServiceRefitApi forumCommentApi = await this.GetServicesApi();
                httpResponseMsg = await forumCommentApi.GetForumCommentsForLesson(ApiConstants.LessonUri, lessonId, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string forumCommentResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    forumCommentsList = (List<ServerForumComment>)JsonConvert.DeserializeObject<IEnumerable<ServerForumComment>>(forumCommentResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetForumCommentsForLesson", ex, ErrorHelper.EnumRestApi.ForumCommentResult);
            }
            return forumCommentsList;
        }

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <returns>The <see cref="Task{ServerForumComment}"/></returns>
        public async Task<ServerForumComment> SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost)
        {
            HttpResponseMessage httpResponseMsg;
            ServerForumComment forumCommentInfo = null;
            try
            {
                JObject submittedForumComment = new JObject
                {
                    ["PostMessage"] = postMessage,
                    ["ParentPost"] = parentPost
                };

                string jsonBody = submittedForumComment.ToString();

                IServiceRefitApi forumCommentApi = await this.GetServicesApi();
                httpResponseMsg = await forumCommentApi.SubmitForumCommentForLesson(ApiConstants.LessonUri, lessonId, "Bearer " + Settings.AuthData, jsonBody);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string forumCommentResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    forumCommentInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<ServerForumComment>(forumCommentResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error SubmitForumCommentForLesson", ex, parentPost == null ? ErrorHelper.EnumRestApi.ForumCommentPost : ErrorHelper.EnumRestApi.ForumReplyCommentPost);
            }
            return forumCommentInfo;
        }

        /// <summary>
        /// Submits the page view event analytics.
        /// </summary>
        /// <param name="pageViewAnalyticsDataList">The page view analytics data list.</param>
        /// <returns></returns>
        public async Task<Status> SubmitPageViewEventAnalytics(List<PageViewAnalyticsData> pageViewAnalyticsDataList)
        {

            HttpResponseMessage httpResponseMsg;
            try
            {
                string jsonBody = JsonConvert.SerializeObject(new
                {
                    ActivityAndUsageDataEntries = pageViewAnalyticsDataList
                }, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

                IServiceRefitApi pageViewEventAnalyticsApi = await this.GetServicesApi();
                httpResponseMsg = await pageViewEventAnalyticsApi.SubmitPageViewEventAnalytics(ApiConstants.PageViewEventAnalyticsApi, "Bearer " + Settings.AuthData, jsonBody);

                if (httpResponseMsg.StatusCode != HttpStatusCode.OK)
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post,
                            httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error SubmitPageViewEventAnalytics", ex);
            }

            return Status.Success;
        }

        /// <summary>
        /// Gets the un registered courses.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Category>> GetRegisteredCategoriesData()
        {
            List<Category> responseList = new List<Category>();
            try
            {
                IServiceRefitApi RegisteredCourseDataApi = await this.GetServicesApi();
                HttpResponseMessage httpResponseMsg;
                httpResponseMsg = await RegisteredCourseDataApi.GetCoursesData(ApiConstants.CourseUri, Enum.GetName(typeof(EnumHelper.CourseRegistrationStatus), EnumHelper.CourseRegistrationStatus.Registered), "Bearer " + Settings.AuthData);
                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string result = await httpResponseMsg.Content.ReadAsStringAsync();
                    //Getting Responce From API
                    object jsonResponce = JsonConvert.DeserializeObject(result, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    //Converting responce to Array of JObject
                    JArray offerCoursesArray = (JArray)((JObject)jsonResponce)["Categories"];
                    foreach (JObject offerCourseItem in offerCoursesArray)
                    {
                        Category category = new Category
                        {
                            Id = (int)offerCourseItem["CategoryId"],
                            Name = (string)offerCourseItem["CategoryName"],
                            Description = (string)offerCourseItem["CategoryDescription"],
                            Logo = (string)offerCourseItem["CategoryImage"],
                            categoryCourses = new List<CategoryCourse>()
                        };
                        JArray serverCourseArray = (JArray)offerCourseItem["Courses"];

                        foreach (JObject serverCourseItem in serverCourseArray)
                        {
                            Course course = new Course
                            {
                                Id = (int)serverCourseItem["ProductId"],
                                Name = (string)serverCourseItem["CourseName"],
                                Description = (string)serverCourseItem["CourseDescription"],
                                Logo = (string)serverCourseItem["CourseImage"],
                                CourseItemCount = (int)serverCourseItem["CourseItemCount"],
                                CompletionPercentage = (string)serverCourseItem["CompletionPercentage"] == null ? 0 :
                                ConvertValue<double>((string)serverCourseItem["CompletionPercentage"]),
                                RegistrationStatus = (bool)serverCourseItem["IsRegistered"],
                                LastLessonId = 0
                            };

                            CategoryCourse categoryCourse = new CategoryCourse
                            {
                                Course = course,
                                Category = category
                            };
                            category.categoryCourses.Add(categoryCourse);

                        }

                        if (category.categoryCourses.Count != 0)
                        {
                            responseList.Add(category);
                        }
                    }
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                       httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Refit.ApiException ex)
            {
                if (ex.StatusCode == HttpStatusCode.NoContent)
                {
                    this.HandleServiceException("Error getting all registered courses", ex, ErrorHelper.EnumRestApi.GetCourse);
                }
                else
                {
                    this.HandleServiceException("Error getting all registered courses", ex);
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error getting all registered courses", ex);
            }
            return responseList;
        }

        /// <summary>
        /// Gets the un registered courses.
        /// </summary>
        /// <returns></returns>
        public async Task<List<Category>> GetUnRegisteredCourses()
        {
            List<Category> responseList = new List<Category>();
            try
            {
                HttpResponseMessage httpResponseMsg;

                IServiceRefitApi UnRegisteredCourseApi = await this.GetServicesApi();

                httpResponseMsg = await UnRegisteredCourseApi.GetAllModuleCourses(ApiConstants.CourseUri, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string result = await httpResponseMsg.Content.ReadAsStringAsync();
                    //Getting Responce From API
                    object jsonResponce = JsonConvert.DeserializeObject(result, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    //Converting responce to Array of JObject
                    JArray offerCoursesArray = (JArray)((JObject)jsonResponce)["Categories"];
                    foreach (JObject offerCourseItem in offerCoursesArray)
                    {
                        Category category = new Category
                        {
                            Id = (int)offerCourseItem["CategoryId"],
                            Name = (string)offerCourseItem["CategoryName"],
                            Description = (string)offerCourseItem["CategoryDescription"],
                            Logo = (string)offerCourseItem["CategoryImage"],
                            categoryCourses = new List<CategoryCourse>()
                        };
                        JArray serverCourseArray = (JArray)offerCourseItem["Courses"];

                        foreach (JObject serverCourseItem in serverCourseArray)
                        {
                            Course course = new Course
                            {
                                Id = (int)serverCourseItem["ProductId"],
                                Name = (string)serverCourseItem["CourseName"],
                                Description = (string)serverCourseItem["CourseDescription"],
                                Logo = (string)serverCourseItem["CourseImage"],
                                CourseItemCount = (int)serverCourseItem["CourseItemCount"],
                                CompletionPercentage = (string)serverCourseItem["CompletionPercentage"] == null ? 0 :
                            ConvertValue<double>((string)serverCourseItem["CompletionPercentage"]),
                                RegistrationStatus = (bool)serverCourseItem["IsRegistered"]
                            };

                            CategoryCourse categoryCourse = new CategoryCourse
                            {
                                Course = course,
                                Category = category
                            };
                            category.categoryCourses.Add(categoryCourse);
                        }

                        if (category.categoryCourses.Count != 0)
                        {
                            responseList.Add(category);
                        }
                    }
                }
                else if (httpResponseMsg.StatusCode != HttpStatusCode.NoContent)
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                      httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error getting all module courses", ex);
            }
            return responseList;
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns></returns>
        public async Task<Status> RegisterCourse(Course courseData)
        {
            HttpResponseMessage httpResponseMsg;
            try
            {
                IServiceRefitApi registerCourseApi = await this.GetServicesApi();
                httpResponseMsg = await registerCourseApi.RegisterCourse(ApiConstants.CourseUri, courseData.Id, "Bearer " + Settings.AuthData);

                if (httpResponseMsg.StatusCode != HttpStatusCode.OK)
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Post,
                            httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error " + "Error while registering course", ex);
            }

            return Status.Success;
        }

        /// <summary>
        /// The GetAllNotificationsForUser
        /// </summary>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{List{Notification}}"/></returns>
        public async Task<List<Notification>> GetAllNotificationsForUser(bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            DateTime pageTime = DateTime.UtcNow;
            bool allPagesParsed = false;

            List<Notification> notifications = new List<Notification>();

            do
            {
                //// Not catching exceptions, as if there was an issue in paginated API call, throwing the same error to the caller
                NotificationServiceResponseEntity responseEntity = await this.GetNotificationsForUser(pageTime, adminOnlyNotifications, retrieveAnnouncementsOnly);

                if (!string.IsNullOrWhiteSpace(responseEntity.Error) && responseEntity.Error.Equals(HttpStatusCode.NoContent.ToString()) && responseEntity.NextPageEntity == null)
                {
                    //// There was no more content in the API call...
                    allPagesParsed = true;
                }
                else if (responseEntity.NextPageEntity == null || string.IsNullOrWhiteSpace(responseEntity.NextPageEntity.NextPageLink))
                {
                    allPagesParsed = true;
                }
                else
                {
                    //// There is some content passed. Extract the next link timestamp and update the variable
                    pageTime = UtilityHelper.ExtractTimeStampFromPaginatedObject(responseEntity.NextPageEntity.NextPageLink);
                }

                //// Add notifications to list
                if (responseEntity.Notifications != null)
                {
                    foreach (ServerNotificationEntity serverElement in responseEntity.Notifications)
                    {
                        notifications.Add(new Notification(serverElement));
                    }
                }

            } while (!allPagesParsed);

            return notifications;
        }

        /// <summary>
        /// The GetNotificationsForUser
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="adminOnlyNotifications">The adminOnlyNotifications<see cref="bool"/></param>
        /// <param name="retrieveAnnouncementsOnly">The retrieveAnnouncementsOnly<see cref="bool"/></param>
        /// <returns>The <see cref="Task{NotificationServiceResponseEntity}"/></returns>
        public async Task<NotificationServiceResponseEntity> GetNotificationsForUser(DateTime createdBefore, bool adminOnlyNotifications, bool retrieveAnnouncementsOnly)
        {
            HttpResponseMessage httpResponseMsg;
            NotificationServiceResponseEntity responseEntity = null;

            try
            {
                IServiceRefitApi notificationApi = await this.GetServicesApi();
                httpResponseMsg = await notificationApi.GetNotifications(ApiConstants.NotificationsUrl, "Bearer " + Settings.AuthData, Convert.ToString(createdBefore, CultureInfo.InvariantCulture), adminOnlyNotifications, retrieveAnnouncementsOnly);

                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    string notificationsResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    responseEntity = (NotificationServiceResponseEntity)JsonConvert.DeserializeObject<NotificationServiceResponseEntity>(notificationsResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                }
                else if (httpResponseMsg.StatusCode == HttpStatusCode.NoContent)
                {
                    responseEntity = new NotificationServiceResponseEntity
                    {
                        Error = HttpStatusCode.NoContent.ToString(),
                        NextPageEntity = null,
                        Notifications = null
                    };
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get,
                        httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetNotificationsForUser", ex, ErrorHelper.EnumRestApi.GetNotifications);
            }
            return responseEntity;
        }

        /// <summary>
        /// This function takes in a list of NotificationStatusUpdates and calls the service that updates the status of these notifications
        /// on the server side. Exception is thrown when it fails to update anything at all. Otherwise a list of NotificationStatusUpdateResponse
        /// is returned, that contains response information for each update.
        /// Called should handle thrown exceptions and null return value
        /// </summary>
        /// <param name="notificationStatusUpdates"></param>
        /// <returns></returns>
        public async Task<List<NotificationStatusUpdateResponse>> UpdateNotificationStatus(List<NotificationStatusUpdate> notificationStatusUpdates)
        {
            if (notificationStatusUpdates == null || notificationStatusUpdates.Count == 0)
            {
                return null;
            }

            HttpResponseMessage updateNotificationStatusResponse;
            List<NotificationStatusUpdateResponse> response = null;
            Dictionary<int, int> serverToLocalIdMap;
            try
            {
                string jsonstr = "{\"NotificationList\":[";
                serverToLocalIdMap = new Dictionary<int, int>();
                foreach (NotificationStatusUpdate statusUpdate in notificationStatusUpdates)
                {
                    jsonstr = string.Concat(jsonstr, "{\"", "id", "\":", statusUpdate.NotificationId, ",");
                    jsonstr = string.Concat(jsonstr, "\"", "status", "\":\"", Enum.GetName(typeof(EnumHelper.NotificationStatus), statusUpdate.Status), "\"},");
                    serverToLocalIdMap.Add(statusUpdate.NotificationId, statusUpdate._id);
                }
                jsonstr = string.Concat(jsonstr, "]}");

                IServiceRefitApi notificationStatusApi = await this.GetServicesApi();
                updateNotificationStatusResponse = await notificationStatusApi.UpdateNotificationStatus(ApiConstants.NotificationsUrl, "Bearer " + Settings.AuthData, jsonstr);

                if (updateNotificationStatusResponse.StatusCode == HttpStatusCode.OK || updateNotificationStatusResponse.StatusCode == HttpStatusCode.PartialContent)
                {
                    string responseString = updateNotificationStatusResponse.Content.ReadAsStringAsync().Result;
                    response = JsonConvert.DeserializeObject<List<NotificationStatusUpdateResponse>>(responseString, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    foreach (NotificationStatusUpdateResponse statusUpdateResponse in response)
                    {
                        if (serverToLocalIdMap.ContainsKey(statusUpdateResponse.Id))
                        {
                            serverToLocalIdMap.TryGetValue(statusUpdateResponse.Id, out int temp);
                            statusUpdateResponse._id = temp;
                        }
                    }
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(updateNotificationStatusResponse.RequestMessage?.RequestUri, HttpMethod.Put,
                        updateNotificationStatusResponse, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error UpdateNotificationStatus", ex);
            }
            return response;
        }

        /// <summary>
        /// Gets the user profile details.
        /// </summary>
        /// <returns></returns>
        public async Task<List<UserProfileItem>> GetUserProfileDetailsAPI()
        {
            List<UserProfileItem> userProfileDetailsResponse = null;
            HttpResponseMessage userProfileResponse;

            try
            {
                IServiceRefitApi userProfileFieldsApi = await this.GetServicesApi();
                userProfileResponse = await userProfileFieldsApi.GetUserProfileFields(ApiConstants.ProfileUriV2, "Bearer " + Settings.AuthData);
                if (userProfileResponse.StatusCode == HttpStatusCode.OK)
                {
                    string userProfileFields = userProfileResponse.Content.ReadAsStringAsync().Result;
                    UserProfileModel userProfileModelResponse = JsonConvert.DeserializeObject<UserProfileModel>(userProfileFields);
                    userProfileDetailsResponse = userProfileModelResponse?.ProfileFields;
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(userProfileResponse.RequestMessage?.RequestUri, HttpMethod.Get, userProfileResponse, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                this.HandleServiceException("Error GetUserProfileFields", ex);
            }
            return userProfileDetailsResponse;
        }

        /// <summary>
        /// The GetCourseMetaContent
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public async Task<CourseMetaContent> GetCourseMetaContent(int courseId)
        {
            HttpResponseMessage httpResponseMsg;
            CourseMetaContent courseMetaContent = null;
            try
            {
                var courseMetaContentApi = await GetServicesApi();
                httpResponseMsg = await courseMetaContentApi.GetCourseMetaData(ApiConstants.CourseUri, courseId, "Bearer " + Settings.AuthData);
                if (httpResponseMsg.StatusCode == HttpStatusCode.OK)
                {
                    var CoursesResponse = await httpResponseMsg.Content.ReadAsStringAsync();
                    courseMetaContent = (CourseMetaContent)JsonConvert.DeserializeObject<CourseMetaContent>(CoursesResponse, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                }
                else
                {
                    Refit.ApiException apiException = await Refit.ApiException.Create(httpResponseMsg.RequestMessage?.RequestUri, HttpMethod.Get, httpResponseMsg, null);
                    throw apiException;
                }
            }
            catch (Exception ex)
            {
                HandleServiceException("Error GetCourseMetaContent", ex, ErrorHelper.EnumRestApi.GetCoursesMetaContent);
            }
            return courseMetaContent;
        }
    }
}
