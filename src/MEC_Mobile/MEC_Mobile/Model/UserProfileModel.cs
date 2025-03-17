// ***********************************************************************
// <copyright file="UserProfileDetails.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.Generic;
    using MEC_Mobile.LocResources;
    using Newtonsoft.Json;
    using SQLite;

    /// <summary>
    /// Defines the <see cref="UserProfileDetails" />
    /// </summary>
    public class UserProfileModel
    {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        [Unique]
        [PrimaryKey]
        public string UniqueIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the ProfileFieldsJson
        /// </summary>
        public string ProfileFieldsJson { get; set; }

        /// <summary>
        /// Gets or sets the ProfileFields
        /// </summary>
        [Ignore]
        public List<UserProfileItem> ProfileFields { get; set; }
    }

    /// <summary>
    /// Defines the <see cref="UserProfileItem" />
    /// </summary>
    public class UserProfileItem : BaseModel
    {
        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        [Unique]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Defines the _value
        /// </summary>
        private object _value;

        /// <summary>
        /// Gets or sets the Value
        /// </summary>
        public object Value
        {
            get => this._value;
            set
            {
                this._value = value;
                this.RaisePropertyChanged("Value");
            }
        }

        /// <summary>
        /// Gets or sets the DisplayOrder
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Defines the _editable
        /// </summary>
        private bool _editable = true;

        /// <summary>
        /// Gets or sets a value indicating whether Editable
        /// </summary>
        public bool Editable
        {
            get => this._editable;
            set
            {
                this._editable = value;
                this.RaisePropertyChanged("Editable");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether Mandatory
        /// </summary>
        public bool Mandatory { get; set; }

        /// <summary>
        /// Gets or sets the PossibleValues, Deserialize the json saved into object and then use further.
        /// </summary>
        [Ignore]
        public string[] PossibleValues { get; set; }

        /// <summary>
        /// Gets the PossibleValuesJson
        /// Gets or sets the PossibleValuesJson, This is specifically used to Save possible values in DB as json string
        /// </summary>
        public string PossibleValuesJson => JsonConvert.SerializeObject(this.PossibleValues);

        /// <summary>
        /// Gets or sets the ValidationLogic
        /// </summary>
        public string ValidationLogic { get; set; }

        /// <summary>
        /// Gets or sets the MappingId
        /// </summary>
        public int MappingId { get; set; }

        /// <summary>
        /// Gets the OptionalLabel
        /// </summary>
        [Ignore]
        public string OptionalLabel => string.Format("({0})", AppResource.Optional);

        /// <summary>
        /// Gets the NameAndValue
        /// </summary>
        [Ignore]
        public string NameAndValue => string.Format("{0} {1} {2} {3} {4}", Name, " ", Value, " ", Mandatory ? string.Empty : AppResource.Optional);
    }
}
