// ***********************************************************************
// <copyright file="ClientOfflineCourseManager.cs" company="Microsoft Corporation">
//     (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;
namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using DBManager;
    using MEC_Mobile.Helpers;
    using Model;
    using MEC_Mobile.Model.T;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.StringConstants;
    using System.Diagnostics;
    using static Helpers.EnumHelper;

    /// <summary>
    /// Client Offline Course Manager 
    /// </summary>
    public class ClientOfflineCourseManager : IClientUpdater, IClientQuizUpdater
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientOfflineCourseManager> COfflineCourseManager =
            new Lazy<ClientOfflineCourseManager>(() => new ClientOfflineCourseManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientOfflineCourseManager" /> class from being created.
        /// </summary>
        private ClientOfflineCourseManager()
        {
        }

        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <value>Gets The instance.</value>
        public static ClientOfflineCourseManager Instance
        {
            get
            {
                return COfflineCourseManager.Value;
            }
        }

        public async Task<Status> SubmitAnswersToQuiz(int quizId, List<SubmitAnswer> submitAnswers)
        {
            return await Task.Run(() =>
            {
                try
                {
                    DBAbstractionLayer.Instance().GetDefaultDB().SaveUserQuizAttemptOffline(quizId, submitAnswers);
                   return Status.Success;
                }
                catch (ErrorManager.DBManagerError ex)
                {
                    Debug.WriteLine("Error submitting answer to quiz" + ex.Message);
                    return Status.Failure;
                }
            });
        }

        /// <summary>
        /// Update course items status.
        /// </summary>
        /// <param name="list">The list of lessons to be updated.</param>
        /// <returns>List of responses.</returns>
        public async Task<CourseCompletionPercentageResponse> UpdateCourseModuleStatus(ModulesList list)
        {
            return await Task.Run(() =>
                      {
                          CourseModuleResponseList response = new CourseModuleResponseList();
                          try
                          {
                              double percentage = 0;
                              if (list != null && list.courseModuleStatus != null)
                              {
                                  Model.T.CourseModule module = list.courseModuleStatus.FirstOrDefault();
                                  if (module != null)
                                  {
                                      int lessonId = module.id;
                                      response.courseModuleResponseList.Add(new CourseModuleResponse(lessonId, StringConstants.courseCompletedStatus));
                                      percentage = DBAbstractionLayer.Instance().GetDefaultDB().SetSyncFlag(lessonId, (int)SyncState.NotSynced, CourseItemType.Lesson);
                                      CourseCompletionPercentageResponse courseReponse = new CourseCompletionPercentageResponse { courseResponse = response, coursePercentage = percentage };
                                      return courseReponse;
                                  }
                                  else
                                  {
                                      return null;
                                  }
                              }

                              return null;
                          }
                          catch (ErrorManager.ServiceManagerError ex)
                          {
                              Debug.WriteLine("Error updating course module status" + ex.Message);
                              return null;
                          }
                          catch (ErrorManager.DBManagerError ex)
                          {
                              Debug.WriteLine("Error updating course module status" + ex.Message);
                              return null;
                          }
                      });
        }
    }
}
