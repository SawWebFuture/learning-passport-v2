// <copyright file="UpsertUsersMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using ProtoBuf;

    /// <summary>
    ///  User Addition Queue Message model
    /// </summary>
    [ProtoContract]
    public class UpsertUsersMessage
    {
        /// <summary>
        /// Gets or sets message id.
        /// </summary>
        [ProtoMember(1)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets azure storage account container name 
        /// where of the blob containing user data is present.
        /// </summary>
        [ProtoMember(2)]
        public string ContainerName { get; set; }

        /// <summary>
        /// Gets or sets the organization id.
        /// Users will be moved to this organization.
        /// </summary>
        [ProtoMember(3)]
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the api caller user id.
        /// </summary>
        [ProtoMember(4)]
        public int ApiCaller { get; set; }
    }
}
