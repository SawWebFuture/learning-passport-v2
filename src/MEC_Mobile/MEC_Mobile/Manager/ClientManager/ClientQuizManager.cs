// ***********************************************************************
// <copyright file="ClientQuizManager.cs" 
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
    using System.IO;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="ClientQuizManager" />
    /// </summary>
    public class ClientQuizManager : IClientQuizManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientQuizManager> CQuizManager =
            new Lazy<ClientQuizManager>(() => new ClientQuizManager());

        /// <summary>
        /// Defines the ViewQuizQuestionsListener
        /// </summary>
        public event ClientConstants.QuizQuestionsResponseListener ViewQuizQuestionsListener;

        /// <summary>
        /// Defines the loginObject
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientQuizManager"/> class from being created.
        /// </summary>
        private ClientQuizManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientQuizManager Instance => CQuizManager.Value;

        /// <summary>
        /// The GetQuizQuestions
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        public void GetQuizQuestions(int quizId)
        {
            Task.Run(() =>
            {
                List<Question> questionsList = null;
                try
                {
                    questionsList = DBAbstractionLayer.Instance().GetDefaultDB().GetQuizQuestions(quizId);
                    this.UpdateQuizQuestionsView(questionsList, Status.Success, string.Empty);
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientQuizManager.GetQuizQuestions", ex);
                    // TODO:: we may need to show the message to the user.
                }
            });
        }

        /// <summary>
        /// The UpdateQuizQuestionsView
        /// </summary>
        /// <param name="questionsList">The questionsList<see cref="List{Question}"/></param>
        /// <param name="status">The status<see cref="Status"/></param>
        /// <param name="errorText">The errorText<see cref="string"/></param>
        private void UpdateQuizQuestionsView(List<Question> questionsList, Status status, string errorText)
        {
            ViewEventArgs<Question> viewEventArgs = new ViewEventArgs<Question>
            {
                Result = null
            };
            if (questionsList != null)
            {
                viewEventArgs.Result = new ObservableCollection<Question>(questionsList);
            }
            viewEventArgs.ParentId = 0;
            viewEventArgs.Status = status;
            viewEventArgs.ErrorText = errorText;

            ViewQuizQuestionsListener?.Invoke(this, viewEventArgs);
        }

        /// <summary>
        /// The SubmitAnswersToQuiz
        /// </summary>
        /// <param name="quizId">The quizId<see cref="int"/></param>
        /// <param name="submitAnswers">The submitAnswers<see cref="List{SubmitAnswer}"/></param>
        /// <param name="completionPercentage">The completionPercentage<see cref="double"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<SubmitQuizResponse> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers, double completionPercentage, int quizType)
        {
            SubmitQuizResponse result = null;
            if (quizType != (int)(QuizType.Exam))
            {
                // saves the user quiz attempts to local database.
                Status status = this.SaveUserQuizAttempt(quizId, submitAnswers, completionPercentage);
                if (status != Status.Success)
                {
                    return new SubmitQuizResponse { Status = status };
                }
            }

            try
            {
                result = await this.PushQuizStatusToServer(quizId, submitAnswers);

                //clear sync state should hit only for quiz but not for exam since exam won't work in offline.
                if (quizType != (int)(QuizType.Exam))
                {
                    if (result.Status == Status.Success)
                    {
                        DBAbstractionLayer.Instance().GetDefaultDB().ClearSyncState(new List<int> { quizId }, CourseItemType.Quiz);
                    }
                }
            }
            catch (ErrorManager.DBManagerError)
            {
                return result;
            }
            catch (ErrorManager.ServiceManagerError)
            {
                return result;
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error submitting answers to service", ex);
                return result;
            }

            return result;
        }

        /// <summary>
        /// Saves the user quiz attempt to local mobile database.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="submitAnswer">list of answers to be submitted.</param>
        /// <param name="completionPercentage">The completion percentage.</param>
        /// <returns></returns>
        public Status SaveUserQuizAttempt(int quizId, List<SubmitAnswer> submitAnswer, double completionPercentage)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().SaveUserQuizAttempt(quizId, submitAnswer, completionPercentage);
            }
            catch (Exception)
            {
                return Status.Failure;
            }

            return Status.Success;
        }

        /// <summary>
        /// Updates the user score.
        /// </summary>
        /// <param name="score">The score.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateLocalUserScore(double score, int quizId)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateLocalUserScore(score, quizId);
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error in ClientQuizManager.UpdateLocalUserScore", ex);
            }
        }

        /// <summary>
        /// Gets the number of quiz questions.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public int GetNumberOfQuizQuestions(int quizId)
        {
            try
            {
                return DBAbstractionLayer.Instance().GetDefaultDB().GetNumberOfQuizQuestions(quizId);
            }
            catch (ErrorManager.DBManagerError)
            {
                /**
                 * Ignore exception.
                 */
                return 0;
            }
        }

        /// <summary>
        /// Pushes the quiz status.
        /// </summary>
        /// <param name="quizList"></param>
        /// <returns>Status as success or failure</returns>
        public async Task<Status> PushQuizStatus(List<CourseItem> quizList)
        {
            /* Even if there is one failure i need to retry for those not yet synced*/
            Status status = Status.Success;
            try
            {
                Dictionary<int, List<SubmitAnswer>> submitDict = this.GetAllNotSyncedCourseQuiz(quizList);
                if (submitDict != null)
                {
                    foreach (KeyValuePair<int, List<SubmitAnswer>> entry in submitDict)
                    {
                        List<int> quizIds = new List<int>
                        {
                            entry.Key
                        };
                        SubmitQuizResponse result = await this.PushQuizStatusToServer(entry.Key, entry.Value);
                        if (result.Status == Status.Success)
                        {
                            DBAbstractionLayer.Instance().GetDefaultDB().ClearSyncState(quizIds, CourseItemType.Quiz);
                        }
                        else
                        {
                            status = Status.Failure;
                        }
                    }
                    return status;
                }
                else
                {
                    return Status.Failure;
                }

            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Debug.WriteLine("Error pushing quiz offline data" + ex.Message);
                status = Status.Failure;
                return status;
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Error pushing quiz offline data" + ex.Message);
                status = Status.Failure;
                return status;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error pushing quiz offline data" + ex.Message);
                status = Status.Failure;
                return status;
            }
        }

        /// <summary>
        /// The PushQuizStatusToServer
        /// </summary>
        /// <param name="key">The key<see cref="int"/></param>
        /// <param name="value">The value<see cref="List{SubmitAnswer}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        private async Task<SubmitQuizResponse> PushQuizStatusToServer(int key, List<SubmitAnswer> value)
        {
            bool isTokenRefresh = false;
            int retryCount = 0;
            SubmitQuizResponse result = null;
            do
            {
                try
                {
                    result = await ServiceAbstractionLayer.Instance().GetDefaultService().SubmitAnswersToQuiz(key, value);
                    isTokenRefresh = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    var status = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    result = new SubmitQuizResponse { Status = status };
                    retryCount++;
                    if (status != Status.Success)
                    {
                        isTokenRefresh = true;
                    }
                }
            } while (!isTokenRefresh);
            return result;
        }

        /// <summary>
        /// Gets all not synced course quiz.
        /// </summary>
        /// <param name="quizList">The quizList<see cref="List{CourseItem}"/></param>
        /// <returns>Dictionary where quizId is key and Value is list of submitted answers for that quiz</returns>
        private Dictionary<int, List<SubmitAnswer>> GetAllNotSyncedCourseQuiz(List<CourseItem> quizList)
        {
            Dictionary<int, List<SubmitAnswer>> resultDict = new Dictionary<int, List<SubmitAnswer>>();
            try
            {
                resultDict = DBAbstractionLayer.Instance().GetDefaultDB().GetAllNotSyncedCourseQuiz(quizList);
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error in GetAllNotSyncedCourseQuiz", ex);
            }
            return resultDict;
        }

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// Uploads the user image on exam quiz asynchronous.
        /// </summary>
        /// <param name="quizId">The quiz identifier.</param>
        /// <returns></returns>
        public async Task<Status> UploadUserImageOnExamQuiz(int quizId)
        {
            List<Stream> imageDataStreamList = Xamarin.Forms.DependencyService.Get<IOpenUrl>().ReadUserExamTakeImagesFromLocal();

            Status result = Status.Success;
            try
            {
                if (imageDataStreamList != null && imageDataStreamList.Count > 0)
                {
                    result = await ServiceAbstractionLayer.Instance().GetDefaultService().UploadUserImageOnExamQuiz(quizId, imageDataStreamList);
                }
                else
                {
                    result = Status.Failure;
                }
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                result = Status.Failure;
                Debug.WriteLine(ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Updates the user attempts on exam quiz.
        /// </summary>
        /// <param name="userAttempts">The user attempts.</param>
        /// <param name="quizId">The quiz identifier.</param>
        public void UpdateExamAttempts(int userAttempts, int quizId)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateExamAttempts(userAttempts, quizId);
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error in ClientQuizManager.UpdateExamAttempts", ex);
            }
        }

        /// <summary>
        /// Deletes the temporary user images for exam.
        /// </summary>
        public void DeleteTempUserImagesForExam()
        {
            try
            {
                //// Added code to delete user captured images from internal storage as user clicks on button "StartQuiz" for Quiz type Exam.
                Xamarin.Forms.DependencyService.Get<IOpenUrl>().DeleteTempFilesForCameraImages();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception" + ex);
                throw new Exception("DeleteTempFilesForCameraImages :", ex);
            }
        }
    }
}
