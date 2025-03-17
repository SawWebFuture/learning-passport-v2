// <copyright file="ProfileField.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System;
    using System.Collections.Generic;

    using JsonSubTypes;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    /// <summary>
    /// ProfileField contains properties common to all the ProfileField types.
    /// </summary>
    [JsonConverter(typeof(JsonSubtypes), "type")]
    [JsonSubtypes.KnownSubType(typeof(TextfieldType), ProfileFieldTypes.TextfieldType)]
    [JsonSubtypes.KnownSubType(typeof(DropdownType), ProfileFieldTypes.DropdownType)]
    [JsonSubtypes.KnownSubType(typeof(MultiselectType), ProfileFieldTypes.MultiselectType)]    
    [JsonSubtypes.KnownSubType(typeof(TextfieldUnit), ProfileFieldTypes.TextfieldUnit)]
    [JsonSubtypes.KnownSubType(typeof(DropdownUnit), ProfileFieldTypes.DropdownUnit)]
    [JsonSubtypes.KnownSubType(typeof(MultiselectUnit), ProfileFieldTypes.MultiselectUnit)]
    [JsonSubtypes.FallBackSubType(typeof(TextfieldType))]
    public abstract class ProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileField"/> class.
        /// </summary>
        public ProfileField()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileField"/> class.
        /// </summary>
        public ProfileField(ProfileField pf)
        {
            this.MappingId = pf.MappingId;
            this.Name = pf.Name;
            this.DisplayOrder = pf.DisplayOrder;
            this.Editable = pf.Editable;
            this.Mandatory = pf.Mandatory;
            this.Hidden = pf.Hidden;
            this.TopLevelMappingId = pf.TopLevelMappingId;
            this.Masked = pf.Masked;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileField"/> class.
        /// </summary>
        public ProfileField(DBProfileField v1PF, string defaultLanguageCode)
        {
            this.MappingId = v1PF.MappingId;
            this.Name = MigrateNameV1ToV2(v1PF.Name, defaultLanguageCode);
            this.DisplayOrder = v1PF.DisplayOrder;
            this.Editable = v1PF.Editable;
            this.Mandatory = v1PF.Mandatory;
            this.Hidden = v1PF.Hidden;
        }

        /// <summary>
        /// Gets or sets the Mapping Id
        /// The value of this field would be negative for all the built-in profile fields.
        /// For custom fields, this value will be a positive integer.
        /// This property will be used in [MLXUser] as identifier of the custom profile field.
        /// Say, if there is a custom profile field "Location" which has a MappingId as 5 and value as 'ABC', there will a corresponding value in
        /// the [MLXUser].[CustomProfileFields] table as {"5" : "ABC"}.
        /// Built-in profile fields would go in their respective columns in [MLXUser] table.
        /// </summary>
        [JsonProperty("mappingId")]
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets the mapping Id of the parent field.
        /// If it is not a dependent field, the value is 0
        /// </summary>
        [JsonProperty("topLevelMappingId")]
        public int TopLevelMappingId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [JsonRequired]
        [JsonProperty("name")]
        public List<Name> Name { get; set; }

        /// <summary>
        /// Gets the type.
        /// </summary>
        [JsonRequired]
        [JsonProperty("type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ProfileFieldTypes Type { get; protected set; }

        /// <summary>
        /// Gets or sets the displayOrder.
        /// </summary>
        [JsonRequired]
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is editable
        /// </summary>
        [JsonRequired]
        [JsonProperty("editable")]
        public bool Editable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is mandatory
        /// </summary>
        [JsonRequired]
        [JsonProperty("mandatory")]
        public bool Mandatory { get; set; }

        /// <summary>
        /// Indicating whether this field is hidden from learner or not.
        /// </summary>
        [JsonRequired]
        [JsonProperty("hidden")]
        public bool Hidden { get; set; }

        /// <summary>
        /// Indicating whether this field is masked for admin or not.
        /// </summary>
        [JsonProperty("masked")]
        public bool Masked { get; set; }

        /// <summary>
        /// Return profile fields default name.
        /// </summary>
        public string GetDefaultName()
        {
            foreach (var n in this.Name)
            {
                if (n.IsDefault)
                {
                    return n.Value;
                }
            }

            throw new Exception(string.Format("Default name missing for profile field '{0}'", this.MappingId));
        }

        private List<Name> MigrateNameV1ToV2(string strVal, string defaultLanguageCode)
        {
            return new List<Name>() { new Name() { Value = strVal, LanguageCode = defaultLanguageCode, IsDefault = true } };
        }
    }
}
