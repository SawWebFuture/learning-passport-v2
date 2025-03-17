// <copyright file="Adb2cIdentity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Users
{
    using System.ComponentModel.DataAnnotations;

    using ProtoBuf;

    /// <summary>
    /// Email identity value type.
    /// </summary>
    [ProtoContract]
    public class Adb2cIdentity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Adb2cIdentity"/> class.
        /// </summary>
        public Adb2cIdentity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Adb2cIdentity"/> class.
        /// </summary>
        /// <param name="identity">Email address.</param>
        public Adb2cIdentity(string identity)
        {
            this.Value = Validate(identity);
        }

        /// <summary>
        /// Email address.
        /// </summary>
        [ProtoMember(1)]
        public string Value { get; set; }

        /// <summary>
        /// Validates and formats email address.
        /// </summary>
        /// <param name="identity">Email address.</param>
        public static string Validate(string identity)
        {
            if (string.IsNullOrWhiteSpace(identity))
            {
                throw new ValidationException("Identity is empty.");
            }

            if (identity.Trim().Length > 200)
            {
                throw new ValidationException("Identity is more longer than '200' characters.");
            }

            // Convert user contacts to lower case
            return identity.Trim().ToLower();
        }
    }
}
