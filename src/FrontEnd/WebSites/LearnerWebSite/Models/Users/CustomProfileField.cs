// <copyright file="CustomProfileField.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using ProtoBuf;

namespace Microsoft.Learning.Mlx.Models.Users
{
    /// <summary>
    /// UserDto customer profile field value type.
    /// </summary>
    [ProtoContract]
    public class CustomProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomProfileField"/> class.
        /// </summary>
        public CustomProfileField()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomProfileField"/> class.
        /// </summary>
        public CustomProfileField(int mappingId, string defaultName, string value)
        {
            this.MappingId = mappingId;
            this.DefaultName = defaultName;
            this.Value = value;
        }

        /// <summary>
        /// Gets or sets the MappingId.
        /// The value of this field would be negative for all the built-in profile fields.
        /// For custom fields, this value will be a positive integer.
        /// This property will be used in [MLXUser] as identifier of the custom profile field.
        /// Say, if there is a custom profile field "Location" which has a MappingId as 5 and value as 'ABC', there will a corresponding value in
        /// the [MLXUser].[CustomProfileFields] table as {"5" : "ABC"}.
        /// Built-in profile fields would go in their respective columns in [MLXUser] table.
        /// </summary>
        [ProtoMember(1)]
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets DefaultName.
        /// </summary>
        [ProtoMember(2)]
        public string DefaultName { get; set; }

        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        [ProtoMember(3)]
        public string Value { get; set; }
    }
}
