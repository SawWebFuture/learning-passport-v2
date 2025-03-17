// <copyright file="CourseStartEvent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody
{
    using System;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Course Start model.
    /// </summary>
    public class CourseStartEvent : IMessageBody
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseStartEvent" /> class.
        /// </summary>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="contact">The contact.</param>
        /// <param name="courseName">Name of the course.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="startDate">The start date.</param>
        public CourseStartEvent(string firstName, string lastName, int userId, string contact, string courseName, int courseId, DateTime startDate)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.UserId = userId;
            this.Contact = contact;
            this.ContactType = ((AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection)).ToString();
            this.CourseName = courseName;
            this.CourseId = courseId;
            this.StartDate = startDate;
        }

        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the contact.
        /// </summary>
        /// <value>
        /// The contact.
        /// </value>
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the type of the contact.
        /// </summary>
        /// <value>
        /// The type of the contact.
        /// </value>
        public string ContactType { get; set; }

        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        /// <value>
        /// The name of the course.
        /// </value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>
        /// The course identifier.
        /// </value>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Logs the non pii data.
        /// </summary>
        /// <returns>
        /// Info to be logged
        /// </returns>
        public string LogNonPIIData()
        {
            dynamic obj = new JObject();
            obj.ContactType = ContactType;
            obj.CourseName = CourseName;
            obj.CourseId = CourseId;
            obj.StartDate = StartDate;

            return Newtonsoft.Json.JsonConvert.SerializeObject(obj);
        }
    }
}
