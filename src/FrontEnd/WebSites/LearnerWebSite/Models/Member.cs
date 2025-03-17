// ***********************************************************************
// <copyright file="Member.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Type of the member.
    /// </summary>
    public enum MemberType
    {
        /// <summary>
        /// The group
        /// </summary>
        Group,

        /// <summary>
        /// The user
        /// </summary>
        User
    }

    /// <summary>
    /// An entity that represents a MLX User or MLX Group
    /// </summary>
    public class Member
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>The id.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the type of the member.
        /// </summary>
        /// <value>The type of the member.</value>
        public MemberType MemberType { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>The email address.</value>
        public string EmailAddress { get; set; }
    }
}