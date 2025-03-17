// <copyright file="OfflineIdentity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Users
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;

    using ProtoBuf;

    /// <summary>
    /// Offline identity value type.
    /// </summary>
    [ProtoContract]
    public class OfflineIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineIdentity"/> class.
        /// </summary>
        public OfflineIdentity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineIdentity"/> class.
        /// </summary>
        /// <param name="userName">Offline user identity.</param>
        public OfflineIdentity(string userName)
        {
            this.Value = Validate(userName);
        }

        /// <summary>
        /// Offline user identity.
        /// </summary>
        [ProtoMember(1)]
        public string Value { get; private set; }

        /// <summary>
        /// Validate and formats offline user identity.
        /// </summary>
        /// <param name="userName">Offline user identity.</param>
        public static string Validate(string userName)
        {
            userName = userName.Trim();

            if (string.IsNullOrEmpty(userName))
            {
                throw new ValidationException("User name is empty.");
            }

            return userName;
        }
    }
}
