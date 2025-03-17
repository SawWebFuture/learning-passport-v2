// <copyright file="AzureAdIdentity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Users
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Net.Mail;

    using ProtoBuf;

    /// <summary>
    /// Azure active directory identity value type.
    /// </summary>
    [ProtoContract]
    public class AzureAdIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AzureAdIdentity"/> class.
        /// </summary>
        public AzureAdIdentity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AzureAdIdentity"/> class.
        /// </summary>
        /// <param name="emailAddress">Email address.</param>
        public AzureAdIdentity(string emailAddress)
        {
            this.Value = Validate(emailAddress);
        }

        /// <summary>
        /// Azure active directory id.
        /// </summary>
        [ProtoMember(1)]
        public string Value { get; set; }

        /// <summary>
        /// Validates and formats azure active directory id.
        /// </summary>
        /// <param name="emailAddress">Email address.</param>
        public static string Validate(string emailAddress)
        {
            // Convert user contacts to lower case
            emailAddress = emailAddress.Trim().ToLower();
            new MailAddress(emailAddress);

            return emailAddress;
        }
    }
}
