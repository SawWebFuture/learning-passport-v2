// ***********************************************************************
// <copyright file="ClientConfigurationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Manager.ClientManager.ExternalAuthenticationProviders;
    using MEC_Mobile.Model;
    using MEC_Mobile.Model.CKBModels;
    using MEC_Mobile.Model.T;
    using Plugin.Connectivity;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;
    using static MEC_Mobile.Manager.ClientManager.ClientConstants;

    /// <summary>
    /// Defines the <see cref="ClientConfigurationManager" />
    /// </summary>
    public class ClientConfigurationManager : IClientConfigurationManager
    {
        /// <summary>
        /// Defines the loginObject
        /// </summary>
        private readonly IClientLoginManager loginObject;

        /// <summary>
        /// Defines the lessonsDownloadingCache
        /// </summary>
        private readonly HashSet<int> lessonsDownloadingCache = new HashSet<int>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientConfigurationManager"/> class.
        /// </summary>
        /// <param name="typeOfLogin">The typeOfLogin<see cref="LoginFlowType"/></param>
        public ClientConfigurationManager(LoginFlowType typeOfLogin)
        {
            if (identityProviders.Equals(IdentityProvider.PHONE))
            {
                this.loginObject = DependencyService.Get<IClientLoginManager>();
                if (this.loginObject == null)
                {
                    AuthenticationProvider authenticationProvider = new AuthenticationProvider();
                    this.loginObject = authenticationProvider.GetLoginObject(identityProviders);
                }
            }
            else
            {
                AuthenticationProvider authenticationProvider = new AuthenticationProvider();
                this.loginObject = authenticationProvider.GetLoginObject(identityProviders);
            }
        }

        /// <summary>
        /// The InitializeLogin
        /// </summary>
        public void InitializeLogin()
        {
            this.loginObject.InitializeLogin();
        }

        /// <summary>
        /// The AcquireLoginTokenWithoutUserInput
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        public async Task AcquireLoginTokenWithoutUserInput()
        {
            await this.loginObject.AcquireLoginTokenWithoutUserInput();
        }

        /// <summary>
        /// The Login
        /// </summary>
        /// <param name="additionalParameters">The additionalParameters<see cref="object"/></param>
        /// <param name="languageCode">Language Code</param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public Task<string> Login(object additionalParameters, string languageCode)
        {
            return this.loginObject.Login(additionalParameters, languageCode);
        }

        /// <summary>
        /// Refresh the token
        /// </summary>
        /// <returns>Refresh a task to refresh the current token</returns>
        public async Task RefreshToken()
        {
            await this.loginObject.RefreshToken();
        }

        /// <summary>
        /// The GetMessages
        /// </summary>
        public void GetMessages()
        {
            return;
        }

        /// <summary>
        /// The ReceiveMessages
        /// </summary>
        public void ReceiveMessages()
        {
            return;
        }

        /// <summary>
        /// The SendMessage
        /// </summary>
        public void SendMessage()
        {
            return;
        }

        /// <summary>
        /// The TokenRefreshRequired
        /// </summary>
        /// <param name="ex">The ex<see cref="Exception"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool TokenRefreshRequired(Exception ex)
        {
            return this.loginObject.TokenRefreshRequired(ex);
        }

        /// <summary>
        /// The DeleteLocalFile
        /// </summary>
        /// <param name="localFilePath">The localFilePath<see cref="string"/></param>
        public void DeleteLocalFile(string localFilePath)
        {
            return;
        }

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="callback">The callback<see cref="QuizQuestionsResponseListener"/></param>
        public void GetQuizQuestions(int quizId, QuizQuestionsResponseListener callback)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.ViewQuizQuestionsListener += callback;
            clientQuizManager.GetQuizQuestions(quizId);
        }

        /// <summary>
        /// Un register get quiz questions listener.
        /// </summary>
        /// <param name="callback">The callback.</param>
        public void UnRegisterGetQuizQuestions(ClientConstants.QuizQuestionsResponseListener callback)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.ViewQuizQuestionsListener -= callback;
        }

        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage, int quizType)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            return clientQuizManager.SubmitAnswersToQuiz(quizId, submitAnswers, completionPercentage, quizType);
        }

        /// <summary>
        /// Saves the user quiz attempt to local database.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">The submit answer.</param>
        /// <param name="completionPercentage">The completion percentage.</param>
        /// <returns></returns>
        public Status SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            return clientQuizManager.SaveUserQuizAttempt(quizId, submitAnswer, completionPercentage);
        }

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateLocalUserScore(double score, int quizId)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.UpdateLocalUserScore(score, quizId);
        }

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateExamAttempts(int userAttempts, int quizId)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.UpdateExamAttempts(userAttempts, quizId);
        }

        /// <summary>
        /// Deletes the temporary user images for exam.
        /// </summary>
        public void DeleteTempUserImagesForExam()
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            clientQuizManager.DeleteTempUserImagesForExam();
        }

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public int GetNumberOfQuizQuestions(int quizId)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            return clientQuizManager.GetNumberOfQuizQuestions(quizId);
        }

        /// <summary>
        /// Uploads the user image on exam quiz.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public Task<Status> UploadUserImageOnExamQuiz(int quizId)
        {
            IClientQuizManager clientQuizManager = ClientQuizManager.Instance;
            return clientQuizManager.UploadUserImageOnExamQuiz(quizId);
        }

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <param name="callback">The callback<see cref="JobResponseListener"/></param>
        /// <returns>The <see cref="Task"/></returns>
        public Task GetAllJobs(int start, int count, JobResponseListener callback)
        {
            IClientJobManager clientJobManager = ClientJobManager.Instance;
            clientJobManager.ViewJobListener -= callback;
            clientJobManager.ViewJobListener += callback;
            return clientJobManager.GetAllJobs(start, count);
        }

        /// <summary>
        /// The GetJobDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> GetJobDetails(int Id)
        {
            IClientJobManager clientJobManager = ClientJobManager.Instance;
            return clientJobManager.GetJobDetails(Id);
        }

        /// <summary>
        /// The ApplyJob
        /// </summary>
        /// <param name="selectedJob">The selectedJob<see cref="Job"/></param>
        /// <returns>The <see cref="Task{JobApplyStatus}"/></returns>
        public Task<JobApplyStatus> ApplyJob(Job selectedJob)
        {
            IClientJobManager clientJobManager = ClientJobManager.Instance;
            return clientJobManager.ApplyJob(selectedJob);
        }

        /// <summary>
        /// The RegisterJobResponseListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="JobResponseListener"/></param>
        public void RegisterJobResponseListener(JobResponseListener callBack)
        {
            IClientJobManager clientJobManager = ClientJobManager.Instance;
            clientJobManager.ViewJobListener -= callBack;
            clientJobManager.ViewJobListener += callBack;
        }

        /// <summary>
        /// The UnregisterJobResponseListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="JobResponseListener"/></param>
        public void UnregisterJobResponseListener(JobResponseListener callBack)
        {
            IClientJobManager clientJobManager = ClientJobManager.Instance;
            clientJobManager.ViewJobListener -= callBack;
        }

        /// <summary>
        /// The GetUserStatus
        /// </summary>
        /// <returns>The <see cref="Task{ClientConfigUserResponse}"/></returns>
        public Task<ClientConfigUserResponse> GetUserStatus()
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetLoginObjectType(this.loginObject);
            return clientCourseManager.GetUserStatus();
        }

        /// <summary>
        /// The GetRegisteredLocalCourses
        /// </summary>
        /// <param name="callback">The callback<see cref="CourseResponseListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public Task<bool> GetRegisteredLocalCourses(CourseResponseListener callback)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetLoginObjectType(this.loginObject);
            clientCourseManager.ViewCourseListener -= callback;
            clientCourseManager.ViewCourseListener += callback;
            return clientCourseManager.GetRegisteredLocalCourses();
        }

        /// <summary>
        /// The GetRegisteredCourses
        /// </summary>
        /// <param name="callback">The callback<see cref="CourseResponseListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public Task<bool> GetRegisteredCourses(CourseResponseListener callback)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetLoginObjectType(this.loginObject);
            clientCourseManager.ViewCourseListener -= callback;
            clientCourseManager.ViewCourseListener += callback;
            return clientCourseManager.GetRegisteredCourses();
        }

        /// <summary>
        /// The DownloadCourse
        /// </summary>
        public void DownloadCourse()
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.DownloadCourse();
        }

        /// <summary>
        /// The UnRegisterCourseListener
        /// </summary>
        /// <param name="callback">The callback<see cref="CourseResponseListener"/></param>
        public void UnRegisterCourseListener(CourseResponseListener callback)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.ViewCourseListener -= callback;
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(Course course, int OrganizationValue)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetCourseDetails(course, OrganizationValue);
        }

        /// <summary>
        /// The SetCourseDetails
        /// </summary>
        /// <param name="courses">The courses<see cref="List{Course}"/></param>
        /// <param name="OrganizationValue">The OrganizationValue<see cref="int"/></param>
        public void SetCourseDetails(List<Course> courses, int OrganizationValue)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetCourseDetails(courses, OrganizationValue);
        }

        /// <summary>
        /// The UpdateCourseModuleStatus
        /// </summary>
        /// <param name="list">The list<see cref="ModulesList"/></param>
        /// <returns>The <see cref="Task{CourseCompletionPercentageResponse}"/></returns>
        public Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            return clientCourseManager.UpdateCourseModuleStatus(list);
        }

        /// <summary>
        /// The UpdateCourseToken
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <param name="token">The token<see cref="string"/></param>
        /// <param name="timestamp">The timestamp<see cref="double"/></param>
        public void UpdateCourseToken(int courseId, string token, double timestamp)
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            clientCourseMgr.UpdateCourseToken(courseId, token, timestamp);
        }

        /// <summary>
        /// Gets the course by identifier.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public Course GetCourseDetails(int courseId)
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return clientCourseMgr.GetCourseDetails(courseId);
        }

        /// <summary>
        /// The GetAllDownloadedLessons
        /// </summary>
        /// <param name="callBack">The callBack<see cref="DownloadLessonsResponseListener"/></param>
        public void GetAllDownloadedLessons(DownloadLessonsResponseListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadLessonsListener -= callBack;
            clientLessonManager.ViewDownloadLessonsListener += callBack;
            clientLessonManager.GetAllDownloadedLessons();
        }

        /// <summary>
        /// The GetAllDownloadedCourseItems
        /// </summary>
        /// <param name="callBack">The callBack<see cref="DownloadCourseItemResponseListener"/></param>
        public void GetAllDownloadedCourseItems(DownloadCourseItemResponseListener callBack)
        {
            /* IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
             clientLessonManager.ViewDownloadLessonsListener -= callBack;
             clientLessonManager.ViewDownloadLessonsListener += callBack;
             clientLessonManager.GetAllDownloadedLessons();*/

            IClientCourseContentManager clientCourseContentManager = ClientCourseContentManager.Instance;
            clientCourseContentManager.ViewDownloadCourseItemListener -= callBack;
            clientCourseContentManager.ViewDownloadCourseItemListener += callBack;
            clientCourseContentManager.GetDownloadedCourseItemLessons();
        }

        /// <summary>
        /// The SetLessonComplete
        /// </summary>
        public void SetLessonComplete()
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.SetLessonComplete();
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="Lesson">The Lesson<see cref="Lesson"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(Lesson Lesson, int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.SetLessonDetails(Lesson, lessonId);
        }

        /// <summary>
        /// The SetLessonDetails
        /// </summary>
        /// <param name="LessonList">The LessonList<see cref="List{Lesson}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetLessonDetails(List<Lesson> LessonList, int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.SetLessonDetails(LessonList, lessonId);
        }

        /// <summary>
        /// The DownloadLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="_courseId">The _courseId<see cref="int"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="LessonDownloadListener"/></param>
        /// <param name="progressCallBack">The progressCallBack<see cref="LessonDownloadProgressListener"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool DownloadLesson(Lesson lesson, int _courseId, string lessonName, LessonDownloadListener callBack, LessonDownloadProgressListener progressCallBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadListener -= callBack;
            clientLessonManager.ViewDownloadListener += callBack;
            clientLessonManager.ViewDownloadProgressListener -= progressCallBack;
            clientLessonManager.ViewDownloadProgressListener += progressCallBack;
            return clientLessonManager.DownloadLesson(lesson, _courseId, lessonName);
        }

        /// <summary>
        /// The OpenLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="lessonUrl">The lessonUrl<see cref="string"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="LessonPlayListener"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool OpenLesson(int lessonId, string lessonUrl, string lessonName, LessonPlayListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewPlayListener -= callBack;
            clientLessonManager.ViewPlayListener += callBack;
            return clientLessonManager.OpenLesson(lessonId, lessonUrl, lessonName);
        }

        /// <summary>
        /// The UnRegisterLessonListener
        /// </summary>
        /// <param name="callback">The callback<see cref="LessonResponseListener"/></param>
        public void UnRegisterLessonListener(LessonResponseListener callback)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewLessonListener -= callback;
        }

        /// <summary>
        /// The UnRegisterCourseItemListener
        /// </summary>
        /// <param name="callback">The callback<see cref="CourseItemsListener"/></param>
        public void UnRegisterCourseItemListener(CourseItemsListener callback)
        {
            IClientCourseContentManager courseContentmanager = ClientCourseContentManager.Instance;
            courseContentmanager.ViewCourseItemsListener -= callback;
        }

        /// <summary>
        /// The RegisterCourseItemListener
        /// </summary>
        /// <param name="callback">The callback<see cref="CourseItemsListener"/></param>
        public void RegisterCourseItemListener(CourseItemsListener callback)
        {
            IClientCourseContentManager courseContentmanager = ClientCourseContentManager.Instance;
            courseContentmanager.ViewCourseItemsListener -= callback;
            courseContentmanager.ViewCourseItemsListener += callback;
        }

        /// <summary>
        /// The UnRegisterDownloadLessonResponseListener
        /// </summary>
        /// <param name="callback">The callback<see cref="DownloadCourseItemResponseListener"/></param>
        public void UnRegisterDownloadLessonResponseListener(DownloadCourseItemResponseListener callback)
        {
            IClientCourseContentManager clientCourseContentManager = ClientCourseContentManager.Instance;
            clientCourseContentManager.ViewDownloadCourseItemListener -= callback;
        }

        /// <summary>
        /// The RegisterDownloadListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="LessonDownloadListener"/></param>
        public void RegisterDownloadListener(LessonDownloadListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadListener -= callBack;
            clientLessonManager.ViewDownloadListener += callBack;
        }

        /// <summary>
        /// The UnregisterDownloadListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="LessonDownloadListener"/></param>
        public void UnregisterDownloadListener(LessonDownloadListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadListener -= callBack;
        }

        /// <summary>
        /// The RegisterDownloadProgressListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="LessonDownloadProgressListener"/></param>
        public void RegisterDownloadProgressListener(LessonDownloadProgressListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadProgressListener -= callBack;
            clientLessonManager.ViewDownloadProgressListener += callBack;
            DependencyService.Get<IOpenUrl>().UpdateDownloadProgressListener(callBack);
        }

        /// <summary>
        /// The UnregisterDownloadProgressListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="LessonDownloadProgressListener"/></param>
        public void UnregisterDownloadProgressListener(LessonDownloadProgressListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDownloadProgressListener -= callBack;
        }

        /// <summary>
        /// The UnregisterLessonPlayerListener
        /// </summary>
        /// <param name="callBack">The callBack<see cref="LessonPlayListener"/></param>
        public void UnregisterLessonPlayerListener(LessonPlayListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewPlayListener -= callBack;
        }

        /// <summary>
        /// The IsLessonDownloading
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public bool IsLessonDownloading(int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            return clientLessonManager.IsLessonDownloading(lessonId);
        }

        /// <summary>
        /// The AddToDownloadingCache
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void AddToDownloadingCache(int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.AddToDownloadingCache(lessonId);
        }

        /// <summary>
        /// The RemoveFromDownloadingCache
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void RemoveFromDownloadingCache(int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.RemoveFromDownloadingCache(lessonId);
        }

        /// <summary>
        /// The GetSecondaryContentOfLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="callBack">The callBack<see cref="LessonSecondaryContentResponseListener"/></param>
        public void GetSecondaryContentOfLesson(int lessonId, LessonSecondaryContentResponseListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewSecondaryContentListener -= callBack;
            clientLessonManager.ViewSecondaryContentListener += callBack;
            clientLessonManager.GetSecondaryContentOfLesson(lessonId);
        }

        /// <summary>
        /// The SetSecondaryContentDetails
        /// </summary>
        /// <param name="secondaryContentList">The secondaryContentList<see cref="List{SecondaryContent}"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        public void SetSecondaryContentDetails(List<SecondaryContent> secondaryContentList, int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.SetSecondaryContentDetails(secondaryContentList, lessonId);
        }

        /// <summary>
        /// The DeleteDownloadedLesson
        /// </summary>
        /// <param name="lesson">The lesson<see cref="Lesson"/></param>
        /// <param name="callBack">The callBack<see cref="LessonDeleteListener"/></param>
        public void DeleteDownloadedLesson(Lesson lesson, LessonDeleteListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewDeleteDownloadedLessonListener -= callBack;
            clientLessonManager.ViewDeleteDownloadedLessonListener += callBack;
            clientLessonManager.DeleteDownloadedLesson(lesson);
        }

        /// <summary>
        /// The GetValidBlobUrl
        /// </summary>
        /// <param name="lessonBlobUrl">The lessonBlobUrl<see cref="string"/></param>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> GetValidBlobUrl(string lessonBlobUrl, int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            string validBlobUrl = await clientLessonManager.GetValidBlobUrl(lessonBlobUrl, lessonId);
            return validBlobUrl;
        }

        /// <summary>
        /// The OpenLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="lessonUrl">The lessonUrl<see cref="string"/></param>
        /// <param name="courseDBPrimaryKey">The courseDBPrimaryKey<see cref="int"/></param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        /// <param name="callBack">The callBack<see cref="LessonPlayListener"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public async Task<bool> OpenLesson(int lessonId, string lessonUrl, int courseDBPrimaryKey, string lessonName, LessonPlayListener callBack)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            clientLessonManager.ViewPlayListener -= callBack;
            clientLessonManager.ViewPlayListener += callBack;
            return await clientLessonManager.OpenLesson(lessonId, lessonUrl, lessonName, courseDBPrimaryKey);
        }

        /// <summary>
        /// Gets the name of the lesson.
        /// </summary>
        /// <param name="lessonId">The lesson identifier.</param>
        /// <returns></returns>
        public string GetLessonName(int lessonId)
        {
            IClientLessonManager clientLessonManager = ClientLessonManager.Instance;
            return clientLessonManager.GetLessonName(lessonId);
        }

        /// <summary>
        /// The GetCourseContentFromService
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <param name="callback">The callback<see cref="CourseItemsListener"/></param>
        public void GetCourseContentFromService(Course courseObj, CourseItemsListener callback)
        {
            IClientCourseContentManager courseContentmanager = ClientCourseContentManager.Instance;
            courseContentmanager.SetLoginObjectType(this.loginObject);
            courseContentmanager.ViewCourseItemsListener -= callback;
            courseContentmanager.ViewCourseItemsListener += callback;
            courseContentmanager.GetCourseContent(courseObj);
        }

        /// <summary>
        /// The DeleteDownloadedCourseItem
        /// </summary>
        /// <param name="courseItem">The courseItem<see cref="CourseItem"/></param>
        /// <param name="callBack">The callBack<see cref="CourseItemDeleteListener"/></param>
        public void DeleteDownloadedCourseItem(CourseItem courseItem, CourseItemDeleteListener callBack)
        {
        }

        /// <summary>
        /// The SetCourseItemDetails
        /// </summary>
        /// <param name="insertList">The insertList<see cref="List{CourseItem}"/></param>
        /// <param name="updateList">The updateList<see cref="List{CourseItem}"/></param>
        /// <param name="deleteList">The deleteList<see cref="List{CourseItem}"/></param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public void SetCourseItemDetails(List<CourseItem> insertList,
            List<CourseItem> updateList, List<CourseItem> deleteList,
            Course courseObj)
        {
            IClientCourseContentManager courseContentmanager = ClientCourseContentManager.Instance;
            courseContentmanager.SetCourseItemDetails(insertList, updateList, deleteList, courseObj);
        }

        /// <summary>
        /// Synchronizes the offline lesson and quiz.
        /// </summary>
        /// <returns>Status as success or failure</returns>
        public Task<Status> SyncOfflineLessonAndQuiz()
        {
            IClientCourseContentManager courseContentmanager = ClientCourseContentManager.Instance;
            courseContentmanager.SetLoginObjectType(this.loginObject);
            return courseContentmanager.SyncOfflineLessonAndQuiz();
        }

        /// <summary>
        /// The GetForumCommentsForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="callback">The callback<see cref="ForumsDataListener"/></param>
        public void GetForumCommentsForLesson(int lessonId, ForumsDataListener callback)
        {
            IClientForumManager clientForumManager = ClientForumManager.Instance;
            clientForumManager.SetLoginObjectType(this.loginObject);
            clientForumManager.ForumDataListener -= callback;
            clientForumManager.ForumDataListener += callback;
            clientForumManager.GetForumCommentsForLesson(lessonId);
        }

        /// <summary>
        /// The UnRegisterForumDataListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ForumsDataListener"/></param>
        public void UnRegisterForumDataListener(ForumsDataListener callback)
        {
            IClientForumManager clientForumManager = ClientForumManager.Instance;
            clientForumManager.ForumDataListener -= callback;
        }

        /// <summary>
        /// The SubmitForumCommentForLesson
        /// </summary>
        /// <param name="lessonId">The lessonId<see cref="int"/></param>
        /// <param name="postMessage">The postMessage<see cref="string"/></param>
        /// <param name="parentPost">The parentPost<see cref="string"/></param>
        /// <param name="callback">The callback<see cref="SubmitForumsDataListener"/></param>
        public void SubmitForumCommentForLesson(int lessonId, string postMessage, string parentPost, SubmitForumsDataListener callback)
        {
            IClientForumManager clientForumManager = ClientForumManager.Instance;
            clientForumManager.SetLoginObjectType(this.loginObject);
            clientForumManager.SubmitForumDataListener -= callback;
            clientForumManager.SubmitForumDataListener += callback;
            clientForumManager.SubmitForumCommentForLesson(lessonId, postMessage, parentPost);
        }

        /// <summary>
        /// The UnRegisterSubmitForumDataListener
        /// </summary>
        /// <param name="callback">The callback<see cref="SubmitForumsDataListener"/></param>
        public void UnRegisterSubmitForumDataListener(SubmitForumsDataListener callback)
        {
            IClientForumManager clientForumManager = ClientForumManager.Instance;
            clientForumManager.SubmitForumDataListener -= callback;
        }

        /// <summary>
        /// The GetVideoLessonCourseToken
        /// </summary>
        /// <param name="course">The course<see cref="Course"/></param>
        /// <returns>The <see cref="Task"/></returns>
        public async Task GetVideoLessonCourseToken(Course course)
        {
            string secureToken = string.Empty;

            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            await clientCourseMgr.GetVideoLessonCourseToken(course);
            return;
        }

        /// <summary>
        /// Gets the unregistered categories data.
        /// </summary>
        /// <param name="callback">The callback.</param>
        public void GetUnregisteredCategoriesData(ClientConstants.UnregisteredCourseDataResponseListener callback)
        {
            IClientCourseRegistrationManager clientCourseRegistrationManager = ClientCourseRegistrationManager.Instance;
            clientCourseRegistrationManager.SetLoginObjectType(this.loginObject);
            clientCourseRegistrationManager.ViewUnregisteredCourseDataListener -= callback;
            clientCourseRegistrationManager.ViewUnregisteredCourseDataListener += callback;
            clientCourseRegistrationManager.GetUnregisteredCategoriesData();
        }

        /// <summary>
        /// Unregisters the categories listener.
        /// </summary>
        /// <param name="callback">The callback.</param>
        public void UnregisterCategoriesListener(ClientConstants.UnregisteredCourseDataResponseListener callback)
        {
            IClientCourseRegistrationManager clientCourseRegistrationManager = ClientCourseRegistrationManager.Instance;
            clientCourseRegistrationManager.ViewUnregisteredCourseDataListener -= callback;
        }

        /// <summary>
        /// Registers the course.
        /// </summary>
        /// <param name="courseData">The course data.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public Task<Status> RegisterCourse(Course courseData, ClientConstants.UnregisteredCourseDataResponseListener callback)
        {
            IClientCourseRegistrationManager clientCourseRegistrationManager = ClientCourseRegistrationManager.Instance;
            clientCourseRegistrationManager.SetLoginObjectType(this.loginObject);
            clientCourseRegistrationManager.ViewUnregisteredCourseDataListener -= callback;
            clientCourseRegistrationManager.ViewUnregisteredCourseDataListener += callback;
            return clientCourseRegistrationManager.RegisterCourse(courseData);
        }

        /// <summary>
        /// The InitializeDataBase
        /// </summary>
        public void InitializeDataBase()
        {
            ClientDBManager clientDBManager = ClientDBManager.Instance;
            clientDBManager.InitializeDataBase();
        }

        /// <summary>
        /// Sets the category details.
        /// </summary>
        /// <param name="category">The category.</param>
        public void SetCategoryDetails(Category category)
        {
            ICategoryManager clientCategoryManager = ClientCategoryManager.Instance;
            clientCategoryManager.SetCategoryDetails(category);
        }

        /// <summary>
        /// Gets all categories.
        /// </summary>
        public void GetAllCategories()
        {
            ICategoryManager clientCategoryManager = ClientCategoryManager.Instance;
            clientCategoryManager.GetAllCategories();
        }

        /// <summary>
        /// Gets the category details.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        public void GetCategoryDetails(int Id)
        {
            ICategoryManager clientCategoryManager = ClientCategoryManager.Instance;
            clientCategoryManager.GetCategoryDetails(Id);
        }

        /// <summary>
        /// Sets all category details.
        /// </summary>
        /// <param name="categoryList">The category list.</param>
        public void SetAllCategoryDetails(List<Category> categoryList)
        {
            ICategoryManager clientCategoryManager = ClientCategoryManager.Instance;
            clientCategoryManager.SetAllCategoryDetails(categoryList);
        }

        /// <summary>
        /// The GetLocalCourses
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public Task<bool> GetLocalCourses()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The GetCertificateFromService
        /// </summary>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        /// <returns>The <see cref="Task{Tuple{Status, string}}"/></returns>
        public async Task<Tuple<Status, string>> GetCertificateFromService(Course courseObj)
        {
            ClientCertificateManager certificateManager = ClientCertificateManager.Instance;
            return await certificateManager.GetCertificateFromService(courseObj);
        }

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        public void GetCertificatesAchieved()
        {
            ClientCertificateManager certificateManager = ClientCertificateManager.Instance;
            certificateManager.GetCertificatesAchieved();
        }

        /// <summary>
        /// The GetAnnouncements
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementDataListener"/></param>
        public void GetAnnouncements(DateTime createdBefore, ClientConstants.AnnouncementDataListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.AnnouncementListener -= callback;
            notificationManager.AnnouncementListener += callback;
            notificationManager.GetAnnouncements(createdBefore);
        }

        /// <summary>
        /// The GetNewAnnouncements
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementStatusListener"/></param>
        public void GetNewAnnouncements(ClientConstants.AnnouncementStatusListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.AnnouncementStatusListener -= callback;
            notificationManager.AnnouncementStatusListener += callback;
            notificationManager.GetNewAnnouncements();
        }

        /// <summary>
        /// The GetNewNotifications
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationStatusListener"/></param>
        public void GetNewNotifications(ClientConstants.NotificationStatusListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.NotificationStatusListener -= callback;
            notificationManager.NotificationStatusListener += callback;
            notificationManager.GetNewNotifications();
        }

        /// <summary>
        /// The GetNotifications
        /// </summary>
        /// <param name="createdBefore">The createdBefore<see cref="DateTime"/></param>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationDataListener"/></param>
        public void GetNotifications(DateTime createdBefore, ClientConstants.NotificationDataListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.NotificationListener -= callback;
            notificationManager.NotificationListener += callback;
            notificationManager.GetNotifications(createdBefore);
            return;
        }

        /// <summary>
        /// The GetUnreadAnnouncementsStatus
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementStatusListener"/></param>
        public void GetUnreadAnnouncementsStatus(ClientConstants.AnnouncementStatusListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.AnnouncementStatusListener -= callback;
            notificationManager.AnnouncementStatusListener += callback;
            notificationManager.GetUnreadAnnouncementsStatus();
        }

        /// <summary>
        /// The GetUnreadNotificationsStatus
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationStatusListener"/></param>
        public void GetUnreadNotificationsStatus(ClientConstants.NotificationStatusListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.NotificationStatusListener -= callback;
            notificationManager.NotificationStatusListener += callback;
            notificationManager.GetUnreadNotificationsStatus();
        }

        /// <summary>
        /// The SyncOfflineNotifications
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> SyncOfflineNotifications()
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            return await notificationManager.SyncOfflineNotifications();
        }

        /// <summary>
        /// The UpdateNotificationStatus
        /// </summary>
        /// <param name="notifications">The notifications<see cref="List{Notification}"/></param>
        public void UpdateNotificationStatus(List<Notification> notifications)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.SetLoginObjectType(this.loginObject);
            notificationManager.UpdateNotificationStatus(notifications);
        }

        /// <summary>
        /// The UnregisterNotificationsListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.NotificationDataListener"/></param>
        public void UnregisterNotificationsListener(ClientConstants.NotificationDataListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.NotificationListener -= callback;
        }

        /// <summary>
        /// The UnregisterAnnouncementsListener
        /// </summary>
        /// <param name="callback">The callback<see cref="ClientConstants.AnnouncementDataListener"/></param>
        public void UnregisterAnnouncementsListener(ClientConstants.AnnouncementDataListener callback)
        {
            IClientNotificationManager notificationManager = ClientNotificationManager.Instance;
            notificationManager.AnnouncementListener -= callback;
        }

        /// <summary>
        /// Synchronizes the offline data.
        /// </summary>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> SyncOfflineData()
        {
            Status status = Status.Failure;
            if (CrossConnectivity.Current.IsConnected)
            {
                Status lessonQuizSyncStatus = await this.SyncOfflineLessonAndQuiz();
                Status notificationsStatus = await this.SyncOfflineNotifications();
                status = lessonQuizSyncStatus & notificationsStatus;
            }
            return status;
        }

        /// <summary>
        /// The GetUserProfileDetailsFromService
        /// </summary>
        /// <returns>The <see cref="Task{Tuple{List{UserProfileItem},Status}}"/></returns>
        public async Task<Tuple<List<UserProfileItem>, Status>> GetUserProfileDetailsFromService(Action<Status> callback)
        {
            IClientUserManager clientUserManager = ClientUserManager.Instance;
            clientUserManager.SetLoginObjectType(this.loginObject);
            return await clientUserManager.GetUserProfileDetailsFromService(callback);
        }

        /// <summary>
        /// Updates the user details.
        /// </summary>
        /// <param name="currentUser">The current user.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UpdateUserProfileDetailsAPI(List<UserProfileItem> currentUser)
        {
            IClientUserManager clientUserManager = ClientUserManager.Instance;
            clientUserManager.SetLoginObjectType(this.loginObject);
            return await clientUserManager.UpdateUserProfileDetailsAPI(currentUser);
        }

        /// <summary>
        /// Gets the local user details.
        /// </summary>
        /// <returns>The <see cref="List{UserProfileItem}"/></returns>
        public List<UserProfileItem> GetUserProfileDetailsFromDB()
        {
            IClientUserManager clientUserManager = ClientUserManager.Instance;
            clientUserManager.SetLoginObjectType(this.loginObject);
            return clientUserManager.GetUserProfileDetailsFromDB();
        }

        /// <summary>
        /// The SetUserDetailsToLocalDB
        /// </summary>
        /// <param name="userProfileItems">The userProfileItems<see cref="List{UserProfileItem}"/></param>
        public void SaveAndUpdateUserProfileDetailsInDB(List<UserProfileItem> userProfileItems)
        {
            IClientUserManager clientUserManager = ClientUserManager.Instance;
            clientUserManager.SetLoginObjectType(this.loginObject);
            clientUserManager.SaveAndUpdateUserProfileDetailsInDB(userProfileItems);
        }

        /// <summary>
        /// Updates the profile picture.
        /// </summary>
        /// <param name="profilePicData">The profile pic data.</param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData)
        {
            IClientUserManager clientUserManager = ClientUserManager.Instance;
            clientUserManager.SetLoginObjectType(this.loginObject);
            return clientUserManager.UpdateProfilePictureAPI(profilePicData);
        }

        /// <summary>
        /// Gets the content of the course meta.
        /// </summary>
        /// <param name="courseId"></param>
        /// <returns></returns>
        public Task<CourseMetaContent> GetCourseMetaContent(int courseId)
        {
            IClientCourseManager clientCourseManager = ClientCourseManager.Instance;
            clientCourseManager.SetLoginObjectType(this.loginObject);
            return clientCourseManager.GetCourseMetaDataAsync(courseId);
        }

        /// <summary>
        /// Gets search results for specified search term.
        /// </summary>
        /// <param name="searchString">The search string.</param>
        /// <returns>Model object with required results</returns>
        public async Task<CKBSearchResponse> GetCKBSearchResults(string searchString)
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return await clientCourseMgr.GetCKBSearchResults(searchString);
        }

        /// <summary>
        /// Gets the course list from database
        /// </summary>
        /// <returns></returns>
        public List<Course> GetAllCoursesFromDB()
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return clientCourseMgr.GetAllCoursesFromDB();
        }

        /// <summary>
        /// Checks the should allow download course from database.
        /// </summary>
        /// <returns></returns>
        public int CheckShouldAllowDownloadCourseFromDB()
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return clientCourseMgr.CheckShouldAllowDownloadCourseFromDB();
        }

        /// <summary>
        /// Adds the course to download queue.
        /// </summary>
        /// <param name="courseId"></param>
        /// <returns></returns>
        public bool AddCourseToDownloadQueue(int courseId)
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return clientCourseMgr.AddCourseToDownloadQueue(courseId);
        }

        /// <summary>
        /// Removes the course entry from download queue.
        /// </summary>
        /// <param name="course">The course.</param>
        /// <returns></returns>
        public bool RemoveCourseEntryFromDownloadQueue(DownloadQueue course)
        {
            IClientCourseManager clientCourseMgr = ClientCourseManager.Instance;
            return clientCourseMgr.RemoveCourseEntryFromDownloadQueue(course);
        }

    }
}
