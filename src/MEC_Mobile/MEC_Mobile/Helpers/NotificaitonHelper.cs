// ***********************************************************************
// <copyright file="NotificaitonHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Diagnostics;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.ContentViews;
    using Newtonsoft.Json.Linq;
    using static MEC_Mobile.Helpers.ConversionHelper;

    /// <summary>
    /// Notification helper used to parse the notification detailsJson.
    /// </summary>
    internal class NotificaitonHelper
    {
        /// <summary>
        /// Parses the notification details.
        /// </summary>
        /// <param name="notificationData">The notification data.</param>
        public static void ParseNotificationDetails(ObservableCollectionExtended<Notification> notificationData)
        {
            foreach (Notification notification in notificationData)
            {
                try
                {
                    notification.Details = new NotificationDetails();
                    JObject jobject = JObject.Parse(notification.DetailsJSON);

                    JToken courseId = jobject["CourseId"];
                    if (jobject["CourseId"] != null)
                    {
                        string courseIdStr = ConvertValue<string>(jobject["CourseId"]);
                        if (courseIdStr != null)
                        {
                            notification.Details.CourseId = ConvertValue<int>(courseIdStr);
                        }
                    }

                    if (jobject["LessonId"] != null)
                    {
                        string lessonIdStr = ConvertValue<string>(jobject["LessonId"]);
                        if (lessonIdStr != null)
                        {
                            notification.Details.LessonId = ConvertValue<int>(lessonIdStr);
                        }
                    }

                    if (jobject["ThreadId"] != null)
                    {
                        notification.Details.ThreadId = ConvertValue<string>(jobject["ThreadId"]);
                    }

                    if (jobject["CourseName"] != null)
                    {
                        notification.Details.CourseName = ConvertValue<string>(jobject["CourseName"]);
                    }

                    JObject details = (JObject)jobject["adminDetails"];
                    if (details != null)
                    {
                        string profilePicture = ConvertValue<string>(details["adminPicture"]);
                        string userName = ConvertValue<string>(details["adminFirstName"]);
                        notification.Details.Username = string.IsNullOrEmpty(userName) ? AppResource.User : userName;
                        notification.Details.ProfilePicture = string.IsNullOrEmpty(profilePicture) ? IconConstantsHelper.ForumsUserFallbackIcon : profilePicture;
                    }
                    else
                    {
                        notification.Details.Username = AppResource.User;
                        notification.Details.ProfilePicture = IconConstantsHelper.ForumsUserFallbackIcon;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
            }
        }
    }
}
