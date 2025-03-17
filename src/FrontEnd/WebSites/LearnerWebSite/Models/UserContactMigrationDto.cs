// <copyright file="UserContactMigrationDto.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using ProtoBuf;

namespace Microsoft.Learning.Mlx.Models.Users
{
    /// <summary>
    /// UserContactMigration dto.
    /// </summary>
    [ProtoContract]
    public class UserContactMigrationDto
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserContactMigrationDto"/> class.
        /// </summary>
        public UserContactMigrationDto(int rowId, string oldContact, string newContact)
        {
            this.RowId = rowId;
            this.OldContact = oldContact;
            this.NewContact = newContact;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserContactMigrationDto"/> class.
        /// </summary>
        public UserContactMigrationDto() 
        { 
        }

        /// <summary>
        /// Gets or sets the row Id.
        /// </summary>
        [ProtoMember(1)]
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the old comntact.
        /// </summary>
        [ProtoMember(2)]
        public string OldContact { get; set; }

        /// <summary>
        /// Gets or sets the new contact.
        /// </summary>
        [ProtoMember(3)]
        public string NewContact { get; set; }
    }
}
