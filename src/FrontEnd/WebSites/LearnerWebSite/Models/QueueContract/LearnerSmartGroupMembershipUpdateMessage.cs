//-------------------------------------------------------------------------------------
// <copyright file="LearnerSmartGroupMembershipUpdateMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Queue Message model for adding/removing user from smartgroup based on updated profile fileds
    /// </summary>
    public class LearnerSmartGroupMembershipUpdateMessage
    {
        /// <summary>
        /// Gets or sets the user Id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the api caller user object.
        /// </summary>
        public int CallerId { get; set; }

        /// <summary>
        /// Gets or sets the updated custom profile field values
        /// </summary>
        public JObject UpdatedCPFValues { get; set; }

        /// <summary>
        /// Gets or sets the current custom profile field values
        /// </summary>
        public List<ProfileField> CurrentCPFValues { get; set; }
    }
}
