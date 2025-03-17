// <copyright file="UserDto.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Users
{
    using System.Collections.Generic;
    using ProtoBuf;

    /// <summary>
    /// User dto.
    /// </summary>
    [ProtoContract]
    public class UserDto
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDto"/> class.
        /// </summary>
        public UserDto()
        {
            this.CustomProfileFields = new List<CustomProfileField>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDto"/> class.
        /// </summary>
        public UserDto(string identity)
        {
            this.Identity = identity;
            this.CustomProfileFields = new List<CustomProfileField>();
        }

        private PhoneIdentity phoneIdentity;
        private Adb2cIdentity adb2cIdentity;
        private AzureAdIdentity azureAdIdentity;
        private OfflineIdentity offlineIdentity;

        /// <summary>
        /// Gets or sets the RowNumber.
        /// Allows us to point out the row/object in which error occurred in case of CSV and JSON user data upload.
        /// </summary>
        [ProtoMember(1)]
        public int RowNumber { get; set; }

        /// <summary>
        /// Gets user identity.
        /// </summary>
        [ProtoMember(2)]
        public string Identity { get; private set; }

        /// <summary>
        /// Gets or sets the CountryCode
        /// </summary>
        [ProtoMember(3)]
        public PhoneIdentity PhoneIdentity
        {
            get
            {
                return this.phoneIdentity;
            }

            set
            {
                this.phoneIdentity = value;
                this.Identity = value.Value;
            }
        }

        /// <summary>
        /// Gets or sets the EmailAddress
        /// </summary>
        [ProtoMember(4)]
        public Adb2cIdentity Adb2cIdentity
        {
            get
            {
                return this.adb2cIdentity;
            }

            set
            {
                // Convert user contacts to lower case
                this.adb2cIdentity = value;
                this.Identity = string.IsNullOrWhiteSpace(value.Value) ? value.Value : value.Value.ToLower();
            }
        }

        /// <summary>
        /// Gets or sets the CountryCode
        /// </summary>
        [ProtoMember(5)]
        public AzureAdIdentity AzureAdIdentity
        {
            get
            {
                return this.azureAdIdentity;
            }

            set
            {
                // Convert user contacts to lower case
                this.azureAdIdentity = value;
                this.Identity = string.IsNullOrWhiteSpace(value.Value) ? value.Value : value.Value.ToLower();
            }
        }

        /// <summary>
        /// Gets or sets the UserName
        /// </summary>
        [ProtoMember(6)]
        public OfflineIdentity OfflineIdentity
        {
            get
            {
                return this.offlineIdentity;
            }

            set
            {
                this.offlineIdentity = value;
                this.Identity = value.Value;
            }
        }

        /// <summary>
        /// Gets or sets the FirstName
        /// </summary>
        [ProtoMember(7)]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the LastName
        /// </summary>
        [ProtoMember(8)]
        public string LastName { get; set; }

        /// <summary>
        /// Gets the CustomProfileFields
        /// </summary>
        [ProtoMember(9)]
        public List<CustomProfileField> CustomProfileFields { get; private set; }

        /// <summary>
        /// Password value.
        /// </summary>
        [ProtoMember(10)]
        public string Password { get; set; }
    }
}
