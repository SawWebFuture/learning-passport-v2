// ***********************************************************************
// <copyright file="Notification.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using Newtonsoft.Json.Linq;
    using SQLite;

    /// <summary>
    /// Notification entity for the database
    /// </summary>
    public class Notification : BaseModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Notification"/> class.
        /// </summary>
        /// <param name="serverNotification">The serverNotification<see cref="ServerNotificationEntity"/></param>
        public Notification(ServerNotificationEntity serverNotification)
        {
            this.Action = (int)Enum.Parse(typeof(EnumHelper.Action), serverNotification.Action);
            this.Entity = (int)Enum.Parse(typeof(EnumHelper.Entity), serverNotification.Entity);
            this.Type = (int)Enum.Parse(typeof(EnumHelper.NotificationType), serverNotification.Type);
            this.Status = (int)Enum.Parse(typeof(EnumHelper.NotificationStatus), serverNotification.Status);
            this.ActionLink = serverNotification.ActionLink;
            this.CreateDateTime = ConversionHelper.ConvertValue<DateTime>(serverNotification.CreateDateTime);
            this.CreatedBy = serverNotification.CreatedBy;
            this.DetailsJSON = serverNotification.DetailsJSON;
            this.Message = serverNotification.Message;
            this.NotificationId = serverNotification.NotificationId;
            this.OrganizationId = serverNotification.OrganizationId;
            this.UserId = serverNotification.UserId;

            if (this.Action == (int)EnumHelper.Action.CourseEnrollment || this.Action == (int)EnumHelper.Action.CourseAssignment)
            {
                string courseName = string.Empty;
                JObject jobject = JObject.Parse(serverNotification.DetailsJSON);
                if (jobject["CourseName"] != null)
                {
                    courseName = (string)jobject["CourseName"];
                }

                this.Message = this.Action == (int)EnumHelper.Action.CourseEnrollment ? string.Format(AppResource.AddedToNewCourse, courseName) : string.Format(AppResource.AddedToCourseByAdmin, courseName);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Notification"/> class.
        /// </summary>
        public Notification()
        {
        }

        /// <summary>
        /// Gets or sets the local identifier for notification
        /// </summary>
        [PrimaryKey, AutoIncrement, Column("_id")]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the sync state for the notification
        /// </summary>
        public int SyncState { get; set; }

        /// <summary>
        /// Gets or sets the Action enumerator
        /// </summary>
        public int Action { get; set; }

        /// <summary>
        /// Gets or sets the Action Link for the notification
        /// </summary>
        public string ActionLink { get; set; }

        /// <summary>
        /// Gets or sets the Creation Timestamp
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the person who created the notification
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the notification message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the notification
        /// </summary>
        [Unique]
        public int NotificationId { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the organization
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the notification status
        /// </summary>
        private int _status;

        /// <summary>
        /// Gets or sets the notification status
        /// </summary>
        public int Status
        {
            get => this._status;
            set
            {
                this._status = value;
                this.RaisePropertyChanged("Status");
            }
        }

        /// <summary>
        /// Gets or sets the type of the notification
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// Gets or sets the user to which the notification belongs to
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the Entity for the notification
        /// </summary>
        public int Entity { get; set; }

        /// <summary>
        /// Gets or sets the Details for the notification
        /// </summary>
        public string DetailsJSON { get; set; }

        /// <summary>
        /// Gets or sets the Details
        /// </summary>
        [Ignore]
        public NotificationDetails Details { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsHighlightSelectedItem
        /// </summary>
        [Ignore]
        public bool IsHighlightSelectedItem
        {
            get => this._IsHighlightSelectedItem;
            set
            {
                this._IsHighlightSelectedItem = value;
                this.RaisePropertyChanged("IsHighlightSelectedItem");
            }
        }

        /// <summary>
        /// Defines the _IsHighlightSelectedItem
        /// </summary>
        private bool _IsHighlightSelectedItem;
    }
}

/// <summary>
/// Defines the <see cref="NotificationDetails" />
/// </summary>
public class NotificationDetails
{
    /// <summary>
    /// Gets or sets the course identifier.
    /// </summary>
    public int CourseId { get; set; }

    /// <summary>
    /// Gets or sets the lesson identifier.
    /// </summary>
    public int LessonId { get; set; }

    /// <summary>
    /// Gets or sets the thread identifier.
    /// </summary>
    public string ThreadId { get; set; }

    /// <summary>
    /// Gets or sets the Username
    /// </summary>
    public string Username { get; set; }

    /// <summary>
    /// Gets or sets the profile picture.
    /// </summary>
    public string ProfilePicture { get; set; }

    /// <summary>
    /// Gets or sets the name of the course.
    /// </summary>
    public string CourseName { get; set; }
}
