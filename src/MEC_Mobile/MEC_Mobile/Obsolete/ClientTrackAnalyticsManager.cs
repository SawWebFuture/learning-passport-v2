using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MEC_Mobile.Helpers;
using MEC_Mobile.Model;
using Newtonsoft.Json;
using static MEC_Mobile.Helpers.EnumHelper;
using System.Diagnostics;

namespace MEC_Mobile.Manager.ClientManager
{
    /// <summary>
    /// Client layer for tracking analytics data.
    /// </summary>
    /// <seealso cref="MEC_Mobile.Manager.ClientManager.IClientAnalyticsManager" />
    public class ClientTrackAnalyticsManager : IClientAnalyticsManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientOfflineCourseManager> CTrackAnalyticsManager =
            new Lazy<ClientOfflineCourseManager>(() => new ClientOfflineCourseManager());

        /// <summary>
        /// The log in object
        /// </summary>
        private IClientLoginManager logInObject;


        /// <summary>
        /// Prevents a default instance of the <see cref="ClientTrackAnalyticsManager"/> class from being created.
        /// </summary>
        private ClientTrackAnalyticsManager()
        {

        }

        /// <summary>
        /// Gets the instance.
        /// </summary>
        /// <returns></returns>
        public static ClientTrackAnalyticsManager Instance
        {
            get
            {
                return CTrackAnalyticsManager.Value;
            }
        }

        /// <summary>
        /// Synchronizes the page view analytics.
        /// </summary>
        /// <returns></returns>
        public async Task<Status> SyncPageViewAnalytics()
        {
            return await Task.Run(async () =>
            {
                try
                {
                    List<AnalyticsEventKeyTracker> analyticsEventKeyList = DBAbstractionLayer.Instance().GetDefaultDB().GetAllAnalyticsViewEventKeys();
                    List<PageViewAnalyticsData> pageViewEventDataList = new List<PageViewAnalyticsData>();
                    foreach (AnalyticsEventKeyTracker analyticsEventKeyTracker in analyticsEventKeyList)
                    {
                        string jsonData = Settings.GetPageViewEventData(analyticsEventKeyTracker.AnalyticsEventKey);
                        if (!string.IsNullOrEmpty(jsonData))
                        {
                            PageViewAnalyticsData pageViewData = JsonConvert.DeserializeObject<PageViewAnalyticsData>(jsonData, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                            pageViewEventDataList.Add(pageViewData);
                        }
                    }
                    if (pageViewEventDataList.Count > 0)
                    {
                        Status status = await SubmitPageViewEventAnalytics(pageViewEventDataList);
                        if (status == Status.Success)
                        {
                            foreach (AnalyticsEventKeyTracker analyticsEventData in analyticsEventKeyList)
                            {
                                Settings.DeleteAnalyticsEventKeyData(analyticsEventData.AnalyticsEventKey);
                            }
                            DBAbstractionLayer.Instance().GetDefaultDB().DeleteAnalyticsViewEventKey(analyticsEventKeyList);
                            return Status.Success;
                        }
                        else
                        {
                            return Status.Failure;
                        }
                    }
                    else
                    {
                        return Status.Success;
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Debug.WriteLine("Error occurred while syncing page view analytics data");
                    return Status.Failure;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error occurred while deleting databse or setting storage view events keys");
                    return Status.Failure;
                }
            });
        }

        /// <summary>
        /// Submits the page view event analytics.
        /// </summary>
        /// <param name="pageViewEventDataList">The page view event data list.</param>
        /// <returns></returns>
        private async Task<Status> SubmitPageViewEventAnalytics(List<PageViewAnalyticsData> pageViewEventDataList)
        {
            bool isTokenRefreshed = false;
            int retryCount = 0;
            Status result;
            do
            {
                try
                {
                    result = await ServiceAbstractionLayer.Instance().GetDefaultService().SubmitPageViewEventAnalytics(pageViewEventDataList);
                    isTokenRefreshed = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    result = await ErrorHelper.HandleServiceError(logInObject, ex, retryCount);
                    retryCount++;
                    if (result != Status.Success)
                    {
                        isTokenRefreshed = true;
                        throw;
                    }
                }
            } while (!isTokenRefreshed);
            return result;
        }

        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        /// <exception cref="System.NotImplementedException"></exception>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.logInObject = loginObject;
        }
    }
}
