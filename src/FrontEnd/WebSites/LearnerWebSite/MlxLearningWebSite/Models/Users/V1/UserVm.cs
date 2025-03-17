// <copyright file="UserVm.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// User view model.
    /// </summary>
    public class UserVm
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserVm"/> class.
        /// </summary>
        public UserVm()
        {
        }

        /// <summary>
        /// Gets or sets the CountryCode
        /// </summary>
        [JsonProperty("CountryCode")]
        public string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the Contact
        /// </summary>
        [JsonProperty("Contact")]
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the UserName
        /// </summary>
        [JsonProperty("UserName")]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the Password
        /// </summary>
        [JsonProperty("Password")]
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the FirstName
        /// </summary>
        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the LastName
        /// </summary>
        [JsonProperty("LastName")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the CustomProfileFields
        /// </summary>
        [JsonProperty("CustomProfileFields")]
        public JObject CustomProfileFields { get; set; }
    }
}
