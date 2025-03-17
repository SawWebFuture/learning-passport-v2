// <copyright file="NotificationServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Interfaces;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Notification Service for API and Services for calling Inner Layer Functionality appropriately
    /// </summary>
    /// <seealso cref="INotificationServiceInternal" />
    public class NotificationServiceInternal : INotificationServiceInternal
    {
        /// <summary>
        /// The page size
        /// </summary>
        private const int PageSize = 10;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Factory to get INotificationProcessor instance.
        /// </summary>
        private readonly NotificationProcessorFactory notificationProcessorFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="notificationProcessorFactory">Notification Processor Factory</param>
        public NotificationServiceInternal(IDataAccessFactory dataAccessFactory, NotificationProcessorFactory notificationProcessorFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.notificationProcessorFactory = notificationProcessorFactory;
        }

        /// <summary>
        /// Gets notifications for a given user
        /// </summary>
        /// <param name="userId">User identifier for whom notification is to be retrieved</param>
        /// <param name="createdBefore">Created Before timestamp</param>
        /// <param name="adminNotificationOnly">Only admin notifications or all</param>
        /// <param name="limit">Limit of the page</param>
        /// <param name="retrieveAnnouncementOnly">Only announcements or all</param>
        /// <returns>Returns the notifications for a given user</returns>
        public NotificationResponseEntity GetNotificationsForUser(int userId, string createdBefore, bool adminNotificationOnly, int limit, bool retrieveAnnouncementOnly)
        {
            NotificationResponseEntity notificationResponse = new NotificationResponseEntity();
            INotification notificationDataAccess = dataAccessFactory.GetNotificationInstance();

            DateTime created_lt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(createdBefore))
            {
                _ = DateTime.TryParse(createdBefore, out created_lt);
            }

            notificationResponse.Notifications = notificationDataAccess.GetAllNotificationsForUser(userId, limit, created_lt, adminNotificationOnly, retrieveAnnouncementOnly);
            notificationResponse.TotalUnreadNotifications = notificationDataAccess.GetTotalUnreadNotificationsCount(userId, adminNotificationOnly, retrieveAnnouncementOnly);

            string lastReturnedNotificationTime;
            if (notificationResponse.Notifications != null && notificationResponse.Notifications.Count() == limit && notificationResponse.Notifications.Last() != null)
            {
                lastReturnedNotificationTime = notificationResponse.Notifications.Last().CreateDateTime.ToString(NotificationConstants.DateFormatForNotifications, CultureInfo.InvariantCulture);
                notificationResponse.NextPageEntity = new PaginationEntity
                {
                    NextPageLink = "?createdBefore=" + lastReturnedNotificationTime + "&adminNotificationOnly=" + adminNotificationOnly.ToString() + "&retrieveOnlyAnnouncements=" + retrieveAnnouncementOnly.ToString()
                };
            }

            return notificationResponse;
        }

        /// <summary>
        /// Updates the notification status for a given user
        /// </summary>
        /// <param name="userId">Current User identifier</param>
        /// <param name="notificationUpdate">The notification update.</param>
        /// <returns>Response message</returns>
        public List<UpdateNotificationResponseEntity> UpdateNotificationStatus(int userId, UpdateNotificationEntityList notificationUpdate)
        {
            List<UpdateNotificationResponseEntity> updateStatus = new List<UpdateNotificationResponseEntity>();
            foreach (UpdateNotificationEntity entity in notificationUpdate.NotificationList)
            {
                _ = Enum.TryParse(entity.Status, out NotificationDataStructures.Status notificationStatus);
                INotification notificationDataAccess = dataAccessFactory.GetNotificationInstance();
                bool notificationUpdateStatus = notificationDataAccess.UpdateNotificationStatus(entity.Id, userId, notificationStatus);
                updateStatus.Add(new UpdateNotificationResponseEntity { Status = notificationUpdateStatus, Id = entity.Id });
            }

            return updateStatus;
        }

        /// <summary>
        /// Gets the group announcements.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="createdBefore">The created before.</param>
        /// <returns>Notification Response Entity</returns>
        public NotificationResponseEntity GetGroupAnnouncements(int groupId, string createdBefore)
        {
            INotificationProcessor processor = notificationProcessorFactory.GetNotificationProcessorInstance(NotificationDataStructures.Entity.Group);
            JObject json = new JObject
            {
                { NotificationConstants.GroupIdKey, groupId },
                { NotificationConstants.PageLimit, PageSize },
                { NotificationConstants.CreateBeforeTimestamp, createdBefore }
            };

            return processor.GetPreviousNotifications(NotificationDataStructures.Action.GroupAnnouncement, json);
        }

        /// <summary>
        /// Creates Group announcement.
        /// </summary>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="adminUser">The admin user.</param>
        /// <param name="groupAnnouncement">The group announcement data.</param>
        public void SendGroupAnnouncement(int groupId, MlxUser adminUser, GroupAnnouncementModel groupAnnouncement)
        {
            JObject json = new JObject
            {
                { NotificationConstants.CreatedByKey, adminUser.Id },
                { NotificationConstants.MessageKey, groupAnnouncement.AnnouncementMessage },
                { NotificationConstants.OrganizationIdKey, Constants.DefaultOrganizationId }
            };

            JObject details = new JObject
            {
                { NotificationConstants.GroupIdKey, groupId }
            };

            if (!string.IsNullOrWhiteSpace(groupAnnouncement.UserIds))
            {
                details.Add(NotificationConstants.UserIdList, groupAnnouncement.UserIds);
            }

            adminUser.ProfilePicUrl = ContentDeliveryHelper.GetRelativeContentUrl(adminUser.ProfilePicUrl);

            JObject adminDetails = new JObject
            {
                { NotificationConstants.AdminFirstName, adminUser.FirstName },
                { NotificationConstants.AdminLastName, adminUser.LastName },
                { NotificationConstants.AdminPicture, adminUser.ProfilePicUrl }
            };

            AuthenticationIdentity authenticationIdentity = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);
            if (authenticationIdentity == AuthenticationIdentity.Phone || authenticationIdentity == AuthenticationIdentity.Offline)
            {
                adminDetails.Add(NotificationConstants.AdminPhone, adminUser.EmailAddress);
            }
            else if (authenticationIdentity == AuthenticationIdentity.Email)
            {
                adminDetails.Add(NotificationConstants.AdminContact, adminUser.EmailAddress);
            }
            else if (authenticationIdentity == AuthenticationIdentity.AzureAD)
            {
                adminDetails.Add(NotificationConstants.AdminEmail, adminUser.EmailAddress);
            }

            details.Add(NotificationConstants.AdminDetails, adminDetails);

            json.Add(NotificationConstants.DetailsJSONKey, details);

            //// Make this async.
            INotificationProcessor processor = notificationProcessorFactory.GetNotificationProcessorInstance(NotificationDataStructures.Entity.Group);
            _ = Task.Run(() => processor.GenerateNotification(NotificationDataStructures.Action.GroupAnnouncement, json));
        }

        /// <inheritdoc/>
        public async Task<List<AsyncJobProgressNotificationDto>> GetAsyncJobStatusesForTrackingIdsAsync(List<string> trackingIds)
        {
            var asyncJobProgressDataAccess = dataAccessFactory.GetAsyncJobProgressInstance();
            var jobsProgress = await asyncJobProgressDataAccess.GetJobsProgressByTrackingIdsAsync(trackingIds);

            if (jobsProgress.Count() == 0)
            {
                throw new HttpException(
                   httpStatus: HttpStatusCode.BadRequest,
                   code: ErrorCode.InvalidRequest.ToString(),
                   message: ErrorResource.ErrorNoAsyncJobFound);
            }

            var jobsProgressResponse = jobsProgress.Select(job =>
                new AsyncJobProgressNotificationDto
                {
                    JobId = job.JobId,
                    JobType = Regex.Replace(((AsyncTaskActionType)job.JobType).ToString(), "([A-Z])", " $1").Trim(),
                    Progress = (int)job.Progress,
                    JobStatus = Enum.GetName(typeof(AsyncJobStatus), job.JobStatus),
                    CreateDateTime = job.CreateDateTime,
                    LastUpdateDateTime = job.LastUpdateDateTime,
                    CompletionDateTime = job.CompletionDateTime,
                    Metadata = job.Metadata,
                    TrackingId = (Guid)job.TrackingId
                })
                .OrderByDescending(j => j.CreateDateTime)
                .ToList();

            return jobsProgressResponse;
        }
    }
}
