// <copyright file="UiProfileField.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System.Collections.Generic;

    using JsonSubTypes;

    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    /// <summary>
    /// ProfileField contains properties common to all the ProfileField types.
    /// </summary>
    [JsonConverter(typeof(JsonSubtypes), "type")]
    [JsonSubtypes.KnownSubType(typeof(UiTextfieldType), ProfileFieldTypes.TextfieldType)]
    [JsonSubtypes.KnownSubType(typeof(UiDropdownType), ProfileFieldTypes.DropdownType)]
    [JsonSubtypes.KnownSubType(typeof(UiMultiselectType), ProfileFieldTypes.MultiselectType)]
    [JsonSubtypes.KnownSubType(typeof(UiTextfieldUnit), ProfileFieldTypes.TextfieldUnit)]
    [JsonSubtypes.KnownSubType(typeof(UiDropdownUnit), ProfileFieldTypes.DropdownUnit)]
    [JsonSubtypes.KnownSubType(typeof(UiMultiselectUnit), ProfileFieldTypes.MultiselectUnit)]
    [JsonSubtypes.FallBackSubType(typeof(UiTextfieldType))]
    public abstract class UiProfileField
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UiProfileField"/> class.
        /// </summary>
        public UiProfileField()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UiProfileField"/> class.
        /// </summary>
        public UiProfileField(ProfileField pf)
        {
            this.MappingId = pf.MappingId;
            CopyNames(pf.Name);
            this.DisplayOrder = pf.DisplayOrder;
            this.Editable = pf.Editable;
            this.Mandatory = pf.Mandatory;
            this.Hidden = pf.Hidden;
            this.TopLevelMappingId = pf.TopLevelMappingId;
            this.Masked = pf.Masked;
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
        [JsonProperty("MappingId")]
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [JsonRequired]
        [JsonProperty("Name")]
        public List<UiName> Name { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        [JsonRequired]
        [JsonProperty("Type")]
        [JsonConverter(typeof(StringEnumConverter))]
        public ProfileFieldTypes Type { get; protected set; }

        /// <summary>
        /// Gets or sets the displayOrder.
        /// </summary>
        [JsonRequired]
        [JsonProperty("DisplayOrder")]
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is editable
        /// </summary>
        [JsonRequired]
        [JsonProperty("Editable")]
        public bool Editable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is mandatory
        /// </summary>
        [JsonRequired]
        [JsonProperty("Mandatory")]
        public bool Mandatory { get; set; }

        /// <summary>
        /// Indicating whether this field is hidden from learner or not.
        /// </summary>
        [JsonRequired]
        [JsonProperty("Hidden")]
        public bool Hidden { get; set; }

        /// <summary>
        /// Gets or sets the mapping Id of the parent field.
        /// If it is not a dependent field, the value is 0
        /// </summary>
        [JsonProperty("TopLevelMappingId")]
        public int TopLevelMappingId { get; set; }

        /// <summary>
        /// Indicating whether this field is masked for admin or not.
        /// </summary>
        [JsonProperty("Masked")]
        public bool Masked { get; set; }

        private void CopyNames(List<Name> names)
        {
            this.Name = new List<UiName>();
            foreach (var name in names)
            {
                this.Name.Add(new UiName(name));
            }
        }
    }
}