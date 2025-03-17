// ***********************************************************************
// <copyright file="AnalyticsTrackLogger.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Threading.Tasks;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using Newtonsoft.Json;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// Class for AnalyticsTrackLogger
    /// </summary>
    public class AnalyticsTrackLogger
    {
        /// <summary>
        /// The analytics event key Separator
        /// </summary>
        private static readonly string AnalyticsEventKeySeparator = ",";

        /// <summary>
        /// Logs the page view data.
        /// </summary>
        /// <param name="properties">The properties.</param>
        public static void LogPageViewData(Dictionary<string, object> properties)
        {
            Task.Run(() =>
            {
                try
                {
                    PageViewAnalyticsData pageViewAnalyticsData = PopulatePageViewAnalyticsData(properties);

                    string analyticsViewEventKey = CreateAnalyticsEventKey(pageViewAnalyticsData);
                    if (!Settings.IsContainsAnalyticsEventKey(analyticsViewEventKey))
                    {
                        DBAbstractionLayer.Instance().GetDefaultDB().SaveAnalyticsViewEventKey(analyticsViewEventKey);
                    }
                    else
                    {
                        PageViewAnalyticsData savedPageViewAnalyticsData = GetPageViewEventAnalyticsFromPersistanceStorage(analyticsViewEventKey);
                        if (savedPageViewAnalyticsData != null)
                        {
                            pageViewAnalyticsData.PageVisits += savedPageViewAnalyticsData.PageVisits;
                            pageViewAnalyticsData.TimeSpent += savedPageViewAnalyticsData.TimeSpent;
                        }
                    }

                    if (pageViewAnalyticsData.PageVisits == 0)
                    {
                        // When user is on any course detail page, and from same page if user goes to background or navigate to other page suppose to quiz or pdf page then we dont increase page count instead we update only time spent for that course. but suppose in mean time data got synced for that course to server and we deleted all enteries, and so when user is going in background or moving away to any other page then page count might be 0.So to avoid that before saving data we will check if if page visit is 0, then in that case we will increment it by 1.
                        pageViewAnalyticsData.PageVisits++;
                    }

                    SavePageViewEventAnalyticsToPersistanceStorage(analyticsViewEventKey, pageViewAnalyticsData);
                }
                catch (Manager.ErrorManager.DBManagerError ex)
                {
                    Debug.WriteLine("Error inserting/updating data in db " + ex?.Message);
                    ExceptionHandler.HandleException("Error in AnalyticsTrackLogger.LogPageViewData: ", ex);
                }
                catch (Exception ex)
                {
                    ExceptionHandler.HandleException("Error in AnalyticsTrackLogger.LogPageViewData: ", ex);
                }
            });
        }

        /// <summary>
        /// Saves the page view event analytics to storage.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="pageViewAnalyticsData">The page view analytics data.</param>
        private static void SavePageViewEventAnalyticsToPersistanceStorage(string key, PageViewAnalyticsData pageViewAnalyticsData)
        {
            string jsonPageViewAnalyticsData = JsonConvert.SerializeObject(pageViewAnalyticsData, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            Settings.SavePageViewEventData(key, jsonPageViewAnalyticsData);
        }

        /// <summary>
        /// Gets the page view event analytics from storage.
        /// </summary>
        /// <param name="analyticsViewEventKey">The analytics view event key.</param>
        /// <returns>PageViewAnalytics Data</returns>
        private static PageViewAnalyticsData GetPageViewEventAnalyticsFromPersistanceStorage(string analyticsViewEventKey)
        {
            string jsonPageViewAnalyticsData = Settings.GetPageViewEventData(analyticsViewEventKey);
            if (!string.IsNullOrEmpty(jsonPageViewAnalyticsData))
            {
                PageViewAnalyticsData pageViewAnalyticsData = JsonConvert.DeserializeObject<PageViewAnalyticsData>(jsonPageViewAnalyticsData, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                return pageViewAnalyticsData;
            }

            return null;
        }

        /// <summary>
        /// Creates the analytics event key.
        /// </summary>
        /// <param name="pageViewAnalyticsData">The page view analytics data.</param>
        /// <returns>PageViewAnalytics Data</returns>
        private static string CreateAnalyticsEventKey(PageViewAnalyticsData pageViewAnalyticsData)
        {
            return pageViewAnalyticsData.CourseId + AnalyticsEventKeySeparator + pageViewAnalyticsData.CourseItemId + AnalyticsEventKeySeparator + pageViewAnalyticsData.CurrentDate;
        }

        /// <summary>
        /// Populates the page view analytics data.
        /// </summary>
        /// <param name="properties">The properties.</param>
        /// <returns>PageViewAnalytics Data</returns>
        private static PageViewAnalyticsData PopulatePageViewAnalyticsData(Dictionary<string, object> properties)
        {
            PageViewAnalyticsData pageViewAnalyticsData = new PageViewAnalyticsData
            {
                CourseId = ConvertValue<int>(properties[CourseIdProperty]),
                CourseItemId = ConvertValue<int>(properties[CourseItemIdProperty]),
                PageVisits = ConvertValue<int>(properties[NumOfVisit]),
                CurrentDate = properties[PageVisitDateStamp].ToString(),
                TimeSpent = ConvertValue<int>(properties[PageVisitTimeSpent]),
                CourseItemType = properties[PageViewEventProperty].ToString()
            };

            return pageViewAnalyticsData;
        }
    }
}
