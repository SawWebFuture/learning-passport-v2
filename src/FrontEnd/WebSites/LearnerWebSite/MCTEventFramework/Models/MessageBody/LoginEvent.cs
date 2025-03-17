// <copyright file="LoginEvent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody
{
    using System;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Login Event Class.
    /// </summary>
    public class LoginEvent : IMessageBody
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginEvent"/> class.
        /// </summary>
        /// <param name="firstName">The first name.</param>
        /// <param name="lastName">The last name.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="contact">The contact.</param>
        /// <param name="loginTime">The login time.</param>
        public LoginEvent(string firstName, string lastName, int? userId, string contact, DateTime loginTime)
        {
            FirstName = firstName;
            LastName = lastName;
            UserId = userId.GetValueOrDefault();
            Contact = contact;
            ContactType = ((AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection)).ToString();
            LoginTime = loginTime;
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
        /// Gets or sets the login time.
        /// </summary>
        /// <value>
        /// The login time.
        /// </value>
        public DateTime LoginTime { get; set; }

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
            obj.LoginTime = LoginTime;

            return Newtonsoft.Json.JsonConvert.SerializeObject(obj);
        }
    }
}
